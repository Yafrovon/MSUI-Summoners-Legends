using Godot;
using static ScrollsAndSlots.Sculpt;
using static ScrollsAndSlots.Carved;
namespace ScrollsAndSlots;

// Plague Walker. The dead man's own trade: his warning clapper, his hand, his arm and his head, then the five
// sicknesses the brothers carry. Everything is carved flesh, bone or bad air with light still crawling in it.
public partial class Valley
{
    public MarshalCase? PlagueStudy;
    sealed record RotSkin(Color Base,Color Second,Color Vein,Color Heart,float Ember=.8f,float Grain=4,float Gloss=.45f,float Metal=0,float Crawl=.25f,float Line=.06f);
    static readonly Color RotGreen=new("a6e82e"),RotLit=new("9ff02a"),RotPale=new("efffa0"),RotDeep=new("3f7a16"),RotBruise=new("4a2a52"),GraveWood=new("5a3d2c"),GraveDark=new("2b1c1a"),BoneOld=new("cbbd96"),BoneDark=new("7d6a4c"),
        FogOchre=new("8f7d1c"),FogPale=new("e3e07a"),FogGreen=new("4f7f1e"),WardPale=new("bfe8ff");
    static readonly RotSkin DeadFlesh=new(new("8fa65a"),new("6b4a72"),RotGreen,RotLit,.75f,3.4f),DeadBone=new(new("b3a47c"),new("65553c"),RotGreen,RotLit,.6f,5f,.5f,0,.3f,.035f),DeadWood=new(GraveWood,GraveDark,RotGreen,RotLit,.8f,3f,.6f,0,.15f,.045f);

    static Basis Stand(Vector3 x,Vector3 z){x=x.Normalized();var y=z.Cross(x).Normalized();return new(x,y,x.Cross(y));}
    static Transform3D Put(Vector3 at,Basis b,float size=1)=>new(b.Scaled(Vector3.One*Math.Max(.001f,size)),at);
    static float Frac(float v)=>v-MathF.Floor(v);
    static float Near(float d,float w)=>Math.Clamp(1-d/w,0,1);

    // One carved skin in cursed matter. It burns in, holds, and burns out. The pose is given from the mount.
    static Piece Flesh(Sculpt f,Piece? mount,string name,Func<ArrayMesh> build,RotSkin skin,float from,float until,Func<float,Transform3D> pose,float rise=.18f,float fall=.2f,Action<ShaderMaterial,float>? feed=null)
    {
        var hub=f.Hub(name,mount?.Origin??default);if(mount!=null)On(hub,mount);HcSpan(hub,from,until,.02f);ShaderMaterial? paint=null;MeshInstance3D? body=null;
        hub.Animate=(p,l)=>{
            if(paint==null){
                paint=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/cursed_matter.gdshader")}.Worn();
                paint.SetShaderParameter("base",skin.Base);paint.SetShaderParameter("second",skin.Second);paint.SetShaderParameter("vein",skin.Vein);paint.SetShaderParameter("heart",skin.Heart);
                paint.SetShaderParameter("ember",skin.Ember);paint.SetShaderParameter("grain",skin.Grain);paint.SetShaderParameter("gloss",skin.Gloss);paint.SetShaderParameter("metal",skin.Metal);paint.SetShaderParameter("crawl",skin.Crawl);paint.SetShaderParameter("line",skin.Line);
                p.Node.AddChild(body=new MeshInstance3D{Mesh=build(),MaterialOverride=paint,ExtraCullMargin=6});
            }
            float t=l+hub.StartAt;paint.SetShaderParameter("clock",t);paint.SetShaderParameter("melt",MathF.Max(rise<=0?0:1-Ease(t,from,from+rise),fall<=0?0:Ease(t,until-fall,until)));feed?.Invoke(paint,t);body!.Transform=pose(t);
        };
        return hub;
    }
    // Bad air over a made surface. UV.y runs the way it spreads.
    static Piece Fume(Sculpt f,Piece? mount,string name,Func<ArrayMesh> build,(Color Thick,Color Thin,Color Spark) tone,float body,float from,float until,Func<float,Transform3D> pose,Action<ShaderMaterial,float>? feed=null,Vector2? grain=null,float swirl=1)
    {
        var hub=f.Hub(name,mount?.Origin??default);if(mount!=null)On(hub,mount);HcSpan(hub,from,until,.02f);ShaderMaterial? paint=null;MeshInstance3D? air=null;
        hub.Animate=(p,l)=>{
            if(paint==null){
                paint=new ShaderMaterial{Shader=GD.Load<Shader>("res://shaders/sick_fog.gdshader")}.Worn();paint.SetShaderParameter("thick",tone.Thick);paint.SetShaderParameter("thin",tone.Thin);paint.SetShaderParameter("spark",tone.Spark);
                paint.SetShaderParameter("grain",grain??new Vector2(6,2));paint.SetShaderParameter("swirl",swirl);p.Node.AddChild(air=new MeshInstance3D{Mesh=build(),MaterialOverride=paint,ExtraCullMargin=6});
            }
            float t=l+hub.StartAt;paint.SetShaderParameter("clock",t);paint.SetShaderParameter("body",body*Ease(t,from,from+.12f)*(1-Ease(t,until-.35f,until)));feed?.Invoke(paint,t);air!.Transform=pose(t);
        };
        return hub;
    }
    static ArrayMesh PuffRing()=>Turnery([(.35f,-.16f),(.55f,-.3f),(.85f,-.22f),(1f,0),(.88f,.24f),(.6f,.32f),(.35f,.2f)],36);
    // Sick drops thrown out of a place.
    static void Spatter(Sculpt f,Vector3 from,Vector3 way,int n,float at,float reach,Color a,Color b)
    {
        for(int j=0;j<n;j++){
            var o=SX.Rotated(SZ,j*2.4f);var end=from+o*(reach*(.6f+.13f*(j%4)))+way*(reach*.5f);end.Z=.06f;var drop=Lit(f.Ovoid("Rot drop",from,SZ,.09f+.03f*(j%3),.17f+.05f*(j%2),j%3==0?b:a,Surface.Plain),.7f);
            Arc(drop,from,end,.5f+.16f*(j%4),9);Brief(drop,at+.006f*(j%5),.36f+.04f*(j%3));drop.FadeOut=.03f;
        }
    }

    // ── Hex · the leper's clapper ────────────────────────────────────────────
    static float ClapBoard(Vector3 p)
    {
        float d=Join(Slab(p,new(0,0,-.98f),new(.085f,.4f,.86f),.06f),Egg(p,new(0,0,-1.6f),new(.12f,.58f,.6f)),.18f);
        d=Join(d,Rod(p,new(.07f,-.34f,-1.02f),new(.07f,.34f,-1.02f),.07f,.07f),.08f);
        foreach(int s in new[]{-1,1})d=Join(d,Hoop(p,new(.1f,s*.23f,-1.36f),SX,.17f,.045f),.05f);
        return Bite(d,ClapFace(p),.03f);
    }
    // The dead face cut into each board: two eyes, a nose and a grin with teeth left standing.
    static float ClapFace(Vector3 p)
    {
        float d=1e6f;foreach(int s in new[]{-1,1})d=Math.Min(d,Egg(p,new(.13f,s*.23f,-1.36f),new(.16f,.13f,.15f)));
        d=Math.Min(d,Egg(p,new(.13f,0,-1.6f),new(.12f,.06f,.11f)));float grin=Slab(p,new(.13f,0,-1.88f-.5f*p.Y*p.Y*-1),new(.12f,.36f,.085f),.04f);
        foreach(float y in new[]{-.24f,-.08f,.08f,.24f})grin=MathF.Max(grin,-(MathF.Abs(p.Y-y)-.022f));return Math.Min(d,grin);
    }
    float PlagueClapper(Casting c)
    {
        c.Beats(.38f,.56f,1f,1.66f);
        const float hit=.72f;
        var f=WakeRoom(c,1.76f);var s=PlagueStudy!;int m=c.Marks[0];
        var face=HcCam(c);var x=SZ.Cross(face);var crown=HcCrown(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);var (hand,_,_)=HcFrame(c);var hang=crown+SZ*.34f;var a=(x*.72f+face*.7f).Normalized();var axis=SZ.Cross(a).Normalized();
        Vector3 Way(float t){float u=Ease(t,.14f,.5f);return hand.Lerp(hang,u)+SZ*(1.25f*Crest(u))+SZ*(.9f*Ease(t,1.02f,1.4f));}
        float Open(float t){
            float o=.16f+.5f*Crest((t-.16f)/.2f);if(t>.36f)o=.16f+1.0f*Ease(t,.38f,.56f);if(t>.6f){float u=Math.Clamp((t-.6f)/(hit-.6f),0,1);o=1.16f-.92f*u*u;}
            if(t>hit)o=.24f+(s.Resisted?.85f:.34f)*Ease(t,hit,hit+.1f)-(s.Resisted?.3f:.2f)*Ease(t,hit+.1f,hit+.3f)+.05f*MathF.Sin((t-hit)*40)*MathF.Exp(-9*(t-hit));return o;
        }
        var fly=f.Hub("Clapper",default);HcSpan(fly,.04f,1.46f,.02f);
        fly.Animate=(p,l)=>{float t=l+.04f,u=Ease(t,.14f,.5f);p.Node.Position=Way(t);p.Node.Basis=Turned(p,new Basis(d.Cross(SZ).Normalized(),-MathF.Tau*(1-u)+(t>hit?.06f*MathF.Sin((t-hit)*38)*MathF.Exp(-8*(t-hit)):0))).Scaled(Vector3.One*(.3f+.7f*Ease(t,.04f,.3f)));};
        var stand=Stand(a,SZ);
        foreach(int k in new[]{-1,1})
            Flesh(f,fly,"Carved board",()=>Carved.Of("clap board",ClapBoard,new(-.25f,-.72f,-2.3f),new(.35f,.72f,0),.034f,p=>new(Near(ClapFace(p),.05f)*(p.X<.1f?1:.4f),p.Z>-.5f?.5f:0,.2f*Near(MathF.Abs(p.Z+1.02f),.1f))),DeadWood,.04f,1.46f,
                t=>Put(axis.Cross(SZ)*0+a*(k*.12f),new Basis(axis,-k*Open(t))*(k>0?stand:stand*new Basis(SZ,MathF.PI)),1),.2f,.26f,(q,t)=>q.SetShaderParameter("ember",.8f+1.3f*MathF.Exp(-9*Math.Abs(t-hit))));
        // The middle board carries the handle and a thong of lit gut that ties the three together.
        Flesh(f,fly,"Handle board",()=>Carved.Of("clap handle",p=>Join(Join(Chain(p,.06f,(new(0,0,-.5f),.1f),(new(0,0,.1f),.13f),(new(0,0,.55f),.09f),(new(0,0,.95f),.12f)),Slab(p,new(0,0,-.35f),new(.05f,.34f,.4f),.05f),.1f),Hoop(p,new(0,0,1.1f),SX,.14f,.045f),.05f),new(-.25f,-.45f,-.85f),new(.25f,.45f,1.35f),.034f,p=>new(0,p.Z>.2f?.8f:.2f,0)),DeadWood,.04f,1.46f,_=>Put(default,stand),.2f,.26f);
        foreach(int k in new[]{-1,1})HcSpan(On(Lit(Forged(f,fly,"Gut thong",[a*(k*.2f)+axis*.3f-SZ*.12f,a*(k*.02f)+axis*.34f+SZ*.16f,-a*(k*.2f)+axis*.3f-SZ*.12f],axis,'J',.05f,RotGreen,Surface.Plain),.7f),fly),.04f,1.46f,.02f);
        HcSpan(On(Lit(Forged(f,fly,"Gut tail",[SZ*1.2f,SZ*1.3f+x*.3f,SZ*.95f+x*.5f,SZ*.7f+x*.42f],face,'F',.07f,RotGreen,Surface.Plain),.7f),fly),.04f,1.46f,.02f);
        HcLamp(fly,c,RotGreen,3.6f,1.7f,.05f,1.3f);InkStroke(f,"Clapper wake",t=>Way(t)-SZ*.8f,t=>(Math.Max(.14f,t-.2f),Math.Min(t,.52f)),face,SZ,.075f,.2f,.16f,.7f,(RotPale,RotGreen,RotDeep));
        // Both boards meet round the foe. Air is knocked out to either side in rings.
        foreach(int k in new[]{-1,1})for(int j=0;j<2;j++){float at=hit+.05f*j;Fume(f,null,"Clap air",PuffRing,(FogGreen,RotPale,RotGreen),.85f,at,at+.5f,t=>Put(chest+a*(k*(.35f+1.5f*Ease(t,at,at+.5f))),HcTurnTo(SZ,a),(.55f+.75f*Ease(t,at,at+.4f))*(1-.25f*j)),null,new Vector2(8,1.4f));}
        HcBurst(c,HcWorld(m),hit,s.Resisted?1.6f:2.8f,s.Resisted?3:8);Pop(f.Light("Clap",chest+face*.7f,s.Resisted?2f:3.3f,RotPale,Surface.Starburst,1),hit-.01f,.19f);
        Slivers(f,chest+face*.3f,SZ,1.2f,7,RotGreen,hit,.09f);Spatter(f,chest+face*.3f,d*.4f,s.Resisted?5:13,hit,1.25f,RotGreen,RotDeep);Stagger(c,m,hit,d,s.Resisted?.06f:.2f,s.Resisted?-.03f:-.12f,.5f);
        if(!s.Resisted){
            for(int j=0;j<7;j++){var o=x.Rotated(face,j*.9f);HcGrow(Lit(f.Ovoid("Boil",chest+face*.38f+o*(.12f+.07f*(j%3)),face,.13f+.05f*(j%2),.13f,j%2==0?RotGreen:RotPale,Surface.Plain),.8f),hit+.06f+.03f*j,.1f,1.66f,.12f);}
        }
        return 0;
    }

    // ── Festering Touch · the hand under the field ───────────────────────────
    static float RotHand(Vector3 p)
    {
        float d=Join(Egg(p,new(.27f,0,0),new(.32f,.27f,.115f)),Chain(p,.08f,(new(-.62f,0,-.75f),.17f),(new(-.44f,0,-.34f),.155f),(new(-.24f,0,-.07f),.14f),(new(-.08f,0,0),.125f),(new(.2f,0,0),.13f)),.12f);
        for(int j=0;j<4;j++){
            var (len,r)=j switch{0=>(.46f,.062f),1=>(.56f,.066f),2=>(.5f,.06f),_=>(.38f,.05f)};float y=.205f-.137f*j,fan=1+.32f*(j is 0 or 3?1.1f:.6f);
            var knuckle=new Vector3(.52f-.03f*MathF.Abs(j-1),y,.05f);d=Join(d,Egg(p,knuckle,new(.09f,.075f,.08f)),.06f);
            d=Join(d,Chain(p,.03f,(knuckle,r),(new(.5f+len*.45f,y*fan,.15f),r*.92f),(new(.5f+len*.8f,y*fan*1.06f,.07f),r*.84f),(new(.5f+len,y*fan*1.1f,-.09f),r*.55f)),.07f);
            d=Join(d,Rod(p,new(.12f,y*.6f,.09f),knuckle+new Vector3(0,0,.035f),.018f,.026f),.05f);
        }
        d=Join(d,Chain(p,.03f,(new(.08f,.17f,-.02f),.085f),(new(.28f,.37f,.03f),.075f),(new(.47f,.47f,-.02f),.062f),(new(.62f,.49f,-.12f),.035f)),.09f);
        return Bite(d,RotHoles(p),.03f);
    }
    static float RotHoles(Vector3 p){float d=1e6f;foreach(var (x,y,z,r) in new[]{(.27f,.06f,.13f,.05f),(.05f,-.07f,.13f,.036f),(-.27f,.05f,.06f,.05f)})d=Math.Min(d,Egg(p,new(x,y,z),new(r*1.3f,r,r)));return d;}
    float FesteringHand(Casting c)
    {
        c.Beats(.52f,.8f,1.22f,1.84f);
        const float hit=1.05f,size=2.75f;
        var f=WakeRoom(c,1.98f);var s=PlagueStudy!;var face=HcCam(c);var x=SZ.Cross(face);var home=HcFoot(c,c.Who.Id);var d=-home with{Z=0};d=d.Normalized();var side=SZ.Cross(d);
        var root=-d*2.1f+(HcFoot(c,c.Marks[0])-HcFoot(c,c.Marks[^1])).LimitLength(.55f)*(c.Marks.Length>1?1:0);
        // A sink of rot opens, the hand stands up out of it, hangs, and comes down flat between them.
        float Lean(float t){float o=1.72f-.12f*Ease(t,.2f,.52f)+.24f*Ease(t,.56f,.8f);if(t>.84f){float u=Math.Clamp((t-.84f)/(hit-.84f),0,1);o=1.84f*(1-u*u*u);}if(t>hit)o=.05f*MathF.Sin((t-hit)*30)*MathF.Exp(-9*(t-hit))-.1f*Ease(t,1.3f,1.6f);return o;}
        Vector3 Wrist(float t)=>root+SZ*(-3.1f*(1-Ease(t,.16f,.52f))+.3f+.0f*t)-d*(1.45f*Ease(t,1.2f,1.7f))-SZ*(1.0f*Ease(t,1.45f,1.84f));
        var flat=Stand(d,SZ);Basis Hold(float t)=>new Basis(side,-Lean(t))*flat*new Basis(SX,.1f*MathF.Sin(t*5)*(1-Ease(t,.8f,.9f)));
        Flesh(f,null,"Rotting hand",()=>Carved.Of("rot hand",RotHand,new(-.86f,-.55f,-.98f),new(1.2f,.68f,.36f),.027f,p=>new(Near(RotHoles(p),.045f),Math.Clamp((p.X-.8f)*1.6f,0,1)*.55f+Math.Clamp(-p.X*.7f,0,.5f),Near(MathF.Abs(p.Z-.02f),.03f)*.15f)),DeadFlesh with{Grain=5f,Ember=.95f},.14f,1.86f,t=>Put(Wrist(t),Hold(t),size),.0f,.3f,(q,t)=>q.SetShaderParameter("ember",.8f+1.5f*Ease(t,.6f,hit)*(1-Ease(t,1.15f,1.5f))));
        foreach(var (r,from,until) in new[]{(1.05f,.06f,1.9f)})Fluid(f,null,"Rot sink",root+SZ*.06f,()=>Turnery([(0,.0f),(r*.4f,.02f),(r*.75f,.05f),(r,.0f)],44,.05f,7),from,until,(q,t)=>{q.SetShaderParameter("deep",RotDeep.Darkened(.35f));q.SetShaderParameter("pale",RotGreen);q.SetShaderParameter("body",.92f);q.SetShaderParameter("fall",Ease(t,from,.34f)*(1-Ease(t,1.6f,1.9f)));q.SetShaderParameter("grain",new Vector2(9,3));q.SetShaderParameter("speed",1.4f);});
        // Strings of slime fall from the raised fingers.
        for(int j=0;j<11;j++){float at=.4f+.045f*j;var tip=Wrist(at)+Hold(at)*(new Vector3(.95f-.1f*(j%3),.3f-.075f*(j%8),-.05f)*size);var drip=Lit(f.Ovoid("Slime string",tip,SZ,.08f+.02f*(j%2),.42f+.12f*(j%3),j%3==0?RotPale:RotGreen,Surface.Plain),.55f);drip.Path.AddRange([tip,tip-SZ*(tip.Z*.35f),tip with{Z=.06f}]);Brief(drip,at,.34f);drip.FadeOut=.03f;}
        // It strikes the ground once. The rot runs out under both foes in the same beat.
        var palm=root+d*(size*.62f);Fluid(f,null,"Thrown rot",palm+SZ*.03f,()=>Turnery([(.5f,.02f),(.8f,.35f),(.93f,.62f),(1.06f,.7f),(1.12f,.55f)],54,.07f,11),hit-.01f,1.5f,(q,t)=>{q.SetShaderParameter("deep",RotDeep);q.SetShaderParameter("pale",RotPale);q.SetShaderParameter("body",.3f);q.SetShaderParameter("lift",Ease(t,1.1f,1.36f));q.SetShaderParameter("grain",new Vector2(16,2));q.SetShaderParameter("speed",4f);}).Sizes.AddRange([(0,.55f),(.12f,1.5f),(.45f,2.1f)]);
        for(int j=0;j<2;j++){float at=hit+.06f*j;Fume(f,null,"Rot front",PuffRing,(FogGreen,RotPale,RotGreen),.8f,at,at+.62f,t=>Put(palm+SZ*(.25f+.2f*j),Basis.Identity,1.1f+(2.3f-.5f*j)*Ease(t,at-.05f,at+.4f)),null,new Vector2(12,1.6f));}
        HcGrow(f.Floor("Rotten turf",palm+SZ*.05f,c.Spread*1.9f,RotDeep,Surface.Corona,.75f),hit,.16f,1.86f,.3f);Brief(f.Floor("Slap ring",palm+SZ*.07f,c.Spread*2.1f,RotGreen,Surface.Wave,.6f),hit-.01f,.45f,.25f);
        Pop(f.Light("Slap",palm+SZ*.6f+face*.4f,4.2f,RotPale,Surface.Starburst,.6f),hit-.01f,.16f);HcBurst(c,c.Centre+Vector3.Up*.3f,hit,2.4f,14);HcLamp(f.Hub("Rot lamp",palm+SZ*1.2f),c,RotGreen,7,2.6f,.3f,1.6f);Spatter(f,palm+SZ*.3f,default,16,hit,2.2f,RotGreen,RotDeep);
        // Five nails are dragged back through the turf.
        for(int j=0;j<5;j++){
            float y=j==4?.47f:.27f-.17f*j,reach=j==4?.6f:1.0f-.05f*Math.Abs(j-1);var start=root+Stand(d,SZ)*new Vector3(reach*size,y*size,0);start.Z=.09f;int jj=j;
            InkStroke(f,"Nail furrow",t=>start-d*(1.75f*Ease(t,1.2f,1.7f)+(t-1.2f)*.1f)+side*(.05f*MathF.Sin(t*17+jj)),t=>(1.2f,Math.Clamp(t,1.2f,1.7f)),SZ,side,.085f,.55f,1.2f,1.9f,(RotPale,RotGreen,new Color("2a3d10")));
        }
        for(int k=0;k<c.Marks.Length;k++){
            int m=c.Marks[k];var foot=HcFoot(c,m);var chest=HcChest(c,m);bool lost=!s.Resisted;
            // The place where a blessing would sit: a turning ring of clean light. It is smeared and sags off the foe.
            for(int j=0;j<14;j++){
                float q=j*MathF.Tau/14,end=lost?1.42f+.012f*j:1.88f;int jj=j;var bead=Lit(f.Add("Ward link",Shape.Torus,default,.32f,.32f,GorgetBlue,Surface.Plain),.45f);bead.Thickness=.2f;bead.Segments=12;HcSpan(bead,.1f+.012f*j,end,.05f);var skin=bead.Animate;
                bead.Animate=(p,l)=>{skin!(p,l);float t=l+.1f+.012f*jj,u=lost?Ease(t,hit+.02f,hit+.34f+.02f*(jj%4)):0;var o=SX.Rotated(SZ,q+t*1.5f*(1-u));p.Node.Position=foot+o*(.92f+.5f*u)+SZ*Mathf.Lerp(1.05f+.05f*MathF.Sin(q*3+t*5),.08f,u*u);p.Node.Basis=new Basis(o,jj%2*1.5f+t*3*u)*Stand(SZ,o)*Basis.FromScale(new Vector3(1+1.6f*u*(1-u),1,1)*(1-.45f*u));p.Material?.SetShaderParameter("tint",GorgetBlue.Lerp(RotGreen.Darkened(.25f),u));};
            }
            HcBurst(c,HcWorld(m),hit,2.2f,5);Pop(f.Light("Touched",chest+face*.6f,s.Resisted?1.6f:2.4f,RotGreen,Surface.Corona,.9f),hit,.26f);Stagger(c,m,hit,d,s.Resisted?.05f:.14f,s.Resisted?-.02f:-.08f,.5f);
            float shift=k==0&&c.Marks.Length>0?.0f:0;
            if(k==0){
                // One foe already carries a penalty. The touch gives it another turn.
                var at=chest+face*.5f+x*.21f;GrudgeMark(f,at,face,x,.06f,1.92f);Pop(f.Light("Longer",at+face*.1f,1.4f,MoonViolet,Surface.Starburst,.95f),1.17f,.2f);
            }
        }
        return 0;
    }

    // ── Septic Touch · the unfolding arm ─────────────────────────────────────
    static float UpperBone(Vector3 p)
    {
        float d=Chain(p,.03f,(new(0,0,0),.036f),(new(.3f,0,.012f),.026f),(new(.7f,0,-.01f),.025f),(new(1,0,0),.034f));
        d=Join(d,Egg(p,new(-.012f,0,.022f),new(.06f,.058f,.06f)),.05f);d=Join(d,Egg(p,new(.05f,.035f,-.005f),new(.045f,.035f,.04f)),.03f);
        foreach(int s in new[]{-1,1})d=Join(d,Egg(p,new(.995f,s*.045f,0),new(.045f,.036f,.045f)),.04f);d=Join(d,Rod(p,new(.99f,-.05f,0),new(.99f,.05f,0),.032f,.032f),.03f);
        return Join(d,Rod(p,new(.22f,.02f,.012f),new(.45f,.03f,.01f),.012f,.012f),.04f);
    }
    static float LowerBones(Vector3 p)
    {
        float ulna=Chain(p,.03f,(new(-.06f,-.03f,.012f),.045f),(new(.08f,-.045f,0),.032f),(new(.5f,-.066f,-.012f),.019f),(new(.95f,-.036f,0),.024f));float radius=Chain(p,.03f,(new(.03f,.045f,0),.036f),(new(.14f,.042f,0),.022f),(new(.55f,.07f,.014f),.021f),(new(.96f,.032f,0),.042f));
        return Math.Min(ulna,radius);
    }
    // The palm's bones: a packed wrist and five long rays.
    static float PalmBones(Vector3 p)
    {
        float d=1e6f;foreach(var (x,y,z) in new[]{(.06f,.1f,0f),(.05f,0f,.02f),(.06f,-.1f,0f),(.17f,.13f,.01f),(.17f,.04f,.03f),(.17f,-.05f,.03f),(.17f,-.13f,0f)})d=Join(d,Egg(p,new(x,y,z),new(.075f,.06f,.06f)),.03f);
        for(int j=0;j<4;j++){float y=.13f-.085f*j;d=Join(d,Chain(p,.02f,(new(.2f,y,.02f),.042f),(new(.36f,y*1.3f,.05f),.026f),(new(.55f,y*1.7f,.03f),.046f)),.02f);}
        return d;
    }
    static float FingerBones(Vector3 p)
    {
        float d=1e6f;Vector3[] q=[new(0,0,0),new(.42f,0,.05f),new(.74f,0,-.02f),new(1,0,-.2f)];for(int j=0;j<3;j++){float r=.075f-.014f*j;var way=(q[j+1]-q[j]).Normalized();var bone=Chain(p,.03f,(q[j]+way*.04f,r),(q[j].Lerp(q[j+1],.5f),r*.55f),(q[j+1]-way*.05f,j==2?.012f:r*.86f));d=Math.Min(d,bone);}
        return d;
    }
    float SepticReach(Casting c)
    {
        c.Beats(.5f,.74f,1.2f,1.86f);
        const float hit=1.05f;
        var f=WakeRoom(c,1.98f);var s=PlagueStudy!;int m=c.Marks[0];
        var face=HcCam(c);var chest=HcChest(c,m);var home=HcFoot(c,c.Who.Id);var d=GunWay(c,chest);var side=SZ.Cross(d);
        var root=home+d*.55f+SZ*1.95f;var grip=chest-d*.95f+SZ*.32f;float span=(grip-root).Length(),full=span*.56f,palm=span*.17f;float Link(float t)=>full*(.34f+.66f*Ease(t,.62f,hit-.04f)-.5f*Ease(t,1.5f,1.82f));
        // The wrist's own road: folded over the shoulder, out in one throw, and back again once it has fed.
        float Out(float t)=>t<hit?MathF.Pow(Ease(t,.6f,hit),1.5f):1-Ease(t,1.5f,1.82f);
        Vector3 Wrist(float t){float u=Out(t);var fold=root+d*1.0f+SZ*(.5f+.05f*MathF.Sin(t*6));return fold.Lerp(grip,u)+SZ*(.7f*Crest(u));}
        Vector3 Elbow(float t){var w=Wrist(t);var v=w-root;float len=Math.Max(.05f,v.Length());v/=len;float link=Link(t),h=MathF.Sqrt(Math.Max(0,link*link-len*len*.25f))*.8f;var up=(SZ-v*SZ.Dot(v)).Normalized();return root+v*(len*.5f)+up*h;}
        float Grown(float t,float from)=>Ease(t,from,from+.26f);
        void Bone(string name,string key,Func<Vector3,float> form,float wide,float from,Func<float,Transform3D> pose)=>Flesh(f,null,name,()=>Carved.Of(key,form,new(-.14f,-wide,-.12f),new(1.12f,wide,.12f),.0145f,p=>new(.55f*Math.Max(Near(MathF.Abs(p.X),.05f),Near(MathF.Abs(p.X-1),.05f)),.5f*Near(MathF.Abs(p.X-.5f),.4f),0)),DeadBone with{Grain=16,Line=.05f,Ember=.7f},from,1.9f,pose,.26f,.24f,(q,t)=>q.SetShaderParameter("ember",.6f+1.6f*Crest((t-hit)/.5f)));
        Bone("Upper bone","upper bone",UpperBone,.14f,.1f,t=>{var e=Elbow(t);return Put(root,Stand(e-root,SZ),(e-root).Length()*Grown(t,.1f));});
        Bone("Forearm","lower bones",LowerBones,.14f,.24f,t=>{var e=Elbow(t);return Put(e,Stand(Wrist(t)-e,SZ+side*.3f),(Wrist(t)-e).Length()*Grown(t,.24f));});
        Basis Palm(float t){var e=Elbow(t);var v=(Wrist(t)-e).Normalized().Lerp((d-SZ*.22f).Normalized(),Out(t)).Normalized();return Stand(v,SZ+face*.55f);}
        Flesh(f,null,"Palm bones",()=>Carved.Of("palm bones",PalmBones,new(-.05f,-.36f,-.12f),new(.68f,.36f,.16f),.018f,p=>new(.4f*Near(MathF.Abs(p.X-.56f),.06f),.4f,0)),DeadBone with{Grain=9},.36f,1.9f,t=>Put(Wrist(t),Palm(t),palm*1.9f*(.6f+.4f*Ease(t,.62f,1f))*Grown(t,.36f)),.2f,.24f);
        for(int j=0;j<5;j++){
            bool thumb=j==4;float y=thumb?.17f:.22f-.145f*j,len=thumb?.36f:.5f-.045f*MathF.Abs(j-1.2f);int jj=j;
            // Fingers stand open on the way and shut on the chest at contact.
            float Curl(float t)=>-.55f+.25f*MathF.Sin(t*7+jj)*(1-Out(t))-.25f*Ease(t,.7f,.95f)+1.15f*Ease(t,hit-.07f,hit+.02f)-.5f*Ease(t,1.46f,1.6f);
            Flesh(f,null,"Finger bones",()=>Carved.Of("finger bones",FingerBones,new(-.12f,-.12f,-.3f),new(1.08f,.12f,.16f),.026f,p=>new(.75f*Near(1-p.X,.24f),.35f,0)),DeadBone with{Grain=7},.4f+.03f*j,1.9f,t=>{var b=Palm(t);float k=palm*1.9f*(.6f+.4f*Ease(t,.62f,1f));var at=Wrist(t)+b*(new Vector3(thumb?.16f:.56f,y,.03f)*k);var way=b*new Basis(SZ,thumb?.75f:.28f-.17f*jj)*new Basis(SY,Curl(t));return Put(at,way,k*len*Grown(t,.4f+.03f*jj));},.2f,.24f);
        }
        // Lit sinew is wound round the bones. After contact the light in it runs home.
        Vector3 Along(float s1,float t){var e=Elbow(t);var w=Wrist(t);return s1<.5f?root.Lerp(e,s1*2):e.Lerp(w,s1*2-1);}
        for(int j=0;j<3;j++){int jj=j;float now=0;InkStroke(f,"Sinew",u=>{var at=Along(u,now);float a=u*22+jj*2.1f;var r=(side*MathF.Cos(a)+SZ*MathF.Sin(a))*(full*.05f);return at+r;},t=>{now=t;return(.02f,Math.Clamp((t-.2f)/.45f,.02f,.985f)*(1-.98f*Ease(t,1.62f,1.88f)));},face,SZ,.035f,.9f,.2f,1.9f,(RotPale,RotGreen,RotDeep));}
        HcGrow(Lit(f.Ovoid("Shoulder light",root,SZ,.5f,.5f,RotGreen,Surface.Plain),.9f),.04f,.16f,1.86f,.1f);HcGrow(f.Light("Shoulder glow",root+face*.2f,1.9f,RotGreen,Surface.Corona,.8f),.04f,.2f,1.86f,.2f);
        float held=s.Clean?.2f:.9f,left=s.Clean?0:s.Improved?.35f:.45f,gain=held-left;int beads=(int)MathF.Round(gain*20);
        for(int j=0;j<beads;j++){
            float at=hit+.02f+.022f*j;int jj=j;var bead=Lit(f.Ovoid("Stolen turn",default,SX,.24f,.34f,j%2==0?AquaEdge:WhiteEdge,Surface.Plain),1f);HcSpan(bead,at,at+.34f,.03f);var skin=bead.Animate;
            bead.Animate=(p,l)=>{skin!(p,l);float u=1-Ease(l,0,.34f);float a=u*22;p.Node.Position=Along(u,l+at)+(side*MathF.Cos(a)+SZ*MathF.Sin(a))*(full*.06f)+face*.12f;};
        }
        Pop(f.Light("Fed",root+face*.4f,2.4f,AquaEdge,Surface.Starburst,.95f),1.4f,.22f);
        HcBurst(c,HcWorld(m),hit,3.2f,8);Pop(f.Light("Touched",chest+face*.7f,3.1f,RotPale,Surface.Starburst,1),hit-.01f,.19f);Pop(f.Light("Septic",chest+face*.5f,2.6f,RotGreen,Surface.Corona,.9f),hit+.03f,.4f);
        Slivers(f,chest+face*.3f,-d,1.3f,8,AquaEdge,hit,.09f);Stagger(c,m,hit,-d,.18f,.1f,.6f);HcLamp(f.Hub("Arm lamp",root.Lerp(grip,.6f)+SZ*.8f),c,RotGreen,7,2f,.5f,1.6f);
        Fume(f,null,"Septic air",PuffRing,(FogGreen,RotPale,RotGreen),.75f,hit,1.7f,t=>Put(chest,HcTurnTo(SZ,d),.5f+.9f*Ease(t,hit,1.5f)),null,new Vector2(8,1.5f));
        return 0;
    }

    // ── Blight · the rolling head ────────────────────────────────────────────
    static float HeadHoles(Vector3 p)
    {
        float d=1e6f;foreach(int s in new[]{-1,1})d=Math.Min(d,Egg(p,new(.5f,s*.2f,.06f),new(.2f,.135f,.125f)));
        d=Math.Min(d,Egg(p,new(.58f,0,-.12f),new(.13f,.065f,.1f)));d=Math.Min(d,Egg(p,new(.24f,-.4f,-.2f),new(.16f,.14f,.13f)));return Math.Min(d,Egg(p,new(.32f,0,-.46f),new(.42f,.25f,.17f)));
    }
    static float DeadHead(Vector3 p)
    {
        float d=Join(Egg(p,new(-.04f,0,.13f),new(.55f,.45f,.47f)),Egg(p,new(.24f,0,-.12f),new(.35f,.33f,.36f)),.16f);
        d=Join(d,Chain(p,.05f,(new(.46f,.36f,.12f),.05f),(new(.52f,.18f,.23f),.085f),(new(.54f,0,.17f),.06f),(new(.52f,-.18f,.23f),.085f),(new(.46f,-.36f,.12f),.05f)),.08f);
        foreach(int s in new[]{-1,1}){d=Join(d,Egg(p,new(.4f,s*.29f,-.09f),new(.13f,.1f,.085f)),.08f);d=Join(d,Bite(Egg(p,new(-.05f,s*.46f,.02f),new(.13f,.055f,.17f)),Egg(p,new(-.01f,s*.52f,.02f),new(.075f,.05f,.1f)),.02f),.04f);}
        d=Join(d,Chain(p,.03f,(new(.56f,0,.1f),.045f),(new(.62f,0,-.02f),.05f)),.05f);d=Join(d,Rod(p,new(-.2f,0,-.3f),new(-.27f,0,-.5f),.23f,.19f),.12f);d=Bite(d,Slab(p,new(-.3f,0,-.86f),new(.5f,.5f,.3f),.02f),.03f);
        d=Bite(d,HeadHoles(p),.045f);
        for(int j=-3;j<=3;j++){float a=j*.2f;d=Math.Min(d,Rod(p,new(.28f+.27f*MathF.Cos(a),.27f*MathF.Sin(a),-.3f),new(.29f+.27f*MathF.Cos(a),.26f*MathF.Sin(a),-.4f-.02f*(j&1)),.036f,.022f));}
        return d;
    }
    static float DeadJaw(Vector3 p)
    {
        float d=Chain(p,.06f,(new(0,.31f,0),.07f),(new(.12f,.29f,-.26f),.08f),(new(.44f,.17f,-.35f),.085f),(new(.56f,0,-.36f),.1f),(new(.44f,-.17f,-.35f),.085f),(new(.12f,-.29f,-.26f),.08f),(new(0,-.31f,0),.07f));
        d=Join(d,Egg(p,new(.3f,0,-.36f),new(.28f,.19f,.06f)),.06f);for(int j=-3;j<=3;j++){if(j==1)continue;float a=j*.24f;d=Math.Min(d,Rod(p,new(.28f+.27f*MathF.Cos(a),.25f*MathF.Sin(a),-.3f),new(.29f+.27f*MathF.Cos(a),.25f*MathF.Sin(a),-.17f+.02f*(j&1)),.036f,.022f));}
        return d;
    }
    float RolledHead(Casting c)
    {
        c.Beats(.44f,.6f,1.22f,1.84f);
        const float hit=1.05f,big=1.12f,r=.56f*big,stop=.86f;
        var f=WakeRoom(c,1.98f);var s=PlagueStudy!;var face=HcCam(c);var x=SZ.Cross(face);var home=HcFoot(c,c.Who.Id);var d=(-home with{Z=0}).Normalized();var side=SZ.Cross(d);
        var start=home+d*1.75f+SZ*r;var rest=-d*.7f+face*.55f+SZ*(r+.12f);
        Vector3 Way(float t){float u=Math.Clamp((t-.36f)/(stop-.36f),0,1);u=u*(1.55f-.55f*u);return start.Lerp(rest,u)+SZ*(.55f*MathF.Abs(MathF.Sin(u*MathF.PI*3))*(1-u)*(t>.36f?1:0))+side*(.35f*MathF.Sin(u*MathF.PI))+SZ*(.42f*Ease(t,stop-.04f,hit-.05f)-.3f*Ease(t,1.35f,1.6f));}
        var roll=Stand(d,SZ);var look=Stand((face*.8f+d*.45f-SZ*.02f).Normalized(),SZ);
        Basis Spin(float t){
            float u=Math.Clamp((t-.36f)/(stop-.36f),0,1);u=u*(1.55f-.55f*u);var q0=(new Basis(side,u*MathF.Tau*2)*roll).GetRotationQuaternion();var q1=look.GetRotationQuaternion();var mix=new Basis(q0.Slerp(q1,Ease(t,stop-.1f,stop+.06f)));
            return new Basis(look.Y,-.42f*Ease(t,stop,hit-.05f)+.42f*Ease(t,1.3f,1.55f)+.05f*MathF.Sin((t-hit)*42)*(t>hit?MathF.Exp(-6*(t-hit)):0))*mix;
        }
        float Gape(float t)=>t<stop?.12f+.24f*MathF.Abs(MathF.Sin(t*21)):.12f+.85f*Ease(t,stop,hit-.03f)-.72f*Ease(t,1.34f,1.6f);
        var skull=f.Hub("Head",default);HcSpan(skull,.06f,1.88f,.02f);skull.Animate=(p,l)=>{float t=l+.06f;p.Node.Position=Way(t);p.Node.Basis=Turned(p,Spin(t)).Scaled(Vector3.One*(big*(.25f+.75f*Ease(t,.06f,.32f))));};
        var skin=DeadFlesh with{Grain=4.2f,Ember=.7f};void Hot(ShaderMaterial q,float t)=>q.SetShaderParameter("heart",RotLit*(.7f+1.1f*Ease(t,stop,hit)*(1-Ease(t,1.2f,1.5f))));
        Flesh(f,skull,"Dead head",()=>Carved.Of("dead head",DeadHead,new(-.7f,-.6f,-.85f),new(.78f,.6f,.68f),.027f,p=>new(.55f*Near(HeadHoles(p),.03f),p.Z<-.45f?.9f:p.X<-.3f?.45f:0,0)),skin,.06f,1.88f,_=>Transform3D.Identity,.2f,.34f,Hot);
        Flesh(f,skull,"Dead jaw",()=>Carved.Of("dead jaw",DeadJaw,new(-.15f,-.45f,-.52f),new(.72f,.45f,.12f),.025f,p=>new(p.Z>-.24f&&p.X>.35f?.12f:0,p.Z>-.27f&&p.X>.35f?0:.35f,0)),skin,.06f,1.88f,t=>new(new Basis(SY,Gape(t)),new(.02f,0,-.14f)),.2f,.34f);
        void On1(Piece q,float until=1.7f,float from=.1f)=>HcSpan(On(q,skull),from,until,.04f);
        foreach(int k in new[]{-1,1}){On1(Lit(f.Ovoid("Dead eye",new(.42f,k*.2f,.05f),SX,k<0?.19f:.14f,.17f,RotGreen,Surface.Plain),.55f));On1(f.Ovoid("Slit",new(.5f,k*.2f,.05f),SZ,.045f,.15f,GraveDark,Surface.Plain));}
        for(int j=0;j<20;j++){float a=-1.5f+.158f*j,back=-.12f-.3f*Frac(j*.618f),len=.3f+.42f*Frac(j*.37f);var o=new Vector3(back,MathF.Sin(a)*.46f,MathF.Cos(a)*.44f+.12f);On1(Forged(f,skull,"Dead hair",[o*.86f,o*1.1f+new Vector3(-.1f,0,.04f),o*1.12f+new Vector3(-.2f-len*.6f,MathF.Sin(a)*.12f,-.06f),o+new Vector3(-.26f-len,MathF.Sin(a)*.3f,-.18f-.3f*Frac(j*.71f))],SY,'F',.034f,j%4==0?RotBruise:new Color("1d1620"),Surface.Bark),1.62f,.3f);}
        HcLamp(skull,c,RotGreen,4.4f,2f,.1f,1.6f);
        // Slime where it bounces, and a road of bad air behind it.
        InkStroke(f,"Slime road",t=>(Way(t)-side*0)with{Z=.09f},t=>(.37f,Math.Clamp(t,.38f,stop)),SZ,side,.15f,.3f,.38f,1.86f,(RotGreen,new Color("5f9c1e"),new Color("26380f")));
        for(int j=0;j<3;j++){float at=.36f+(.16f*(j+1));var on=Way(at)with{Z=.1f};Fume(f,null,"Bounce air",PuffRing,(FogGreen,RotPale,RotGreen),.7f,at,at+.55f,t=>Put(on+SZ*.12f,Basis.Identity,.45f+.6f*Ease(t,at,at+.4f)),null,new Vector2(8,1.4f));Spatter(f,on,default,5,at,.8f,RotGreen,RotDeep);}
        // The jaw drops and the breath goes to both of them at once.
        Vector3 Mouth(float t)=>Way(t)+Spin(t)*(new Vector3(.42f,0,-.36f)*big);
        for(int k=0;k<c.Marks.Length;k++){
            int m=c.Marks[k];var chest=HcChest(c,m);var foot=HcFoot(c,m);bool taken=!s.Resisted;int kk=k;
            for(int j=0;j<2;j++){int jj=j;var from=Mouth(hit);var way=chest-from;float len=way.Length();
                Fume(f,null,"Foul breath",()=>Turnery(Enumerable.Range(0,12).Select(i=>{float u=i/11f;return(R:.1f+.62f*MathF.Pow(u,.8f)+.08f*MathF.Sin(u*9+jj),Z:u);}).ToArray(),30,.12f,5),(FogGreen,RotPale,RotGreen),.95f-.25f*j,.93f,1.62f,t=>{var a=Mouth(Math.Min(t,1.3f));var v=chest-a;return new(Stand(v.Cross(SZ).Normalized(),v)*Basis.FromScale(new Vector3(1-.3f*jj,1-.3f*jj,v.Length()*1.06f)),a);},(q,t)=>{q.SetShaderParameter("reach",1.25f*Math.Clamp((t-.93f)/(hit-.93f),.02f,1));q.SetShaderParameter("tail",1.1f*Ease(t,1.24f,1.6f));},new Vector2(7,3),1.8f);}
            Fume(f,null,"Clinging air",()=>Turnery(Enumerable.Range(0,14).Select(i=>{float u=i/13f;return(R:.75f+.18f*MathF.Sin(u*8),Z:2.1f*u);}).ToArray(),32,.1f,4),(FogGreen,RotPale,RotGreen),.8f,hit,1.86f,t=>Put(foot+SZ*.05f,new Basis(SZ,t*2),.8f+.35f*Ease(t,hit,1.5f)),(q,t)=>q.SetShaderParameter("reach",1.3f*Ease(t,hit-.02f,hit+.2f)),new Vector2(6,2),2.4f);
            HcBurst(c,HcWorld(m),hit,2.8f,8);Pop(f.Light("Breathed on",chest+face*.6f,2.9f,RotPale,Surface.Starburst,.95f),hit-.01f,.2f);Stagger(c,m,hit,d,taken?.2f:.08f,taken?-.12f:-.04f,.55f);
            // Awakened, the breath also puts out one blessing.
            if(s.Improved){
                var at=chest+face*.45f;var crest=f.Hub("Blessing",default);HcSpan(crest,.1f,hit+.01f,.02f);crest.Animate=(p,l)=>p.Node.Position=at+SZ*(.05f*MathF.Sin(l*5));
                void B(Piece q)=>HcSpan(On(q,crest),.1f,hit+.01f,.02f);B(f.Light("Blessing glow",default,1.77f,GorgetBlue,Surface.Corona,.93f));B(Lit(f.Ovoid("Blessing seed",default,SZ,.27f,.35f,AquaEdge,Surface.Plain),.85f));
                for(int j=0;j<8;j++){var o=x.Rotated(face,j*.785f);var shard=f.Limb("Blessing shard",at+o*.1f,at+o*.42f,.22f,j%2==0?GorgetBlue:RotGreen,Surface.Ivory,kind:Shape.FacetedBlade);Brief(shard,hit,.36f);shard.Travel=o*.8f-SZ*.5f;shard.SwingDegrees=140;}
            }
        }
        HcGrow(f.Floor("Blighted turf",SZ*.05f,c.Spread*1.9f,RotDeep,Surface.Corona,.7f),hit,.2f,1.86f,.3f);
        return 0;
    }

    // A flat ribbon wound up a cone. UV.y runs along it.
    static ArrayMesh Coil(float turns,float low,float high,float tall,float wide)
    {
        var tool=new SurfaceTool();tool.Begin(Mesh.PrimitiveType.Triangles);const int n=72;
        for(int j=0;j<=n;j++){float u=j/(float)n,a=u*turns*MathF.Tau,r=Mathf.Lerp(low,high,u);var o=new Vector3(MathF.Cos(a),MathF.Sin(a),0);foreach(int k in new[]{-1,1}){tool.SetNormal((o+SZ*(.35f*k)).Normalized());tool.SetUV(new(k*.5f+.5f,u));tool.AddVertex(o*(r+.12f*k*wide)+SZ*(tall*u+k*wide*.5f));}}
        for(int j=0;j<n;j++){int b=j*2;foreach(int q in new[]{b,b+2,b+3,b,b+3,b+1})tool.AddIndex(q);}
        return tool.Commit();
    }
    static ArrayMesh LowBank()=>Turnery([(.02f,.3f),(.25f,.36f),(.5f,.3f),(.78f,.17f),(1f,.02f)],40,.09f,5);

    // ── Sickly Fog · the fever mask ──────────────────────────────────────────
    static float MaskHoles(Vector3 p)
    {
        float d=1e6f;foreach(int s in new[]{-1,1}){d=Math.Min(d,Egg(p,new(.42f,s*.26f,.14f),new(.12f,.12f,.12f)));for(int j=0;j<3;j++)d=Math.Min(d,Egg(p,new(.76f+.14f*j,s*(.19f-.035f*j),-.12f-.07f*j),new(.03f,.07f,.055f)));}
        return Math.Min(d,Egg(p,new(1.4f,0,-.56f),new(.09f,.035f,.05f)));
    }
    static float FeverMask(Vector3 p)
    {
        float d=Join(Egg(p,new(0,0,.05f),new(.5f,.43f,.55f)),Chain(p,.1f,(new(.28f,0,.0f),.33f),(new(.7f,0,-.1f),.215f),(new(1.12f,0,-.29f),.11f),(new(1.42f,0,-.54f),.03f)),.16f);
        d=Join(d,Chain(p,.05f,(new(.4f,0,.36f),.04f),(new(.75f,0,.13f),.035f),(new(1.14f,0,-.17f),.025f)),.05f);
        foreach(int s in new[]{-1,1}){var axis=new Vector3(.76f,s*.65f,.08f).Normalized();d=Join(d,Hoop(p,new(.42f,s*.27f,.14f),axis,.155f,.04f),.03f);}
        // A cowl that has rotted to points.
        float a=MathF.Atan2(p.Y,p.X),hem=-.8f+.13f*MathF.Sin(a*7)+.08f*MathF.Sin(a*11+1);float cowl=Egg(p,new(-.16f,0,-.5f),new(.62f,.62f,.5f));cowl=MathF.Max(Bite(cowl,Egg(p,new(-.16f,0,-.62f),new(.53f,.53f,.5f)),.03f),hem-p.Z);d=Join(d,cowl,.08f);
        return Bite(d,MaskHoles(p),.025f);
    }
    static float FeverHat(Vector3 p)
    {
        float a=MathF.Atan2(p.Y,p.X),r=new Vector2(p.X,p.Y).Length();var q=p-SZ*(.06f*MathF.Sin(a*3+.6f)*r-.13f*r*r);
        float d=Join(Egg(q,new(0,0,0),new(.98f,.92f,.055f)),Chain(p,.06f,(new(0,0,.03f),.4f),(new(-.02f,0,.38f),.36f),(new(-.08f,0,.6f),.3f)),.1f);d=Bite(d,Egg(p,new(-.06f,0,1.0f),new(.3f,.2f,.18f)),.08f);
        return Join(d,Hoop(p,new(0,0,.14f),SZ,.4f,.045f),.02f);
    }
    float FeverBreath(Casting c)
    {
        c.Beats(.72f,1.32f,1.78f,2.68f);
        const float hit=1.6f,blow=1.36f;
        var f=WakeRoom(c,2.86f);var s=PlagueStudy!;var face=HcCam(c);var x=SZ.Cross(face);var home=HcFoot(c,c.Who.Id);var d=(-home with{Z=0}).Normalized();
        Color ember=new("ff8a2a"),hot=new("ffd36a");var hide=new RotSkin(new("5a3c2e"),new("2c1c1c"),ember,ember,.55f,3.2f,.38f,.1f,.2f,.04f);
        // The mask stands beyond them and leans in over their heads.
        var seat=d*1.15f+face*.1f+SZ*2.42f;var toward=(-d*.55f+face*.75f-SZ*.12f).Normalized();
        Transform3D Mask(float t){
            float back=Ease(t,.78f,1.24f)*(1-Ease(t,1.3f,blow+.08f)),push=Ease(t,1.3f,blow+.08f)*(1-Ease(t,1.85f,2.25f));
            var at=seat-SZ*(1.1f*(1-Ease(t,.08f,.6f)))+toward*(.55f*push-.35f*back)+SZ*(.28f*back-.3f*push+.05f*MathF.Sin(t*3.4f));var look=Stand((toward+SZ*(.32f*back-.42f*push)).Normalized(),SZ);
            return Put(at,look*new Basis(SX,.05f*MathF.Sin(t*2.6f)),1.55f*(1+.07f*back));
        }
        void Heat(ShaderMaterial q,float t){q.SetShaderParameter("heart",ember.Lerp(hot,.5f)*(.5f+1.3f*Ease(t,.8f,1.35f)*(1-Ease(t,1.8f,2.2f))));}
        Flesh(f,null,"Fever mask",()=>Carved.Of("fever mask",FeverMask,new(-.85f,-.72f,-1f),new(1.52f,.72f,.66f),.034f,p=>new(Near(MaskHoles(p),.035f),p.X>.62f&&MathF.Abs(MathF.Sin(p.X*26))<.18f?1:p.Z<-.45f?.9f:0,0)),hide,.08f,2.56f,Mask,.42f,.4f,Heat);
        Flesh(f,null,"Fever hat",()=>Carved.Of("fever hat",FeverHat,new(-1.08f,-1.02f,-.34f),new(1.08f,1.02f,.95f),.042f,p=>new(0,MathF.Abs(p.Z-.14f)<.06f&&p.Z>.05f&&new Vector2(p.X,p.Y).Length()<.5f?1:.35f,0)),hide with{Base=new("332a30"),Second=new("8a4a1c"),Ember=.35f},.14f,2.52f,t=>{var m=Mask(t);return m*Put(new(-.08f,0,.42f),new Basis(SY,.12f),1);},.42f,.4f);
        foreach(int k in new[]{-1,1}){var lens=f.Hub("Lens",default);HcSpan(lens,.3f,2.3f,.02f);lens.Animate=(p,l)=>{var m=Mask(l+.3f);p.Node.Transform=m*Put(new(.46f,k*.29f,.14f),Basis.Identity,1);};HcSpan(On(Lit(f.Ovoid("Lens glass",default,new(.76f,k*.65f,.08f),.27f,.12f,ember,Surface.Plain),.9f),lens),.3f,2.3f,.1f);HcSpan(On(f.Light("Lens fire",new(.1f,k*.08f,0),.62f,hot,Surface.Corona,.7f),lens),.3f,2.3f,.1f);}
        Vector3 Tip(float t)=>Mask(t)*new Vector3(1.46f,0,-.6f);
        // It draws breath first: lit grains run up into the beak.
        for(int j=0;j<14;j++){var from=new Vector3(MathF.Cos(j*2.4f)*1.7f,MathF.Sin(j*2.4f)*1.7f,.15f+.1f*(j%4));float at=.78f+.03f*(j%7);var to=Tip(at+.36f);var mote=Lit(f.Ovoid("Drawn grain",from,SZ,.07f,.2f,j%2==0?hot:ember,Surface.Plain),1f);mote.Path.AddRange([from,from.Lerp(to,.4f)+SX.Rotated(SZ,j*2.4f+1.4f)*.6f,to]);Brief(mote,at,.36f);mote.FadeOut=.05f;}
        // One long breath to the ground between them.
        var ground=SZ*.12f;Fume(f,null,"Fever breath",()=>Turnery(Enumerable.Range(0,14).Select(i=>{float u=i/13f;return(R:.07f+.85f*u*u+.05f*MathF.Sin(u*11),Z:u);}).ToArray(),32,.1f,5),(new("8a5a14"),new("ffe08a"),ember),1f,blow,2.1f,t=>{var a=Tip(t);var v=ground-a;return new(Stand(v.Cross(x).Normalized(),v)*Basis.FromScale(new(1,1,v.Length())),a);},(q,t)=>{q.SetShaderParameter("reach",1.3f*Ease(t,blow,1.54f));q.SetShaderParameter("tail",1.1f*Ease(t,1.72f,2.1f));},new Vector2(8,4),2.2f);
        // It pools and turns in uneven eddies, never one flat ring.
        for(int j=0;j<9;j++){
            float a=j*2.4f,far=j==0?0:.75f+.34f*(j%4),from=1.5f+.02f*j,big=1.05f+.32f*(j%3);var at=new Vector3(MathF.Cos(a)*far*1.25f,MathF.Sin(a)*far*1.25f,.05f);float dir=j%2==0?1:-1;
            Fume(f,null,"Low eddy",LowBank,(j%3==0?new("7d4a12"):FogOchre,FogPale,ember),1.25f,from,2.72f-.03f*(j%4),t=>Put(at*Ease(t,from-.12f,from+.35f)+SZ*.05f,new Basis(SZ,dir*(t*1.7f+j)),big*(.35f+.65f*Ease(t,from,from+.35f)+.12f*(t-1.6f))),(q,t)=>q.SetShaderParameter("reach",1.25f),new Vector2(5,2.4f),dir*4.2f);
        }
        HcGrow(f.Floor("Fever turf",SZ*.05f,c.Spread*2f,ember,Surface.Corona,.55f),1.5f,.2f,2.66f,.4f);HcLamp(f.Hub("Fever lamp",SZ*1.4f),c,ember,8,2.8f,1.2f,2.3f);
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m);var chest=HcChest(c,m);bool ill=!s.Resisted;
            // The fog winds up each of them and closes at the throat.
            for(int j=0;j<2;j++){int jj=j;Fume(f,null,"Winding fog",()=>Coil(1.7f,.95f,.42f,1.75f,.42f),(FogOchre,FogPale,ember),1f,1.5f,ill?2.5f:2.0f,t=>Put(foot+SZ*.05f,new Basis(SZ,jj*MathF.PI+t*2.2f),1+(ill?0:.8f*Ease(t,hit,1.95f))),(q,t)=>{q.SetShaderParameter("reach",1.35f*Ease(t,1.48f,hit+.02f));q.SetShaderParameter("tail",ill?0:1.1f*Ease(t,1.66f,1.95f));},new Vector2(2,7),.6f);}
            HcBurst(c,HcWorld(m),hit,2.6f,6);Pop(f.Light("Fever",chest+face*.6f,3f,hot,Surface.Starburst,.95f),hit-.01f,.22f);Pop(f.Light("Fever glow",chest+face*.5f,2.2f,ember,Surface.Corona,.9f),hit+.05f,.5f);Stagger(c,m,hit,d,ill?.12f:.05f,ill?.12f:-.03f,.7f);
            if(ill){for(int j=0;j<6;j++){var o=x.Rotated(face,j*1.05f);HcGrow(Lit(f.Ovoid("Fever boil",chest+face*.38f+o*(.13f+.07f*(j%3)),face,.13f,.12f,j%2==0?ember:FogPale,Surface.Plain),.8f),hit+.08f+.04f*j,.1f,2.6f,.15f);}}
        }
        return 0;
    }

    // ── Lead Feet · the ankle moulds ─────────────────────────────────────────
    static float LeadBoots(Vector3 p,float fat)
    {
        float d=1e6f;foreach(int s in new[]{-1,1}){float b=Join(Chain(p,.08f,(new(0,s*.25f,.98f),.17f+fat),(new(0,s*.24f,.5f),.165f+fat),(new(0,s*.24f,.16f),.17f+fat)),Join(Egg(p,new(.2f,s*.26f,.13f),new(.36f+fat,.19f+fat,.17f+fat)),Slab(p,new(.14f,s*.26f,.05f),new(.42f+fat,.21f+fat,.06f),.03f),.05f),.1f);d=Math.Min(d,b);}
        return d;
    }
    static float SolidBoots(Vector3 p)
    {
        float d=LeadBoots(p,0);float a=MathF.Atan2(p.Y,p.X);foreach(int s in new[]{-1,1}){d=Join(d,Hoop(p,new(0,s*.25f,.98f+.03f*MathF.Sin(a*5)),SZ,.19f,.055f),.05f);d=Join(d,Hoop(p,new(.02f,s*.25f,.42f),(SZ+SX*.3f).Normalized(),.185f,.04f),.04f);
            foreach(var (y,z,l) in new[]{(.12f,.9f,.34f),(-.1f,.88f,.48f),(.03f,.92f,.26f)})d=Join(d,Rod(p,new(.13f,s*.25f+y,z),new(.17f,s*.25f+y,z-l),.045f,.055f),.05f);}
        return MathF.Max(d,-p.Z);
    }
    static float MouldHalf(Vector3 p)
    {
        float d=Slab(p,new(0,-.42f,.6f),new(.72f,.42f,.6f),.09f);
        foreach(float z in new[]{.22f,.98f})d=Join(d,Slab(p,new(0,-.44f,z),new(.78f,.46f,.07f),.03f),.02f);foreach(int s in new[]{-1,1})d=Join(d,Rod(p,new(s*.42f,-.8f,.1f),new(s*.42f,-.8f,1.1f),.09f,.09f),.04f);
        d=Join(d,Chain(p,.03f,(new(-.24f,-.86f,.6f),.05f),(new(-.2f,-1.06f,.6f),.05f),(new(.2f,-1.06f,.6f),.05f),(new(.24f,-.86f,.6f),.05f)),.05f);
        d=MathF.Max(d,p.Y);return Bite(d,MathF.Min(MouldRoom(p),Rod(p,new(.24f,0,1.0f),new(.3f,0,1.5f),.16f,.3f)),.03f);
    }
    static float MouldRoom(Vector3 p)=>Math.Min(LeadBoots(new(p.X+.05f,p.Y-.25f,p.Z-.08f),.03f),LeadBoots(new(p.X+.05f,p.Y+.25f,p.Z-.08f),.03f));
    static float Ingot(Vector3 p)
    {
        float tuck=1-.28f*Math.Clamp((p.Z+.2f)/.4f,0,1);var q=new Vector3(p.X/tuck,p.Y/tuck,p.Z);float d=Slab(q,default,new(.74f,.33f,.21f),.05f)*.8f;return Bite(d,IngotStamp(p),.025f);
    }
    static float IngotStamp(Vector3 p)
    {
        float d=1e6f;foreach(int s in new[]{-1,1}){d=Math.Min(d,Egg(p,new(s*.15f,-.3f,.03f),new(.085f,.1f,.08f)));d=Math.Min(d,Rod(p,new(s*.36f,-.31f,-.12f),new(s*.54f,-.3f,.1f),.035f,.035f));d=Math.Min(d,Rod(p,new(s*.54f,-.31f,-.12f),new(s*.36f,-.3f,.1f),.035f,.035f));}
        return Math.Min(d,Slab(p,new(0,-.31f,-.12f),new(.16f,.08f,.03f),.02f));
    }
    float LeadFeet(Casting c)
    {
        c.Beats(.66f,1.4f,1.76f,2.68f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.86f);var s=PlagueStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var crown=HcCrown(c,m);
        Color cold=new("8fdcff"),white=new("eafaff");var lead=new RotSkin(new("8d9bb0"),new("536078"),cold,cold,.5f,3f,.28f,.55f,.35f,.05f);var iron=new RotSkin(new("4c4a5c"),new("2b2836"),new("3f8fd6"),cold,.35f,2.6f,.5f,.4f,.12f,.035f);
        // A pig of lead hangs over the foe. Cold light, not fire, makes it run.
        var hang=crown+SZ*1.5f;var show=Stand(x,SZ);
        Flesh(f,null,"Lead pig",()=>Carved.Of("lead pig",Ingot,new(-.85f,-.42f,-.3f),new(.85f,.42f,.3f),.026f,p=>new(Near(IngotStamp(p),.03f),0,0)),lead,.06f,1.56f,t=>{float gone=Ease(t,.78f,1.5f);var b=show*new Basis(SX,-.2f)*new Basis(SY,.07f*MathF.Sin(t*4));return new(b*Basis.FromScale(new Vector3(1-.45f*gone,1-.35f*gone,1-.62f*gone)*1.35f),hang+SZ*(.05f*MathF.Sin(t*5)+.8f*(1-Ease(t,.06f,.4f))));},.3f,.1f,(q,t)=>{q.SetShaderParameter("base",lead.Base.Lerp(cold,.4f*Ease(t,.6f,1.2f)));q.SetShaderParameter("ember",.5f+1.4f*Ease(t,.55f,1.1f));});
        HcGrow(f.Light("Lead glow",hang+face*.3f,2.6f,cold,Surface.Corona,.6f),.3f,.3f,1.5f,.15f);HcLamp(f.Hub("Lead lamp",hang),c,cold,6,2f,.3f,1.6f);
        // Two iron halves lie open like cups on either side of the feet.
        float Wide(float t){float o=Ease(t,.3f,.6f);if(t>1.44f){float u=Math.Clamp((t-1.44f)/(hit-1.44f),0,1);o=1-u*u;}if(t>hit)o=.03f*MathF.Abs(MathF.Sin((t-hit)*36))*MathF.Exp(-10*(t-hit));if(t>1.86f)o=Ease(t,1.86f,2.06f);return o;}
        var toward=Stand(face,SZ);
        foreach(int k in new[]{-1,1})
            Flesh(f,null,"Boot mould",()=>Carved.Of("boot mould",MouldHalf,new(-.88f,-1.2f,-.06f),new(.88f,.06f,1.3f),.034f,p=>new(p.Y>-.36f?.9f*Near(MouldRoom(p),.05f):0,MathF.Abs(p.Z-.22f)<.08f||MathF.Abs(p.Z-.98f)<.08f?.9f:0,0)),iron,.26f,2.36f,t=>{float o=Wide(t);var b=k>0?toward*new Basis(SZ,MathF.PI):toward;return Put(foot-x*0+x*(k*(.02f+.8f*o))*(toward.Y.Dot(x)>0?1:-1),new Basis(face,-k*1.05f*o*(toward.Y.Dot(x)>0?1:-1))*b,1.02f);},.26f,.26f,(q,t)=>q.SetShaderParameter("heart",cold.Lerp(white,.4f)*(.12f+1.1f*Ease(t,.86f,1.4f))*(1-.85f*Ease(t,1.7f,2f))));
        // Long strings of it fall to the left, to the right, and fill both.
        for(int j=0;j<7;j++){
            int k=j%2==0?-1:1;float at=.74f+.1f*j;var from=hang+x*(k*(.5f-.06f*j))-SZ*.25f;var to=foot+x*(k*.95f)+face*.12f+SZ*.5f;
            InkStroke(f,"Lead string",t=>{float u=Math.Clamp((t-at)/.24f,0,1);return from.Lerp(to,u*.55f)with{Z=Mathf.Lerp(from.Z,to.Z,u*u)};},t=>(Math.Clamp(t-.13f,at,at+.238f),Math.Clamp(t,at+.004f,at+.24f)),face,x,.11f,.3f,at,at+.38f,(cold,new Color("7fb4dc"),lead.Base));
            var gout=Lit(f.Ovoid("Lead drop",from,SZ,.2f,.34f,new Color("a9c6dd"),Surface.Bronze),.35f);gout.Path.AddRange(Enumerable.Range(0,7).Select(i=>{float u=i/6f;return from.Lerp(to,u*.55f)with{Z=Mathf.Lerp(from.Z,to.Z,u*u)};}));Brief(gout,at,.24f);gout.FadeOut=.01f;
            for(int i=0;i<4;i++){var o=x*(k*.1f)+SX.Rotated(SZ,i*1.6f+j);var fleck=Lit(f.Ovoid("Lead fleck",to,SZ,.06f,.09f,cold,Surface.Plain),.8f);Arc(fleck,to,(to+o*.55f)with{Z=.05f},.35f,7);Brief(fleck,at+.24f,.26f);}
        }
        // They shut on the ankles. What is left runs out over the top and sets.
        Flesh(f,null,"Lead boots",()=>Carved.Of("lead boots",SolidBoots,new(-.36f,-.62f,-.04f),new(.72f,.62f,1.2f),.028f,p=>new(.18f*Near(MathF.Abs(p.Z-.98f),.12f),.4f*Near(MathF.Abs(p.Z-.45f),.1f),0)),lead,hit,2.7f,t=>Put(foot+SZ*.01f,toward,1.0f),0,.24f,(q,t)=>{float set=Ease(t,1.8f,2.2f);q.SetShaderParameter("base",white.Lerp(lead.Base,set));q.SetShaderParameter("ember",1.6f-1.1f*set);});
        for(int j=0;j<16;j++){var o=SX.Rotated(SZ,j*.393f);var from=foot+o*.4f+SZ*1.1f;var gout=Lit(f.Ovoid("Pressed lead",from,o+SZ,.1f+.03f*(j%3),.24f,j%3==0?cold:white,Surface.Plain),.6f);Arc(gout,from,foot+o*(1.1f+.2f*(j%3))+SZ*.05f,.6f+.15f*(j%4),9);Brief(gout,hit+.005f*(j%4),.38f);gout.FadeOut=.03f;}
        for(int j=0;j<7;j++){float at=hit+.05f*j,a=j*2.4f;int jj=j;var o=SX.Rotated(SZ,a);Fume(f,null,"Quench steam",()=>Turnery([(.1f,0),(.3f,.2f),(.42f,.5f),(.38f,.85f),(.2f,1.15f),(.04f,1.3f)],22,.14f,4),(new("7fa6c4"),white,cold),.8f,at,at+.75f,t=>Put(foot+o*(.35f+.8f*(t-at))+SZ*(.75f+1.3f*(t-at)),new Basis(SZ,t*2+jj),.55f+.8f*Ease(t,at,at+.6f)),null,new Vector2(5,2f));}
        HcBurst(c,HcWorld(m,.2f),hit,3.6f,10);Pop(f.Light("Moulds shut",foot+SZ*.8f+face*.9f,3.8f,white,Surface.Starburst,1),hit-.01f,.22f);HcGrow(f.Floor("Sunk turf",foot+SZ*.05f,3.4f,cold,Surface.Fracture,.9f),hit,.08f,2.66f,.3f);Brief(f.Floor("Weight ring",foot+SZ*.07f,4.6f,cold,Surface.Wave,.9f),hit,.45f,.3f);
        Stagger(c,m,hit,-face,.0f,.1f,.7f);Stagger(c,m,2.1f,x,.0f,.12f,.45f);
        return 0;
    }

    // ── Stale Air · the hanging lungs ────────────────────────────────────────
    static float LungTree(Vector3 p)
    {
        float d=1e6f;foreach(int s in new[]{-1,1}){d=Math.Min(d,Chain(p,.03f,(new(0,0,.34f),.09f),(new(0,s*.2f,.18f),.075f),(new(.05f,s*.34f,-.05f),.055f)));foreach(var (y,z) in new[]{(.52f,.1f),(.3f,-.38f),(.56f,-.35f),(.4f,-.68f)})d=Math.Min(d,Chain(p,.02f,(new(.16f,s*.33f,-.02f),.04f),(new(.27f,s*(.33f+y)*.5f,z*.5f),.034f),(new(.25f,s*y,z),.018f)));}
        return d;
    }
    static float Lungs(Vector3 p)
    {
        float d=1e6f;foreach(int s in new[]{-1,1}){
            float a=Egg(p,new(0,s*.33f,.05f),new(.26f,.24f,.38f)),b=Egg(p,new(.01f,s*.41f,-.28f),new(.3f,.28f,.36f)),g=Egg(p,new(-.02f,s*.44f,-.55f),new(.29f,.3f,.27f));
            float side=Join(Join(a,b,.05f),g,.045f);side=Join(side,Egg(p,new(.12f,s*.23f,-.42f),new(.2f,.14f,.26f)),.04f);d=Math.Min(d,side);
        }
        return Join(d,LungTree(p),.05f);
    }
    static float Shred(Vector3 p,int k)
    {
        float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X)+k*1.3f;float skin=MathF.Abs(p.Z-.13f*MathF.Sin(p.X*5+k)-.3f*p.Y*p.Y+.04f)-.018f;return MathF.Max(skin*.7f,r*(1+.35f*MathF.Abs(MathF.Sin(a+k)))-(.36f+.08f*MathF.Sin(a*5)+.05f*MathF.Sin(a*9+1)));
    }
    static float WindPipe(Vector3 p){float d=Chain(p,.04f,(new(0,0,.3f),.095f),(new(.02f,0,.7f),.09f),(new(0,0,1.12f),.1f));for(int j=0;j<7;j++)d=Join(d,Hoop(p,new(.01f,0,.42f+.11f*j),SZ,.09f,.032f),.02f);return Bite(d,Rod(p,new(0,0,1.02f),new(0,0,1.4f),.065f,.075f),.02f);}
    float StaleLungs(Casting c)
    {
        c.Beats(.66f,1.38f,1.78f,2.68f);
        const float hit=1.6f;
        var f=WakeRoom(c,2.86f);var s=PlagueStudy!;var face=HcCam(c);var x=SZ.Cross(face);var home=HcFoot(c,c.Who.Id);var d=(-home with{Z=0}).Normalized();
        Color ochre=new("e0ad24"),bright=new("ffe787"),dust=new("8a6a1a");var dry=new RotSkin(new("a56b62"),new("64353f"),new("6fd06a"),bright,.45f,4.2f,.42f,0,.2f,.05f);var hang=SZ*2.45f+face*.25f;var show=Stand(face,SZ);
        // Two slow breaths, each fuller than the last, then one more than the skin can hold.
        float Full(float t)=>.62f+.2f*Ease(t,.5f,.76f)-.12f*Ease(t,.78f,.92f)+.62f*Ease(t,.94f,1.42f)+.22f*Ease(t,1.46f,hit)+.022f*MathF.Sin(t*70)*Ease(t,1.38f,1.5f);
        void Turning(ShaderMaterial q,float t){float u=Ease(t,.7f,1.5f);q.SetShaderParameter("base",dry.Base.Lerp(ochre,u));q.SetShaderParameter("second",dry.Second.Lerp(new Color("b0641c"),u));q.SetShaderParameter("vein",dry.Vein.Lerp(bright,u));q.SetShaderParameter("ember",.45f+1.5f*u);}
        var bob=(float t)=>hang+SZ*(.06f*MathF.Sin(t*3)-1.0f*(1-Ease(t,.06f,.45f)));
        Flesh(f,null,"Hanging lungs",()=>Carved.Of("lungs",Lungs,new(-.4f,-.85f,-.95f),new(.45f,.85f,.55f),.032f,p=>new(.65f*Near(LungTree(p),.03f),p.X<-.1f?.6f:0,.5f*Near(MathF.Abs(MathF.Abs(p.Y)-.02f),.05f))),dry,.06f,hit+.01f,t=>{float o=Full(t);return new(show*Basis.FromScale(new Vector3(.95f*o+.1f,o,.55f*o+.5f)*1.5f),bob(t));},.36f,0,Turning);
        Flesh(f,null,"Windpipe",()=>Carved.Of("windpipe",WindPipe,new(-.2f,-.2f,.18f),new(.22f,.2f,1.3f),.022f,p=>new(p.Z>1.06f?.5f:0,.5f*MathF.Abs(MathF.Sin(p.Z*28)),0)),dry with{Base=new("c9b08a"),Second=new("8f6a52")},.06f,2.3f,t=>{float g=Math.Max(0,t-hit);return Put(bob(Math.Min(t,hit))-SZ*(2.6f*g*g)+SZ*(.5f*g),new Basis(face,g*1.8f)*show,1.5f);},.36f,.25f);
        // Air is drawn off the field and up into the open pipe.
        for(int j=0;j<4;j++){int jj=j;float from=.46f+.13f*j;Fume(f,null,"Drawn air",()=>Coil(1.4f,1.0f,.1f,1f,.2f),(new("5f7f4a"),new("cfe8a0"),bright),.9f,from,from+.7f,t=>new(new Basis(SZ,jj*1.57f-t*4)*Basis.FromScale(new(1.7f,1.7f,(bob(t).Z+1.6f))),face*.25f+SZ*.05f),(q,t)=>{q.SetShaderParameter("reach",1.3f*Ease(t,from,from+.35f));q.SetShaderParameter("tail",1.15f*Ease(t,from+.25f,from+.68f));},new Vector2(2,7),.5f);}
        HcGrow(f.Light("Turning air",hang+face*.4f,3.1f,ochre,Surface.Corona,.75f),.9f,.5f,hit,.02f);HcLamp(f.Hub("Air lamp",hang),c,ochre,8,2.8f,.8f,1.9f);
        // They split. Skin goes everywhere and the old air falls on both foes.
        for(int j=0;j<14;j++){
            int jj=j;var o=(show*new Vector3(.3f+.3f*(j%2),MathF.Cos(j*2.4f),MathF.Sin(j*2.4f)*.8f)).Normalized();var from=hang+o*.55f;var axis=o.Cross(SZ+x*.3f).Normalized();
            Flesh(f,null,"Lung shred",()=>Carved.Of("lung shred "+jj%3,p=>Shred(p,jj%3),new(-.5f,-.5f,-.3f),new(.5f,.5f,.3f),.026f,p=>new(.8f*Near(MathF.Abs(MathF.Sin(p.X*7+p.Y*4)*.12f),.02f),p.Z>.05f?.8f:0,0)),dry with{Base=j%2==0?ochre.Darkened(.1f):dry.Base,Ember=1.0f,Line=.07f},hit,2.06f+.03f*(j%5),t=>{float l=t-hit;return Put(from+o*((1.0f+1.7f*Frac(jj*.618f))*(1-MathF.Exp(-4.5f*l)))-SZ*((1.8f+1.6f*Frac(jj*.37f))*l*l),new Basis(axis,l*(4+jj%4))*show,.95f+.4f*Frac(jj*.53f));},0,.3f);
        }
        Pop(f.Light("Split",hang+face*.6f,5.2f,bright,Surface.Starburst,1),hit-.01f,.24f);
        for(int j=0;j<3;j++){float at=hit+.05f*j;Fume(f,null,"Old air",PuffRing,(dust,bright,ochre),1f,at,at+.8f,t=>Put(hang-SZ*(2.2f*Ease(t,at-.1f,at+.3f)),Basis.Identity,.9f+(2.7f-.5f*j)*Ease(t,at-.05f,at+.55f)),null,new Vector2(12,1.6f));}
        HcGrow(f.Floor("Dusty turf",SZ*.05f,c.Spread*2f,dust,Surface.Corona,.7f),hit,.2f,2.68f,.4f);Brief(f.Floor("Air ring",SZ*.07f,c.Spread*2.2f,bright,Surface.Wave,.9f),hit,.5f,.2f);
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m);var chest=HcChest(c,m);bool slow=!s.Resisted;
            HcBurst(c,HcWorld(m),hit,2.8f,8);Pop(f.Light("Blown",chest+face*.6f,2.8f,bright,Surface.Starburst,.95f),hit-.01f,.2f);Stagger(c,m,hit,(HcFoot(c,m)+d*.4f).Normalized(),slow?.12f:.18f,-.1f,slow?1.0f:.45f);
            // Slowed, a slack bell of it hangs on the foe and hardly turns. Resisted, it blows straight past.
            Fume(f,null,"Slack air",()=>Turnery([(.12f,2.15f),(.5f,2.05f),(.78f,1.7f),(.86f,1.2f),(.95f,.6f),(1.15f,.05f)],36,.08f,5),(dust,bright,ochre),slow?.85f:.6f,hit,slow?2.7f:2.0f,t=>Put(foot+(slow?default:d*(1.6f*Ease(t,hit,1.95f))),new Basis(SZ,.5f*t),1),(q,t)=>{q.SetShaderParameter("reach",1.3f*Ease(t,hit-.02f,hit+.14f));q.SetShaderParameter("drift",new Vector2(.12f,.18f));},new Vector2(6,2.4f),1.2f);
            if(slow){for(int j=0;j<8;j++){var o=SX.Rotated(SZ,j*.785f);var from=foot+o*(.7f+.1f*(j%3))+SZ*(1.9f-.15f*(j%4));Brief(Lit(f.Ovoid("Hanging dust",from,SZ,.07f,.09f,bright,Surface.Plain),.8f),1.7f+.03f*j,.85f,.4f).Travel=-SZ*.55f+o*.1f;}}
        }
        return 0;
    }

    // ── Last Meal · fork and knife ───────────────────────────────────────────
    static float Finial(Vector3 p,float z){float d=Join(Egg(p,new(0,0,z),new(.105f,.11f,.13f)),Egg(p,new(.03f,0,z-.11f),new(.075f,.07f,.07f)),.04f);foreach(int s in new[]{-1,1})d=Bite(d,Egg(p,new(.1f,s*.045f,z+.01f),new(.05f,.03f,.035f)),.01f);return d;}
    static float Grip(Vector3 p)
    {
        float d=Chain(p,.05f,(new(0,0,.3f),.042f),(new(0,0,.7f),.036f),(new(0,0,1.15f),.062f),(new(0,0,1.55f),.05f));foreach(var (z,r) in new[]{(.42f,.05f),(.5f,.062f),(1.42f,.06f),(1.5f,.07f)})d=Join(d,Hoop(p,new(0,0,z),SZ,r,.022f),.02f);
        for(int j=0;j<20;j++){float z=.78f+.03f*j,a=j*.9f;d=Join(d,Egg(p,new(.055f*MathF.Cos(a),.055f*MathF.Sin(a),z),new(.022f,.022f,.024f)),.02f);}
        return Join(d,Finial(p,1.7f),.03f);
    }
    static float MealFork(Vector3 p)
    {
        float d=Join(Grip(p),Chain(p,.05f,(new(0,0,.34f),.045f),(new(.02f,0,.12f),.07f)),.05f);d=Join(d,Chain(p,.06f,(new(.0f,-.25f,-.1f),.05f),(new(.03f,-.13f,.04f),.065f),(new(.03f,.13f,.04f),.065f),(new(0,.25f,-.1f),.05f)),.05f);
        for(int j=0;j<4;j++){float y=-.255f+.17f*j;d=Join(d,Chain(p,.03f,(new(.02f,y,-.05f),.05f),(new(-.06f,y,-.35f),.042f),(new(-.03f,y*.96f,-.64f),.032f),(new(.05f,y*.92f,-.86f),.008f)),.035f);}
        return d;
    }
    static float MealKnife(Vector3 p)
    {
        float blade=MathF.Max(Egg(p,new(0,-.02f,-.36f),new(.06f,.21f,.72f)),-(p.Y+.12f));blade=MathF.Max(blade,MathF.Abs(p.X)-Mathf.Lerp(.034f,.006f,Math.Clamp((p.Y+.1f)/.26f,0,1)));
        if(p.Z<.02f&&p.Z>-.72f)blade=MathF.Max(blade,p.Y-.15f-.016f*MathF.Abs(MathF.Sin(p.Z*34)));return Join(Grip(p),blade,.03f);
    }
    static float Morsel(Vector3 p)=>Bite(Join(Egg(p,default,new(.27f,.2f,.17f)),Egg(p,new(.13f,.05f,-.05f),new(.2f,.17f,.15f)),.1f),Egg(p,new(-.29f,.08f,.12f),new(.13f,.13f,.13f)),.04f);
    float LastMeal(Casting c)
    {
        c.Beats(.55f,.98f,1.38f,2.34f);
        const float hit=1.2f,feed=1.74f;
        var f=WakeRoom(c,2.5f);var s=PlagueStudy!;int m=c.Marks[0];var face=HcCam(c);var x=SZ.Cross(face);var foot=HcFoot(c,m);var chest=HcChest(c,m);var d=GunWay(c,chest);if(x.Dot(d)<0)x=-x;
        Color gold=new("ffd98a"),warm=new("ffb23e"),white=new("fff6d8");var plate=new RotSkin(new("d6a13a"),new("7a4a1c"),white,white,.35f,3.4f,.24f,.6f,.25f,.03f);var dish=new RotSkin(new("b9b2a0"),new("6d6250"),gold,gold,.4f,2.4f,.3f,.5f,.1f,.03f);
        Vector3 Mouth()=>W(Figures[c.Who.Id].GlobalPosition-c.Centre)+SZ*1.62f+d*.28f;
        // He is served: a wide old plate slides under the foe.
        Flesh(f,null,"Old plate",()=>Carved.Of("old plate",p=>{float r=new Vector2(p.X,p.Y).Length();float rim=Hoop(p,new(0,0,.13f),SZ,1.42f,.045f);float a=MathF.Atan2(p.Y,p.X);float bowl=MathF.Abs(p.Z-.12f*Math.Clamp((r-.85f)/.2f,0,1)*Math.Clamp((r-.85f)/.2f,0,1)*1f-.03f)-.03f;bowl=MathF.Max(bowl,r-1.42f);float cut=Hoop(p,new(0,0,.05f),SZ,.82f,.022f);return Bite(Join(bowl*.7f,rim,.03f),Math.Min(cut,MathF.Max(MathF.Abs(MathF.Sin(a*9))*.1f*r-.018f,MathF.Max(MathF.Abs(r-1.2f)-.1f,.09f-p.Z))),.015f);},new(-1.5f,-1.5f,-.05f),new(1.5f,1.5f,.22f),.044f,p=>{float r=new Vector2(p.X,p.Y).Length();return new(.8f*Near(MathF.Abs(r-.82f),.035f)+.5f*Near(MathF.Abs(r-1.2f),.1f)*(MathF.Abs(MathF.Sin(MathF.Atan2(p.Y,p.X)*9))<.2f?1:0),r>1.32f?.8f:0,0);}),dish,.16f,2.36f,t=>Put(foot+SZ*(.03f-.3f*(1-Ease(t,.16f,.42f))),new Basis(SZ,.3f*t),.92f),.3f,.3f);
        // Fork and knife hang crossed over him for a moment, then both come down in one stroke.
        var up=(SZ*.9f+x*.36f+face*.2f).Normalized();var forkSet=Stand((face-x*.2f)-up*(face-x*.2f).Dot(up),up);
        Vector3 Tines(float t){
            var high=chest+up*1.75f+SZ*.2f;float rise=Ease(t,.22f,.6f);if(t<.98f)return high+SZ*(.05f*MathF.Sin(t*6)-.5f*(1-rise));float u=Math.Clamp((t-.98f)/(hit-.98f),0,1);var on=chest+up*.42f;if(t<=hit+.12f)return high.Lerp(on,u*u);
            float v=Ease(t,hit+.12f,feed);var mouth=Mouth()+up*1.35f;return on.Lerp(mouth,v)+SZ*(.7f*Crest(v))+up*(1.1f*Ease(t,feed+.06f,2.15f));
        }
        Flesh(f,null,"Fork",()=>Carved.Of("meal fork",MealFork,new(-.2f,-.42f,-.95f),new(.2f,.42f,1.92f),.0245f,p=>new(p.Z<-.55f?.35f:Near(MathF.Abs(p.Z-1.7f),.02f)*.3f,p.Z>.76f&&p.Z<1.4f?.8f:0,0)),plate,.2f,2.2f,t=>Put(Tines(t),forkSet,1.52f),.34f,.26f,(q,t)=>q.SetShaderParameter("ember",.35f+1.2f*Crest((t-1.0f)/.5f)));
        var along=(x*.84f-SZ*.5f+face*.14f).Normalized();var lift=(SZ*.82f+x*-.52f+face*.24f).Normalized();lift=(lift-along*lift.Dot(along)).Normalized();
        Vector3 Blade(float t){var high=chest-along*1.75f+SZ*.25f;float rise=Ease(t,.3f,.66f);if(t<1.0f)return high+SZ*(.05f*MathF.Sin(t*6+2)-.5f*(1-rise));float u=Math.Clamp((t-1.0f)/.32f,0,1);return high.Lerp(chest+along*1.1f-SZ*.2f,u)+face*(.35f*Crest(u))+lift*.55f*0;}
        Flesh(f,null,"Knife",()=>Carved.Of("meal knife",MealKnife,new(-.16f,-.2f,-1.12f),new(.16f,.24f,1.92f),.0225f,p=>new(p.Z<.1f?.9f*Near(MathF.Abs(p.Y-.15f),.045f):0,p.Z>.76f&&p.Z<1.4f?.8f:0,0)),plate with{Base=new("e6d3a0")},.28f,1.72f,t=>Put(Blade(t)+lift*.55f,Stand(along.Cross(lift),lift),1.45f),.34f,.26f);
        InkStroke(f,"Knife light",t=>Blade(t)-lift*.2f,t=>(Math.Max(1.02f,t-.13f),Math.Clamp(t,1.024f,1.32f)),face,SZ,.11f,.2f,1.02f,1.5f,(white,gold,warm));
        HcBurst(c,HcWorld(m),hit,3.8f,8);Pop(f.Light("Cut",chest+face*.6f,3.9f,white,Surface.Starburst,1),hit-.01f,.2f);Slivers(f,chest+face*.3f,along,1.5f,9,gold,hit,.1f);Stagger(c,m,hit,d,.24f,-.14f,.6f);
        // What the fork lifts is a cut of the foe's own warmth. Blocked by a ward, it lifts nothing.
        if(!s.Clean){
            var meat=new RotSkin(warm,new("e0561e"),white,white,1.5f,5f,.3f,0,.6f,.09f);
            Flesh(f,null,"Warm morsel",()=>Carved.Of("morsel",Morsel,new(-.45f,-.4f,-.35f),new(.45f,.4f,.35f),.028f,p=>new(.35f,p.Z<0?.6f:0,0)),meat,hit+.02f,feed+.14f,t=>Put(Tines(t)-up*1.12f,forkSet*new Basis(SX,.2f*MathF.Sin(t*9)),1.35f*Ease(t,hit+.02f,hit+.14f)*(1-.9f*Ease(t,feed-.02f,feed+.13f))),0,0);
            var glow=f.Hub("Morsel light",default);HcSpan(glow,hit+.02f,feed+.1f,.02f);glow.Animate=(p,l)=>p.Node.Position=Tines(l+hit+.02f)-up*1.12f;HcSpan(On(f.Light("Morsel glow",default,1.7f,warm,Surface.Corona,.85f),glow),hit+.02f,feed+.1f,.1f);HcLamp(glow,c,warm,5,2.4f,0,.5f);
            for(int j=0;j<10;j++){float at=1.32f+.04f*j;var drip=f.Hub("Drip",default);HcSpan(drip,at,at+.36f,.02f);drip.Animate=(p,l)=>p.Node.Position=(Tines(at)-up*1.2f)-SZ*(3.4f*l*l);HcSpan(On(Lit(f.Ovoid("Warm drip",default,SZ,.08f,.17f,j%2==0?white:warm,Surface.Plain),1f),drip),at,at+.36f,.1f);}
            var belly=f.Hub("Belly",default);HcSpan(belly,feed,2.42f,.02f);belly.Animate=(p,l)=>p.Node.Position=Mouth()-SZ*(.62f*Ease(l,0,.2f))+face*.25f;HcSpan(On(f.Light("Fed belly",default,2.3f,warm,Surface.Corona,.95f),belly),feed,2.42f,.25f);HcSpan(On(Lit(f.Ovoid("Fed heart",default,SZ,.26f,.3f,gold,Surface.Plain),1f),belly),feed,2.3f,.2f);HcLamp(belly,c,warm,4,2,.0f,.6f);
            for(int j=0;j<8;j++){var o=x.Rotated(face,j*.785f);var ray=f.Hub("Fed ray",default);HcSpan(ray,feed+.03f*(j%3),2.2f,.02f);ray.Animate=(p,l)=>p.Node.Position=Mouth()-SZ*.45f+o*(.45f+.9f*l)+SZ*(.4f*l);HcSpan(On(Lit(f.Ovoid("Warm mote",default,o,.09f,.24f,j%2==0?gold:MoonHeal,Surface.Plain),1f),ray),feed,2.2f,.2f);}
            GreenRise(f,c,c.Who.Id,1.86f);
        }else{
            // The ward that took the blow: a pale shell that rings and keeps its shape.
            for(int j=0;j<6;j++){var o=x.Rotated(face,j*1.047f);HcGrow(Lit(f.Limb("Ward side",chest+face*.55f+o*1.05f,chest+face*.55f+x.Rotated(face,(j+1)*1.047f)*1.05f,.11f,AquaEdge,Surface.Plain),.8f),.9f,.12f,2.1f,.2f);}
            Pop(f.Light("Ward rings",chest+face*.7f,3f,AquaEdge,Surface.Corona,.9f),hit,.35f);
        }
        return 0;
    }

    // ── Blight Carrier · spores on the wind ──────────────────────────────────
    static float Toadstool(Vector3 p)
    {
        float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);float cap=Bite(Egg(p,new(.02f,0,.6f),new(.44f+.02f*MathF.Sin(a*5),.44f,.3f)),Egg(p,new(.02f,0,.45f),new(.385f,.385f,.23f)),.03f);cap=MathF.Max(cap,.5f-p.Z-.05f*MathF.Sin(a*5));
        for(int j=0;j<9;j++){float b=j*2.4f,q=.1f+.035f*j;cap=Join(cap,Egg(p,new(.02f+q*MathF.Cos(b),q*MathF.Sin(b),.6f+.3f*MathF.Sqrt(MathF.Max(0,1-q*q/.19f))),new(.045f,.045f,.03f)),.02f);}
        float gills=MathF.Max(MathF.Max(r-.36f,MathF.Abs(MathF.Sin(a*11))*r*.09f-.012f),MathF.Max(.5f-p.Z,p.Z-.72f));float stem=Chain(p,.05f,(new(0,0,-.04f),.1f),(new(.05f,.02f,.18f),.062f),(new(.03f,0,.42f),.055f),(new(.02f,0,.7f),.07f));stem=Join(stem,Hoop(p,new(.04f,0,.36f),SZ,.075f,.028f),.04f);
        return Math.Min(Math.Min(cap,gills),stem);
    }
    static float Bracket(Vector3 p)
    {
        float r=new Vector2(p.X,p.Y).Length(),a=MathF.Atan2(p.Y,p.X);float d=Egg(p,default,new(.5f+.04f*MathF.Sin(a*4),.46f,.14f));d=MathF.Max(d,-p.X-.12f);return d+.012f*MathF.Sin(r*48)*(p.Z>0?1:0);
    }
    static float PuffBall(Vector3 p)
    {
        float d=Join(Egg(p,new(0,0,.0f),new(.4f,.4f,.36f)),Rod(p,new(-.36f,0,-.06f),new(-.1f,0,0),.16f,.2f),.1f);float a=MathF.Atan2(p.Y,p.X);d=Join(d,Hoop(p,new(.38f,0,.03f),SX,.1f,.035f),.05f);d=Bite(d,Egg(p,new(.42f,0,.03f),new(.18f,.085f,.085f)),.02f);
        for(int j=0;j<26;j++){float z=1-2*(j+.5f)/26,q=MathF.Sqrt(1-z*z),b=j*2.4f;var n=new Vector3(q*MathF.Cos(b),q*MathF.Sin(b),z);if(n.X>.8f)continue;d=Join(d,Egg(p,n*new Vector3(.4f,.4f,.36f),new(.04f,.04f,.04f)),.02f);}
        return d;
    }
    float SporeWind(Casting c)
    {
        c.Beats(.74f,1.36f,1.78f,2.68f);
        const float hit=1.6f,burst=.72f;
        var f=WakeRoom(c,2.86f);int m=c.Marks[0];var face=HcCam(c);var foot=HcFoot(c,m);var home=HcFoot(c,c.Who.Id);var d=GunWay(c,HcChest(c,m));var side=SZ.Cross(d);
        Color gill=new("6dffc4"),violet=new("b45cff"),night=new("2a1740");var skin=new RotSkin(new("6b3f96"),night,gill,gill,.55f,4.5f,.4f,0,.2f,.045f);var wound=HcChest(c,c.Who.Id)+d*.3f;
        // The blow that sets it off comes first.
        Brief(f.Streak("Blow taken",HcChest(c,m),wound,.55f,TornSeal,.95f),.03f,.16f);HcBurst(c,HcWorld(c.Who.Id),.16f,2.8f,6);Pop(f.Light("Wound",wound+face*.4f,3f,TornSeal,Surface.Starburst,1),.15f,.26f);Stagger(c,c.Who.Id,.16f,-d,.2f,-.12f,.5f);Slivers(f,wound,-d,1f,7,TornSeal,.16f,.09f);
        // Something grows in the hole and bursts.
        Flesh(f,null,"Wound puffball",()=>Carved.Of("puffball",PuffBall,new(-.55f,-.5f,-.46f),new(.55f,.5f,.46f),.028f,p=>new(.9f*Near(MathF.Max(0,Egg(p,new(.42f,0,.03f),new(.18f,.085f,.085f))),.03f)*(p.X>.2f?1:0),p.X<-.1f?.8f:0,0)),skin,.22f,burst+.3f,t=>{float g=Ease(t,.22f,.62f)*(1+.05f*MathF.Sin(t*44))-.55f*Ease(t,burst-.02f,burst+.12f);return Put(wound+d*(.12f+.25f*g)+SZ*.1f,Stand((d+SZ*.35f+face*.25f).Normalized(),SZ),1.5f*g);},.12f,.16f,(q,t)=>q.SetShaderParameter("ember",.5f+1.8f*Ease(t,.4f,burst)));
        Fume(f,null,"Spore breath",PuffRing,(new("4a2a78"),gill,gill),1f,burst-.02f,burst+.55f,t=>Put(wound+d*(.5f+.9f*Ease(t,burst,burst+.5f))+SZ*.15f,HcTurnTo(SZ,d),.4f+.9f*Ease(t,burst-.02f,burst+.4f)),null,new Vector2(8,1.6f));Pop(f.Light("Puff",wound+d*.5f+face*.3f,2.4f,gill,Surface.Starburst,.95f),burst,.2f);
        // Four hops, each with the wind behind it, and a fairy ring where each one lands.
        const int hops=4;var stop=new Vector3[hops+1];stop[0]=wound+d*.55f;for(int j=1;j<=hops;j++){float u=j/(float)hops;stop[j]=(home+d*.6f).Lerp(foot,u)+side*(.75f*MathF.Sin(u*MathF.PI*1.6f)*(1-u*.9f));stop[j].Z=.1f;}stop[hops]=HcChest(c,m)-d*.2f;
        float[] when=[burst,.98f,1.2f,1.41f,hit];
        for(int g=0;g<9;g++){
            int gg=g;var off=SX.Rotated(SZ,g*2.4f)*(.13f+.05f*(g%3));float late=.012f*(g%4);var spore=f.Hub("Spore",default);HcSpan(spore,burst+late,hit+.03f,.02f);
            spore.Animate=(p,l)=>{float t=l+burst;int j=0;while(j<hops-1&&t>when[j+1])j++;float u=Math.Clamp((t-when[j])/(when[j+1]-when[j]),0,1);p.Node.Position=stop[j].Lerp(stop[j+1],u)+SZ*((j==hops-1?.75f:1.05f)*4*u*(1-u)*(1+.12f*(gg%3)))+off*(1+.8f*Crest(u))+SZ*(off.X*.6f);p.Node.Basis=Turned(p,new Basis(side,t*9+gg));};
            float size=.15f+.05f*(g%3);HcSpan(On(Lit(f.Ovoid("Spore body",default,SZ,size,size,g%3==0?gill:violet,Surface.Plain),.8f),spore),burst+late,hit+.03f,.02f);
            for(int i=0;i<6;i++){var o=i switch{0=>SX,1=>-SX,2=>SY,3=>-SY,4=>SZ,_=>-SZ};HcSpan(On(Lit(f.Limb("Spore spine",o*size*.4f,o*size*1.05f,.045f,gill,Surface.Plain,kind:Shape.Cone),1f),spore),burst+late,hit+.03f,.02f);}
            if(g==0){HcSpan(On(f.Light("Spore light",default,2f,violet,Surface.Corona,.75f),spore),burst,hit+.03f,.02f);HcLamp(spore,c,gill,4.4f,2f,0,.88f);}
        }
        for(int j=0;j<hops;j++){int jj=j;float at=when[j],to=when[j+1];Fume(f,null,"Wind trail",()=>Coil(2.2f,.16f,.3f,1f,.1f),(new("4a2a78"),gill,gill),.85f,at,to+.3f,t=>{var a=stop[jj];var v=stop[jj+1]-a;return new(Stand(v.Cross(SZ).Normalized(),v)*Basis.FromScale(new(1,1,v.Length())),a+SZ*.55f);},(q,t)=>{q.SetShaderParameter("reach",1.3f*Math.Clamp((t-at)/(to-at),.02f,1));q.SetShaderParameter("tail",1.15f*Ease(t,to-.08f,to+.28f));},new Vector2(2,8),.4f);}
        for(int j=1;j<hops;j++){
            float at=when[j];var mid=stop[j];Brief(f.Floor("Landing",mid+SZ*.02f,2.3f,gill,Surface.Wave,.9f),at,.4f,.3f);HcGrow(f.Floor("Spored turf",mid,2.1f,violet,Surface.Corona,.7f),at,.15f,2.2f+.17f*j,.3f);
            for(int i=0;i<7;i++){
                float a=i*.898f+j,r=.5f+.14f*(i%3),size=.44f+.2f*((i*3+j)%4)/3f,grow=at+.02f+.018f*i;var spot=mid with{Z=.0f}+SX.Rotated(SZ,a)*r;
                Flesh(f,null,"Fairy ring",()=>Carved.Of("toadstool",Toadstool,new(-.54f,-.54f,-.16f),new(.58f,.54f,1.0f),.031f,p=>new(p.Z<.6f&&new Vector2(p.X,p.Y).Length()is >.09f and <.38f&&p.Z>.46f?.85f:p.Z>.6f&&Frac(MathF.Atan2(p.Y,p.X)*3.1f+p.Z*7)>.86f?.4f:0,p.Z>.5f?0:.7f,0)),skin,grow,2.2f+.17f*j,t=>{float q=(t-grow)/.16f;float up=q<1?Ease(q,0,1)*1.18f:1+.18f*MathF.Exp(-6*(q-1))*MathF.Cos((q-1)*5);return Put(spot,new Basis(SX.Rotated(SZ,a+1.57f),.16f)*new Basis(SZ,a),size*1.25f*up);},.04f,.3f);
            }
        }
        // It takes root on whoever struck him. Shelves climb round the body.
        HcBurst(c,HcWorld(m),hit,2.8f,6);Pop(f.Light("Rooted",HcChest(c,m)+face*.6f,3.1f,gill,Surface.Starburst,1),hit-.01f,.22f);Pop(f.Light("Rooted glow",HcChest(c,m)+face*.5f,2.6f,violet,Surface.Corona,.9f),hit+.04f,.5f);Stagger(c,m,hit,d,.12f,-.08f,.6f);
        for(int j=0;j<9;j++){
            float a=j*1.15f-1.2f,z=.22f+.19f*j,grow=hit+.03f*j,size=.82f-.04f*j;var o=face.Rotated(SZ,a);
            Flesh(f,null,"Bracket",()=>Carved.Of("bracket",Bracket,new(-.2f,-.58f,-.2f),new(.62f,.58f,.2f),.028f,p=>new(p.Z<-.03f?.5f:.55f*Near(MathF.Abs(new Vector2(p.X,p.Y).Length()-.44f),.04f),p.Z>0?.5f+.5f*MathF.Sin(new Vector2(p.X,p.Y).Length()*24):0,0)),skin with{Base=new("a872d8"),Second=new("4f2c78"),Ember=.8f},grow,2.66f,t=>Put(foot+o*.24f+SZ*z,Stand(o,SZ+o*.25f),size*(Ease(t,grow,grow+.14f)*1.1f-.1f*Ease(t,grow+.14f,grow+.26f))),.03f,.26f);
        }
        return 0;
    }
}
