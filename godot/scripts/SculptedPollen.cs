using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

// Grove Dryad. Everything starts at the amber in the wand she already holds.
public partial class Valley
{
    public sealed record PollenCase(string State,bool Improved,int Patient,int Enemy)
    {
        public bool Resisted=>State=="resist";
        public bool Clean=>State=="off";
    }
    public PollenCase? PollenStudy;
    static readonly Color AmberSap=new("ffad2e"),AmberDeep=new("b85a16"),SpringLeaf=new("6fc23a"),OldLeaf=new("9a5524"),
        PineGreen=new("1f7a45"),RosePetal=new("ff86b4"),RoseHeart=new("ffd9e6"),DewBlue=new("8fe9ff"),ThornRed=new("d3263a"),
        DryStem=new("6b4a2c"),LampBody=new("33220f"),SepalGreen=new("2f6b3a"),PollenGold=new("ffe27a");

    // â”€â”€ Placing and measuring. None of these decide what a cast looks like. â”€â”€
    Func<Vector3> AmberTip(Casting c)
    {
        var amber=weapons[c.Who.Id].FindChild("Amber",true,false) as Node3D
            ??throw new InvalidDataException("The dryad has no amber wand");
        return ()=>W(amber.GlobalPosition-c.Centre);
    }
    // Riding the hand lets the stage pose again once the skeleton has moved, so
    // light and resin stay on the amber through the whole swing.
    Sculpt GroveStage(Casting c,float end)
    {
        var f=DrillFloor(c,end);
        f.Socket=weapons[c.Who.Id].GetParent<Node3D>();
        return f;
    }
    // Open ground between the party and the foe, clear of every friend.
    Vector3 GroveAhead(Casting c)
    {
        var way=HcFoot(c,PollenStudy!.Enemy);way.Z=0;return way.Normalized();
    }
    // Flattens a part across one given direction, however the part was turned.
    static Piece Flat(Piece p,Vector3 normal,float depth)
    {
        var before=p.Animate;
        p.Animate=(q,t)=>{
            before?.Invoke(q,t);var b=q.Node.Basis;
            float x=MathF.Abs(b.X.Normalized().Dot(normal)),y=MathF.Abs(b.Y.Normalized().Dot(normal)),z=MathF.Abs(b.Z.Normalized().Dot(normal));
            q.Node.Basis=b.ScaledLocal(x>y&&x>z?new(depth,1,1):y>z?new(1,depth,1):new(1,1,depth));
        };
        return p;
    }
    // The amber answers first and settles last.
    static void AmberGlow(Sculpt f,Func<Vector3> tip,float from,float until,float size=1.7f)
    {
        var glow=Brief(f.Light("Amber glow",default,size,AmberSap,Surface.Spark,.95f),from,until-from,.25f);
        glow.Animate=(p,_)=>p.Node.Position=tip();
    }
    // Flattens a rounded part across its own thickness.
    static Piece Thin(Piece p,float depth)
    {
        var before=p.Animate;
        p.Animate=(q,t)=>{before?.Invoke(q,t);q.Node.Basis=q.Node.Basis.ScaledLocal(new(1,depth,1));};
        return p;
    }
    // A blade that hinges at its foot.
    static Piece Blade(Sculpt f,Piece hub,string name,Vector3 foot,Vector3 along,float width,float length,Color tint,float depth=.24f)
    {
        var p=On(f.Ovoid(name,foot,along,width,length,tint,Surface.Mint),hub);
        p.Offset=new(0,0,length*.5f);
        return Thin(p,depth);
    }
    // Motes that leave the living tip one after another and keep to one road.
    static void AmberRoad(Sculpt f,Func<Vector3> tip,Vector3 to,Vector3 arch,Color hue,float at,float span,int n=6)
    {
        for(int j=0;j<n;j++){
            float when=at+j*.028f,size=.27f-.024f*j;
            Vector3? from=null;
            var mote=Brief(f.Ovoid("Road mote",default,SZ,size,size*1.5f,j%2==0?hue:PollenGold,Surface.Mint),when,span+.01f);
            mote.FadeOut=.02f;
            mote.Animate=(p,t)=>{from??=tip();float u=Ease(t,0,span);p.Node.Position=from.Value.Lerp(to,u)+arch*Crest(u);};
            var halo=Brief(f.Light("Road light",default,size*3.6f,hue,Surface.Spark,.7f),when,span+.05f);
            halo.Animate=(p,t)=>{from??=tip();float u=Ease(t,0,span);p.Node.Position=from.Value.Lerp(to,u)+arch*Crest(u);};
        }
    }
    // Damp soil that opens before a stem comes up and closes after it has gone.
    static void Seedbed(Sculpt f,Vector3 p,float width,float from,float until,Color hue)
    {
        var soil=Brief(f.Floor("Soil",p+SZ*.075f,width,Loam,Surface.Veil,.94f),from,until-from,.2f);
        soil.Blend=Blend.Alpha;soil.FadeOut=.27f;
        var crack=Brief(f.Floor("Broken soil",p+SZ*.09f,width*.92f,hue,Surface.Fracture,.62f),from+.02f,until-from-.05f,.3f);
        crack.FadeOut=.34f;
        for(int j=0;j<7;j++){
            var side=SX.Rotated(SZ,j*2.4f+.4f)*width*.33f;
            var clod=f.Add("Clod",Shape.BevelBlock,p+side+SZ*.03f,.15f+.05f*(j%3),.13f+.04f*(j%2),j%2==0?Loam:Silt,Surface.Masonry,new(17*j,31*j,0));
            HcGrow(clod,from+.04f+.012f*j,.09f,until-.12f,.09f);
            clod.Path.AddRange([p+side-SZ*.2f,p+side+SZ*.05f,p+side+SZ*.05f,p+side-SZ*.3f]);
            clod.PathAt.AddRange([0,.1f,until-from-.3f-.012f*j,until-from-.1f-.012f*j]);
        }
    }
    // A burden is a red thorn in the body. A cleansed one is pushed out of the chest and drops into the ground.
    void Thorns(Sculpt f,Casting c,int m,int removed,float at)
    {
        var face=HcCam(c);var x=HcAcross(face);var row=HcChest(c,m)+face*.45f;
        for(int j=0;j<removed;j++){
            float when=at+.055f*j;int way=j%2==0?1:-1;var p=row+x*(way*.17f)+SZ*(.16f*j);var o=x*way;
            var thorn=f.Hub("Burden",p);thorn.StartAt=when-.16f;SpUntil(thorn,when+.46f,.08f);
            On(f.Limb("Thorn",p-SZ*.3f,p+SZ*.34f,.3f,ThornRed,Surface.Mint,kind:Shape.Cone),thorn);
            On(f.Limb("Barb",p-SZ*.1f,p+x*.27f+SZ*.05f,.15f,ThornRed,Surface.Mint,kind:Shape.Cone),thorn);
            On(f.Ovoid("Root",p-SZ*.3f,SZ,.31f,.19f,FlagInk,Surface.Bark),thorn);
            thorn.Sizes.AddRange([(0,.05f),(.15f,1)]);thorn.Path.AddRange([p,p+face*.2f,p+o*.55f+SZ*.36f,p+o*.98f-SZ*(row.Z*.5f),p+o*1.16f-SZ*(row.Z+.55f)]);
            thorn.PathAt.AddRange([0,.16f,.27f,.45f,.61f]);thorn.Hinge=face;thorn.Turn.AddRange([(0,0),(.16f,0),(.61f,-205*way)]);
            Brief(f.Light("Snap",p,1.25f,WhiteEdge,Surface.Starburst,.9f),when-.015f,.15f,.3f);
        }
    }

    // â”€â”€ Spark Â· lamp moth â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
    // The amber lends its light to a moth folded against the wand. It flies one
    // loop to the foe. The hit spills its lamp and the four wings drift down.
    float LampWing(Casting c)
    {
        c.Beats(.32f,.42f,.82f,1.62f);
        var f=GroveStage(c,1.72f);int m=c.Marks[0];
        var tip=AmberTip(c);var hit=HcChest(c,m)+HcCam(c)*.34f;var foot=HcFoot(c,m);
        var ahead=(hit-HcFoot(c,c.Who.Id)) with{Z=0};ahead=ahead.Normalized();
        var side=SZ.Cross(ahead);
        AmberGlow(f,tip,.01f,.5f,2.1f);AmberGlow(f,tip,1.12f,1.5f,1.1f);
        // The moth is the light here. The shared white weapon trail would bury it.
        var pose=f.Rig!;bool quiet=false;
        f.Rig=(owner,t)=>{if(!quiet){quiet=true;Discharge();}pose(owner,t);};
        Vector3? left=null;
        // A slow frame can jump straight past the perch, so the road finds its own start.
        Vector3 Road(float u)=>(left??=tip()+SZ*.12f).Lerp(hit,u)+side*(1.02f*MathF.Sin(u*MathF.Tau)*(1-u*.35f))+SZ*(.86f*Crest(u)+.38f*MathF.Sin(u*MathF.Tau*2)*(1-u));
        var moth=f.Hub("Lamp moth",default);
        moth.StartAt=.06f;
        moth.Sizes.AddRange([(0,.05f),(.2f,1.1f),(.36f,1.34f)]);
        moth.Animate=(p,t)=>{
            float now=t+.06f,size=p.Node.Scale.X;
            if(now<.42f){left=tip()+SZ*.12f;p.Node.Position=left.Value;p.Node.Basis=HcTurnTo(SX,ahead).Scaled(Vector3.One*size);return;}
            float u=Math.Clamp((now-.42f)/.3f,0,1);
            p.Node.Position=Road(u);
            p.Node.Basis=HcTurnTo(SX,Road(Math.Min(1,u+.03f))-Road(Math.Max(0,u-.03f))).Scaled(Vector3.One*size);
        };
        Piece Body(Piece p)=>HcSpan(On(p,moth),.06f,.735f,.02f);
        Body(f.Ovoid("Thorax",SX*.1f,SX,.27f,.4f,LampBody,Surface.Bark));
        Body(f.Ovoid("Head",SX*.36f,SX,.2f,.22f,OldLeaf,Surface.Bark));
        for(int j=0;j<3;j++)Body(f.Ovoid("Lamp",-SX*(.17f+.17f*j),SX,.36f-.06f*j,.25f,j==1?PollenGold:AmberSap,Surface.Mint));
        Body(f.Light("Lamp light",-SX*.4f-SZ*.12f,1.9f,AmberSap,Surface.Spark,.85f));
        foreach(int k in new[]{-1,1}){
            Body(f.Limb("Feeler",SX*.42f,SX*.72f+SY*k*.27f+SZ*.17f,.04f,OldLeaf,Surface.Bark));
            for(int e=0;e<2;e++){
                var joint=On(f.Hub("Shoulder",SX*(.17f-.25f*e)+SZ*.08f),moth);joint.Hinge=SX;
                // Folded on the wand, then four full beats on the road.
                joint.Turn.AddRange([(0,k*78),(.15f,k*78),(.26f,k*8)]);
                for(int b=0;b<9;b++)joint.Turn.Add((.36f+b*.041f,k*(b%2==0?34:-13)));
                var out1=(SY*k-SX*(.2f+.55f*e)).Normalized();
                var pane=On(f.Ovoid("Wing",joint.Origin,out1,.86f-.2f*e,1.2f-.32f*e,e==0?PollenGold:AmberSap,Surface.Mint),joint);
                pane.Offset=new(0,0,(1.2f-.32f*e)*.5f);Flat(pane,SZ,.09f);
                var hem=On(f.Ovoid("Wing hem",joint.Origin+out1*(.92f-.26f*e)-SZ*.012f,out1,.76f-.18f*e,.62f-.16f*e,SpringLeaf,Surface.Mint),joint);
                HcSpan(Flat(hem,SZ,.1f),.06f,.735f,.02f);
                HcSpan(pane,.06f,.735f,.02f);
                var eye=On(f.Ovoid("Wing eye",joint.Origin+out1*(.68f-.2f*e)+SZ*.045f,SZ,.21f,.06f,AmberDeep,Surface.Mint),joint);
                HcSpan(eye,.06f,.735f,.02f);
                // The same wings, let go by the hit, rock down and pass under the grass.
                var fall=f.Hub("Loose wing",hit);fall.StartAt=.725f;
                var land=foot+side*(k*(.95f+.42f*e))-ahead*(.34f-.6f*e);
                for(int j=0;j<=8;j++){float u=j/8f;fall.Path.Add((hit+side*k*.3f).Lerp(land,u) with{Z=Mathf.Lerp(hit.Z+.2f,-.42f,u*u)+.3f*Crest(u*1.4f)});fall.PathAt.Add(u*.72f);}
                fall.Hinge=ahead;fall.Turn.AddRange([(0,k*30),(.17f,-k*38),(.36f,k*29),(.55f,-k*16),(.72f,0)]);
                var loose=On(f.Ovoid("Fallen wing",hit,out1,.98f-.2f*e,1.38f-.32f*e,e==0?PollenGold:AmberSap,Surface.Mint),fall);
                HcSpan(Flat(loose,SZ,.09f),.725f,1.5f,.05f);
                HcSpan(Flat(On(f.Ovoid("Fallen hem",hit+out1*.4f,out1,.8f-.18f*e,.7f-.16f*e,SpringLeaf,Surface.Mint),fall),SZ,.1f),.725f,1.5f,.05f);
            }
        }
        for(int j=0;j<9;j++){
            float u0=.42f+.3f*(j+.5f)/9;Vector3? at=null;float u=(u0-.42f)/.3f;
            var dust=Brief(f.Light("Wing dust",default,.46f,PollenGold,Surface.Spark,.92f),u0,.42f);
            dust.Animate=(p,t)=>{at??=Road(u);p.Node.Position=at.Value-SZ*(.62f*t);};
        }
        HcBurst(c,HcWorld(m),.72f,3.2f,9);
        Brief(f.Light("Spilled lamp",hit,3.1f,AmberSap,Surface.Starburst,.95f),.7f,.27f,.3f);
        for(int j=0;j<10;j++){
            var way=ahead.Rotated(SZ,j*.63f);
            var bit=f.Ovoid("Lamp bead",hit,SZ,.13f+.03f*(j%3),.17f,j%2==0?AmberSap:PollenGold,Surface.Mint);
            Arc(bit,hit,(foot+way*(1.05f+.24f*(j%4))) with{Z=-.2f},.42f+.13f*(j%3),8);
            Brief(bit,.72f,.46f+.03f*(j%4));bit.FadeOut=.03f;
        }
        var pool=Brief(f.Floor("Lamp light on grass",foot+SZ*.09f,2.7f,AmberSap,Surface.Corona,.66f),.74f,.74f,.4f);pool.FadeOut=.4f;
        return .1f;
    }

    // â”€â”€ Mend Â· pond rose â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
    float PondRose(Casting c)
    {
        c.Beats(.7f,.85f,1.15f,2.19f);
        var f=GroveStage(c,2.3f);var s=PollenStudy!;var tip=AmberTip(c);var face=HcCam(c);
        AmberGlow(f,tip,.01f,.62f,2.2f);AmberGlow(f,tip,1.7f,2.1f,1.1f);
        int n=0;
        foreach(int m in c.Marks){
            var root=HcFoot(c,m)+face*.98f;float late=.035f*n;
            AmberRoad(f,tip,root+SZ*.12f,SZ*(.9f+.2f*n),AmberSap,.05f+late,.27f);
            MarshWater(f,root,2.35f,.24f+late,2.24f,n%2==0?.4f:-.4f);
            var rose=f.Hub("Pond rose",root);
            rose.Path.AddRange([root-SZ*1.5f,root,root,root-SZ*1.75f]);
            rose.StartAt=.3f+late;rose.PathAt.AddRange([0,.27f,1.33f-late,1.72f-late]);
            On(f.Limb("Stem",root-SZ*.35f,root+SZ*.2f,.17f,PineGreen,Surface.Bark),rose);
            for(int j=0;j<3;j++){
                var out0=SX.Rotated(SZ,j*Mathf.Tau/3+.5f);
                Blade(f,rose,"Pad",root+out0*.2f+SZ*.06f,out0,.72f,.92f,PineGreen,.1f);
            }
            for(int ring=0;ring<3;ring++){
                int count=7-ring;float len=.94f-.17f*ring,open=74-24*ring;
                for(int j=0;j<count;j++){
                    var radial=SX.Rotated(SZ,j*Mathf.Tau/count+ring*.41f);
                    var petal=Blade(f,rose,"Petal",root+radial*(.2f-.05f*ring)+SZ*(.2f+.05f*ring),(SZ+radial*.12f).Normalized(),
                        .46f-.05f*ring,len,ring==2?RoseHeart:ring==1?RosePetal.Lerp(RoseHeart,.4f):RosePetal,.26f);
                    petal.Hinge=SZ.Cross(radial);
                    // Outer petals let go first and are the first to close again.
                    float w=.26f+.07f*ring+.008f*j;
                    petal.Turn.AddRange([(0,-6),(w,-6),(w+.23f,open),(1.12f-late+.05f*ring,open),(1.38f-late+.05f*ring,-6)]);
                }
            }
            for(int j=0;j<6;j++){
                var a=root+SX.Rotated(SZ,j*Mathf.Tau/6)*.12f+SZ*.3f;
                On(f.Limb("Stamen",a,a+SX.Rotated(SZ,j*Mathf.Tau/6)*.1f+SZ*.35f,.055f,AmberSap,Surface.Mint),rose);
            }
            var seed=f.Ovoid("Rose light",root+SZ*.55f,SZ,.4f,.5f,PollenGold,Surface.Mint);
            HcGrow(seed,.76f,.15f,1.07f,.02f);
            seed.Path.AddRange([root+SZ*.5f,root+SZ*.66f,HcChest(c,m)+face*.3f]);seed.PathAt.AddRange([0,.12f,.29f]);
            Brief(f.Light("Rose glow",root+SZ*.6f,2.4f,PollenGold,Surface.Corona,.7f),.72f,.5f,.3f);
            HcBurst(c,HcWorld(m),1.05f,2.1f,0);
            Thorns(f,c,m,s.Improved&&n>0?1:0,.88f);
            GreenRise(f,c,m,1.05f);
            // Restoration in green, immunity in gold. Two turns of each.
            n++;
        }
        return .08f;
    }

    // â”€â”€ Evergreen Â· the pine that keeps its needles â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
    float PineBud(Casting c)
    {
        c.Beats(.37f,.93f,1.17f,2.05f);
        var f=GroveStage(c,2.18f);var tip=AmberTip(c);var face=HcCam(c);
        var root=GroveAhead(c)*3.15f;
        AmberGlow(f,tip,.01f,.46f,2.1f);AmberGlow(f,tip,1.6f,1.98f,1.1f);
        AmberRoad(f,tip,root+SZ*.1f,SZ*1.1f,AmberSap,.03f,.2f,5);
        Seedbed(f,root,2.9f,.13f,2.16f,PineGreen);
        var pine=f.Hub("Pine",root);
        pine.Path.AddRange([root-SZ*.2f,root,root,root-SZ*3.3f]);pine.StartAt=.18f;pine.PathAt.AddRange([0,.15f,1.36f,1.83f]);
        var trunk=On(f.Limb("Trunk",root-SZ*.3f,root+SZ*2.42f,.23f,DryStem,Surface.Bark),pine);
        trunk.Sizes.AddRange([(0,.1f),(.5f,1)]);
        // Whorls open upward. The last one is the new green tip.
        for(int tier=0;tier<6;tier++){
            float z=.42f+.36f*tier,reach=1.12f-.155f*tier,when=.13f+.092f*tier;
            for(int j=0;j<6;j++){
                var o=SX.Rotated(SZ,j*Mathf.Tau/6+tier*.52f);
                var a=root+SZ*z;
                var bough=On(f.Limb("Bough",a,a+o*reach+SZ*(.05f+.05f*tier),.36f-.03f*tier,(j+tier)%2==0?PineGreen:PineGreen.Lerp(SpringLeaf,.32f),Surface.Carving,kind:Shape.Cone),pine);
                bough.Sizes.AddRange([(0,.001f),(when,.001f),(when+.2f,1),(.84f,1),(.89f,1.17f),(1.12f,1)]);
            }
        }
        var bud=On(f.Limb("New tip",root+SZ*2.34f,root+SZ*3.06f,.3f,SpringLeaf,Surface.Mint,kind:Shape.Cone),pine);
        bud.Sizes.AddRange([(0,.001f),(.62f,.001f),(.84f,1),(.9f,1.4f),(1.14f,1.1f)]);
        On(Brief(f.Light("Tip light",root+SZ*2.8f,2.7f,SpringLeaf,Surface.Corona,.85f),.94f,.42f,.3f),pine);
        // Everything else has turned. The leaves wind down and go into the soil.
        for(int j=0;j<14;j++){
            float a=j*Mathf.Tau/14,when=.16f+.043f*j,run=.78f+.03f*(j%4);
            var fall=HcTour(f,"Turning leaf",t=>{
                float u=t/run,r=1.75f-.5f*u;
                return root+new Vector3(r*MathF.Cos(a+u*4.3f),r*MathF.Sin(a+u*4.3f),3-3.35f*u*u+.13f*MathF.Sin(u*17+j));
            },when,when+run);
            fall.Hinge=new Vector3(1,.6f,.2f);fall.Turn.AddRange([(0,j*40),(run,j*40+(j%2==0?430:-390))]);
            var o=fall.Origin;var tint=j%3==0?AmberSap:j%3==1?OldLeaf:AmberDeep;
            HcSpan(Thin(On(f.Ovoid("Leaf",o,SX,.29f,.5f,tint,Surface.Mint),fall),.13f),when,when+run,.02f);
            HcSpan(On(f.Limb("Stalk",o-SX*.2f,o-SX*.43f,.04f,DryStem,Surface.Bark),fall),when,when+run,.02f);
        }
        int n=0;
        foreach(int m in c.Marks){
            var foot=HcFoot(c,m);
            // Roots surface toward each friend, one knuckle at a time.
            for(int j=1;j<=6;j++){
                var at=root.Lerp(foot,j/6.6f)+face*(.21f*MathF.Sin(j*1.9f+n));
                var knee=f.Ovoid("Root",at,(foot-root).Normalized(),.23f-.014f*j,.62f,DryStem,Surface.Bark);
                float when=.56f+.05f*j;
                knee.StartAt=when;SpUntil(knee,2.02f,.05f);
                knee.Path.AddRange([at-SZ*.35f,at+SZ*.05f,at+SZ*.05f,at-SZ*.42f]);
                knee.PathAt.AddRange([0,.08f,1.42f+.03f*j-when,1.68f+.03f*j-when]);
            }
            Brief(f.Floor("Root light",foot+SZ*.09f,2.2f,SpringLeaf,Surface.Wave,.8f),1.02f,.6f,.3f);
            HcBurst(c,HcWorld(m),1.05f,1.9f,0);
            GreenRise(f,c,m,1.05f);
            // Two friends arrive with a boon. The last has none to lengthen.
            n++;
        }
        return .06f;
    }

    // â”€â”€ Dew Drop Â· one leaf that fills and bows â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
    float LeafCup(Casting c)
    {
        c.Beats(.55f,.6f,1.15f,2.05f);
        var f=GroveStage(c,2.17f);var s=PollenStudy!;var tip=AmberTip(c);var face=HcCam(c);
        var root=GroveAhead(c)*3.15f;var inward=-GroveAhead(c);var across=HcAcross(inward);
        AmberGlow(f,tip,.01f,.44f,2.1f);AmberGlow(f,tip,1.55f,1.95f,1.1f);
        AmberRoad(f,tip,root+SZ*.1f,SZ*.8f,DewBlue,.02f,.19f,5);
        MarshWater(f,root,2.5f,.11f,2.12f,.3f);
        const int count=15;
        // One curve sets the whole leaf: up from wet ground, over, and lower as the drop gains weight.
        Vector3 Curve(float u,float t){
            float up=Ease(t,.17f,.5f)*(1-Ease(t,1.5f,1.95f));
            float bow=.32f*Ease(t,.36f,.62f)+.42f*Ease(t,.6f,.71f)-.5f*Ease(t,.72f,.93f)+.5f*Ease(t,1.35f,1.7f);
            float a=u*(1.62f+bow);
            return root+inward*(2.35f*(1-MathF.Cos(a))*.72f)+SZ*(3.65f*MathF.Sin(a)*.93f-4.1f*(1-up));
        }
        for(int j=0;j<count;j++){
            int k=j;float u=(j+.5f)/count;
            var joint=f.Hub("Leaf joint",default);
            joint.Animate=(p,t)=>{
                var a=Curve(k/(float)count,t);var b=Curve((k+1)/(float)count,t);var d=b-a;
                p.Node.Position=(a+b)*.5f;
                // Local X follows the rib, local Y spreads across it.
                var fwd=d.Normalized();
                p.Node.Basis=new Basis(fwd,across,fwd.Cross(across).Normalized());
            };
            float wide=1.42f*MathF.Pow(MathF.Sin(MathF.PI*(.07f+.88f*u)),.72f);
            foreach(int side in new[]{-1,1}){
                // The two halves tilt up from the rib and make a gutter for the water.
                var half=On(f.Ovoid("Leaf half",SY*side*wide*.27f+SZ*.1f,(SY*side+SZ*.42f).Normalized(),.74f,wide*.64f,
                    k%2==0?SpringLeaf:SpringLeaf.Lerp(PineGreen,.28f),Surface.Mint),joint);
                Flat(half,(SZ-SY*side*.42f).Normalized(),.17f);
            }
            On(f.Limb("Rib",-SX*.19f,SX*.19f,.15f-.006f*j,PollenGold,Surface.Bark),joint);
        }
        Vector3 Lip(float t)=>Curve(1,t)-SZ*.34f;
        var drop=f.Ovoid("Gathered dew",default,SZ,.72f,.9f,DewBlue,Surface.Mint);
        drop.StartAt=.3f;drop.EndAtDuration=true;drop.Duration=.415f;drop.FadeOut=0;
        drop.Sizes.AddRange([(0,.1f),(.3f,1),(.41f,1.16f)]);
        drop.Animate=(p,t)=>p.Node.Position=Lip(t+.3f);
        var shine=Brief(f.Light("Dew shine",default,2,DewBlue,Surface.Corona,.68f),.34f,.43f,.3f);
        shine.Animate=(p,t)=>p.Node.Position=Lip(t+.34f);
        for(int j=0;j<5;j++){
            float when=.31f+.045f*j;
            var bead=Brief(f.Ovoid("Rib bead",default,SZ,.19f,.23f,DewBlue,Surface.Mint),when,.24f);bead.FadeOut=.01f;
            bead.Animate=(p,t)=>p.Node.Position=Curve(.25f+.75f*Math.Clamp(t/.24f,0,1),t+when)+SZ*.2f;
        }
        int n=0;
        foreach(int m in c.Marks){
            Vector3? from=null;var end=HcCrown(c,m)+SZ*.1f;float land=.93f+.02f*n;
            var bead=Brief(f.Ovoid("Third of the dew",default,SZ,.46f,.58f,DewBlue,Surface.Mint),.712f,land-.712f+.01f);bead.FadeOut=.01f;
            bead.Animate=(p,t)=>{from??=Lip(.712f);float u=Math.Clamp(t/(land-.712f),0,1);p.Node.Position=from.Value.Lerp(end,u)+SZ*.62f*Crest(u);};
            // It breaks on the head and runs to the ground.
            FenSprayDew(f,end,land,face);
            for(int j=0;j<7;j++){
                var o=SX.Rotated(SZ,j*Mathf.Tau/7)*.46f;
                var run=f.Ovoid("Runnel",end+o,SZ,.12f+.03f*(j%3),.34f+.07f*(j%2),DewBlue,Surface.Mint);
                Brief(run,land+.012f*j,.36f);run.FadeOut=.04f;
                run.Path.AddRange([end+o*.4f,end+o,(HcFoot(c,m)+o*1.3f) with{Z=-.4f}]);run.PathAt.AddRange([0,.07f,.35f]);
            }
            Brief(f.Floor("Rinsed ground",HcFoot(c,m)+SZ*.09f,2.2f,DewBlue,Surface.Wave,.8f),land+.16f,.74f,.25f);
            HcBurst(c,HcWorld(m),1.05f,1.9f,0);
            int burdens=s.Clean?0:n==1?2:1;
            Thorns(f,c,m,burdens,land+.01f);
            GreenRise(f,c,m,1.05f);
            n++;
        }
        return .06f;
    }
    static void FenSprayDew(Sculpt f,Vector3 p,float at,Vector3 face)
    {
        for(int j=0;j<9;j++){
            var o=face.Rotated(SZ,j*.7f);
            var bit=f.Ovoid("Dew spray",p,SZ,.11f+.03f*(j%3),.2f,DewBlue,Surface.Mint);
            Arc(bit,p,(p+o*(.8f+.17f*(j%4))) with{Z=-.2f},.5f+.12f*(j%3),8);
            Brief(bit,at,.42f+.02f*(j%4));bit.FadeOut=.02f;
        }
    }

    // â”€â”€ Clear Sap Â· a drawn thread of resin â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
    float ResinWick(Casting c)
    {
        c.Beats(.507f,1.046f,1.765f,2.727f);
        var f=GroveStage(c,2.84f);var s=PollenStudy!;int m=c.Marks[0];var tip=AmberTip(c);
        var face=HcCam(c);var across=HcAcross(face);var heart=HcChest(c,m)+face*.62f;
        AmberGlow(f,tip,.01f,.7f,2.4f);AmberGlow(f,tip,1.1f,2.6f,1.6f);
        // The bead at the wand feeds the thread and takes it back.
        var bead=f.Hub("Resin bead",default);
        bead.Animate=(p,t)=>p.Node.Position=tip();
        bead.Sizes.AddRange([(0,.02f),(.47f,1),(.86f,.62f),(1.42f,s.Clean?.62f:1.04f),(2.05f,1.12f),(2.52f,.85f),(2.7f,.03f)]);
        On(f.Ovoid("Resin",default,SZ,.92f,1.04f,AmberSap,Surface.Mint),bead);
        On(f.Ovoid("Resin heart",face*.2f+SZ*.1f,SZ,.5f,.57f,PollenGold,Surface.Mint),bead);
        foreach(int k in new[]{-1,1})On(f.Ovoid("Slow run",across*k*.33f-SZ*.41f,SZ,.29f,.57f,AmberDeep,Surface.Mint),bead);
        const int links=34;
        float Reach(float t)=>Ease(t,.5f,.98f)*(1-Ease(t,1.72f,2.34f));
        Vector3 Thread(float u,float t){
            var a=tip();var b=a.Lerp(heart,Reach(t));
            float tight=Ease(t,.98f,1.14f);
            float turn=u*MathF.Tau*2.6f-t*2.3f,wide=(.34f*(1-tight)+.13f)*Crest(u)*Reach(t);
            var p=a.Lerp(b,u);
            return p+across*(wide*MathF.Sin(turn))+SZ*(wide*MathF.Cos(turn)-.52f*(1-tight)*Crest(u)*Reach(t));
        }
        for(int j=0;j<links;j++){
            int k=j;
            var link=f.Hub("Thread",default);
            link.Animate=(p,t)=>{
                var a=Thread(k/(float)links,t);var d=Thread((k+1)/(float)links,t)-a;
                p.Node.Position=a;
                p.Node.Basis=d.LengthSquared()<.0002f?Basis.FromScale(Vector3.One*.001f):HcTurnTo(SX,d)*Basis.FromScale(new(d.Length()*1.12f,1,1));
            };
            HcSpan(On(f.Limb("Resin thread",default,SX,.19f+.04f*(k%3==0?1:0),AmberSap,Surface.Mint),link),.5f,2.36f,.03f);
        }
        var grip=f.Hub("Resin seal",default);
        grip.Animate=(p,t)=>p.Node.Position=Thread(1,t);
        grip.Sizes.AddRange([(0,.001f),(.52f,.001f),(.7f,.55f),(1,1),(1.6f,1.17f),(1.74f,1),(2.3f,.4f),(2.36f,.001f)]);
        On(f.Ovoid("Seal",default,face,.5f,.3f,AmberSap,Surface.Mint),grip);
        for(int j=0;j<5;j++){
            var o=across.Rotated(face,j*Mathf.Tau/5);
            On(f.Ovoid("Seal foot",o*.31f,o,.13f,.44f,AmberDeep,Surface.Mint),grip);
        }
        if(!s.Clean)for(int j=0;j<2;j++){
            int k=j;float pull=1.02f+.2f*j;var set=heart+across*(j==0?-.36f:.38f)+SZ*(j==0?.3f:-.2f);
            // Two dark pins stand in the body. Each is drawn out and sinks into the bead.
            var pin=f.Hub("Impurity",set);pin.StartAt=.012f;
            pin.Animate=(p,t)=>{
                float now=t+.012f,u=Ease(now,pull,pull+.36f);
                float size=1-.94f*Ease(now,pull+.31f,pull+.4f);
                p.Node.Position=u<=0?set:u<.2f?set.Lerp(Thread(1,now),u*5):Thread(1-(u-.2f)/.8f,now);
                p.Node.Basis=new Basis(face,u*7+k).Scaled(Vector3.One*size);
            };
            HcSpan(On(f.Limb("Pin",set-face*.12f,set+face*.76f,.23f,FlagInk,Surface.Runestone,kind:Shape.Cone),pin),.012f,pull+.4f,.02f);
            HcSpan(On(f.Ovoid("Pin head",set,face,.42f,.23f,ThornRed,Surface.Mint),pin),.012f,pull+.4f,.02f);
            Brief(f.Light("Pulled free",set,1.5f,WhiteEdge,Surface.Starburst,.9f),pull-.01f,.2f,.3f);
        }
        HcBurst(c,HcWorld(m),1.6f,3.1f,0);
        Brief(f.Light("Clear light",heart,3.6f,Vow,Surface.Starburst,.93f),1.57f,.36f,.3f);
        HcGrow(HaloLoop(f,HcFoot(c,m)+SZ*.12f,SZ,2.1f,.07f,AmberSap,1.6f,2.3f),1.6f,.22f,2.3f);
        GreenRise(f,c,m,1.6f);
        return .12f;
    }

    // â”€â”€ Morning Dew Â· three tilted leaves â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
    float TipRain(Casting c)
    {
        c.Beats(.836f,1.103f,1.781f,2.686f);
        var f=GroveStage(c,2.8f);var tip=AmberTip(c);var face=HcCam(c);var across=HcAcross(face);
        AmberGlow(f,tip,.01f,.72f,2.3f);AmberGlow(f,tip,2,2.5f,1.2f);
        int n=0;
        foreach(int m in c.Marks){
            float late=.05f*n;var foot=HcFoot(c,m);var root=foot+across*1.02f+face*.5f;
            float high=HcCrown(c,m).Z+1.02f;
            AmberRoad(f,tip,root+SZ*.1f,SZ*(.8f+.25f*n),DewBlue,.06f+late,.29f);
            Seedbed(f,root,1.5f,.25f+late,2.74f,SpringLeaf);
            var stand=f.Hub("Leaf stand",root);stand.StartAt=.34f+late;
            stand.Path.AddRange([root-SZ*(high+.6f),root,root,root-SZ*(high+.8f)]);stand.PathAt.AddRange([0,.4f,1.68f-late,2.27f-late]);
            for(int j=0;j<5;j++){
                Vector3 S(float u)=>root+SZ*(high*u)+across*(.3f*MathF.Sin(u*2.6f));
                On(f.Limb("Stalk",S(j/5f),S((j+1)/5f),.17f-.015f*j,PineGreen,Surface.Bark),stand);
            }
            var neck=root+SZ*high+across*.155f;
            var leaf=On(f.Hub("Tilted leaf",neck),stand);
            leaf.Hinge=face;
            // Level while it fills, then over it goes, then it springs back light.
            int dir=across.Cross(-SZ).Dot(face)>0?1:-1;
            leaf.Turn.AddRange([(0,-dir*8),(.74f,-dir*8),(1.02f-late,dir*21),(1.24f-late,dir*33),(1.34f-late,dir*4),(1.5f-late,dir*11)]);
            for(int j=0;j<8;j++){
                float u=(j+.5f)/8,wide=.98f*MathF.Pow(MathF.Sin(MathF.PI*(.06f+.89f*u)),.7f);
                var at=neck-across*(1.78f*u)+SZ*(.13f*Crest(u));
                foreach(int side in new[]{-1,1}){
                    var pane=On(f.Ovoid("Cupped half",at+face*side*wide*.25f+SZ*.08f,(face*side+SZ*.5f).Normalized(),.38f,wide*.58f,j%2==0?SpringLeaf:SpringLeaf.Lerp(DewBlue,.24f),Surface.Mint),leaf);
                    pane.Animate=(p,_)=>p.Node.Basis=p.Node.Basis.ScaledLocal(new(1,.3f,1));
                }
                On(f.Limb("Midrib",at+across*.12f,at-across*.12f,.1f,PollenGold,Surface.Bark),leaf);
            }
            // Dew gathers from the air along the leaf, then rolls as one bead.
            for(int j=0;j<6;j++){
                var end=neck-across*(.32f+.15f*j)+SZ*.27f;var o=end+SZ*(.95f+.1f*j)+face*(.5f*MathF.Sin(j*2.3f));
                var mist=Brief(f.Ovoid("Condensing dew",o,SZ,.15f,.2f,DewBlue,Surface.Mint),.62f+late+.052f*j,.23f);mist.FadeOut=.01f;
                mist.Path.AddRange([o,end]);
            }
            var brim=neck-across*1.8f-SZ*.42f;var head=HcCrown(c,m)+SZ*.03f;
            var bead=f.Ovoid("Rolling dew",neck,SZ,.5f,.56f,DewBlue,Surface.Mint);
            bead.StartAt=.72f+late;bead.EndAtDuration=true;bead.Duration=1.6f-bead.StartAt;bead.FadeOut=0;
            bead.Sizes.AddRange([(0,.12f),(.34f,1)]);
            bead.Path.AddRange([neck-across*.45f+SZ*.27f,neck-across*.45f+SZ*.27f,neck-across*1.1f+SZ*.12f,brim,head]);
            bead.PathAt.AddRange([0,1.08f-bead.StartAt,1.28f-bead.StartAt,1.44f-bead.StartAt,1.6f-bead.StartAt]);
            FenSprayDew(f,head,1.6f,face);
            HcBurst(c,HcWorld(m),1.6f,2.2f,0);
            Brief(f.Light("Dew breaks",head,2.6f,DewBlue,Surface.Starburst,.9f),1.58f,.3f,.3f);
            Brief(f.Floor("Dew ring",foot+SZ*.09f,2.5f,DewBlue,Surface.Wave,.82f),1.68f,.86f,.25f);
            GreenRise(f,c,m,1.6f);
            n++;
        }
        return .1f;
    }

    // â”€â”€ Spring Step Â· something small skips past â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
    float BudStep(Casting c)
    {
        c.Beats(.572f,1.114f,1.791f,2.796f);
        var f=GroveStage(c,2.9f);var s=PollenStudy!;var tip=AmberTip(c);var face=HcCam(c);
        AmberGlow(f,tip,.01f,.42f,2.3f);AmberGlow(f,tip,2,2.5f,1.2f);
        // The lowest carries two burdens, another carries one, and the caster is clean.
        var order=c.Marks.OrderBy(m=>m==c.Who.Id?1:0).ThenBy(m=>HcFoot(c,m).Dot(HcAcross(face))).ToArray();
        var steps=new List<Vector3>{HcFoot(c,c.Who.Id)+face*1.02f};var stop=new Dictionary<int,int>();
        foreach(int m in order){
            var to=HcFoot(c,m)+face*1.02f;
            if(steps[^1].DistanceTo(to)>.5f){steps.Add(steps[^1].Lerp(to,.5f)+face*.42f);steps.Add(to);}
            stop[m]=steps.Count-1;
        }
        float When(int j)=>.36f+(1.36f-.36f)*j/(steps.Count-1);
        var runner=f.Hub("Skipping seed",default);runner.StartAt=.1f;
        runner.Sizes.AddRange([(0,.05f),(.17f,1)]);
        runner.Animate=(p,t)=>{
            float now=t+.1f,size=p.Node.Scale.X;Vector3 at;float spin=now*9;
            if(now<.24f)at=tip()+SZ*.2f;
            else if(now<.36f)at=(tip()+SZ*.2f).Lerp(steps[0]+SZ*.2f,Ease(now,.24f,.36f));
            else{
                float u=Math.Min(steps.Count-1.0001f,(now-.36f)/(1.36f-.36f)*(steps.Count-1));int j=(int)u;u-=j;
                at=steps[j].Lerp(steps[j+1],u)+SZ*(.2f+4*u*(1-u)*.86f);
            }
            if(now>1.36f)at=steps[^1]+SZ*(.2f-1.1f*Ease(now,1.36f,1.53f));
            p.Node.Position=at;p.Node.Basis=new Basis(HcAcross(face),spin).Scaled(Vector3.One*size);
        };
        On(f.Ovoid("Seed",default,SZ,.37f,.49f,DryStem,Surface.Bark),runner);
        On(f.Ovoid("Seed cap",SZ*.18f,SZ,.41f,.25f,OldLeaf,Surface.Bark),runner);
        foreach(int k in new[]{-1,1}){var blade=Blade(f,runner,"First leaf",SZ*.25f,(SZ+SX*k*.8f).Normalized(),.29f,.63f,SpringLeaf,.16f);SpUntil(blade,1.53f,.02f);}
        foreach(var p in f.Pieces.Where(p=>p.Parent==runner))SpUntil(p,1.53f,.02f);
        var trail=Brief(f.Light("Seed light",default,1.8f,PollenGold,Surface.Spark,.85f),.12f,1.36f);
        trail.Animate=(p,_)=>p.Node.Position=runner.Node.Position;
        for(int j=0;j<steps.Count;j++){
            float at=When(j),gone=2.13f+.045f*(steps.Count-j);var root=steps[j];bool main=stop.ContainsValue(j);
            float tall=main?1.18f:.7f;
            Seedbed(f,root,main?1.6f:1.05f,at-.035f,gone+.34f,SpringLeaf);
            var shoot=f.Hub("Shoot",root);shoot.StartAt=at;
            shoot.Path.AddRange([root-SZ*tall,root,root,root-SZ*(tall+.8f)]);shoot.PathAt.AddRange([0,.13f,gone-at,gone-at+.26f]);
            On(f.Limb("Sprout",root-SZ*.2f,root+SZ*tall*.55f,.13f,PineGreen,Surface.Bark),shoot);
            int leaves=main?5:3;
            for(int k=0;k<leaves;k++){
                var o=SX.Rotated(SZ,k*Mathf.Tau/leaves+j*.8f);
                var blade=Blade(f,shoot,"Shoot leaf",root+SZ*tall*.45f,(SZ+o*.1f).Normalized(),main?.31f:.22f,main?.86f:.53f,k%2==0?SpringLeaf:PollenGold.Lerp(SpringLeaf,.55f),.2f);
                blade.Hinge=SZ.Cross(o);blade.Turn.AddRange([(0,0),(.1f,0),(.29f,59),(gone-at-.17f,59),(gone-at+.02f,3)]);
            }
            Slivers(f,root+SZ*.1f,face,main?.95f:.6f,main?6:3,Silt,at,.09f);
            var puff=Brief(f.Light("Pollen puff",root+SZ*.5f,main?1.6f:1,PollenGold,Surface.Smoke,.6f),at,.36f,.3f);puff.GrowTo=1.5f;
        }
        int n=0;
        foreach(int m in c.Marks){
            int burdens=s.Clean||m==c.Who.Id?0:m==s.Patient?2:1;
            int taken=burdens==0?0:s.Improved&&m==s.Patient?2:1;
            Thorns(f,c,m,taken,When(stop[m])+.05f);
            var foot=HcFoot(c,m);
            HcBurst(c,HcWorld(m),1.6f,2.2f,0);
            Brief(f.Floor("Spring ring",foot+SZ*.09f,2.6f,SpringLeaf,Surface.Wave,.85f),1.58f,.7f,.25f);
            for(int j=0;j<7;j++){
                var o=face.Rotated(SZ,j*Mathf.Tau/7);
                var lift=f.Ovoid("Rising pollen",foot+o*.72f,SZ,.13f,.21f,j%2==0?PollenGold:SpringLeaf,Surface.Mint);
                Brief(lift,1.6f+.018f*j,.55f);lift.FadeOut=.12f;
                lift.Path.AddRange([foot+o*.74f+SZ*.02f,foot+o.Rotated(SZ,.9f)*.68f+SZ*1.05f,foot+o.Rotated(SZ,1.8f)*.3f+SZ*2.1f]);
            }
            GreenRise(f,c,m,1.6f);
            // Turn cells sit above health. Only a cleansed friend is paid five of them.
            n++;
        }
        return .08f;
    }

    // â”€â”€ Reflower Â· a dead bloom runs backward â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
    float BackBloom(Casting c)
    {
        c.Beats(.656f,1.086f,1.877f,2.821f);
        var f=GroveStage(c,2.94f);int m=c.Marks[0];var tip=AmberTip(c);var face=HcCam(c);var across=HcAcross(face);
        var root=HcFoot(c,m)-face*.62f;
        AmberGlow(f,tip,.01f,.75f,2.5f);AmberGlow(f,tip,2.1f,2.65f,1.2f);
        AmberRoad(f,tip,root+SZ*.12f,SZ*1.35f,PollenGold,.05f,.36f,8);
        Seedbed(f,root,3.3f,.2f,2.88f,PollenGold);
        const int links=12;
        // Bent flat at first. The stem straightens from the root as the years come off it.
        float Alive(float t)=>Ease(t,.62f,1.42f);
        Vector3 Stem(float u,float t){
            float a=u*(1-Alive(t))*2.55f,up=Ease(t,.27f,.6f)*(1-Ease(t,1.86f,2.62f));
            float r=3.15f;
            var p=a<.02f?SZ*r*u:across*(r*u*(1-MathF.Cos(a))/a)+SZ*(r*u*MathF.Sin(a)/a);
            return root+p-SZ*(4.3f*(1-up));
        }
        for(int j=0;j<links;j++){
            int k=j;
            foreach(bool green in new[]{false,true}){
                var link=f.Hub("Stem joint",default);
                link.Animate=(p,t)=>{
                    var a=Stem(k/(float)links,t);var d=Stem((k+1)/(float)links,t)-a;
                    // The living stem closes over the dry one from the root upward.
                    float wrap=green?Ease(t,.6f+.055f*k,.76f+.055f*k):1;
                    p.Node.Position=a;p.Node.Basis=HcTurnTo(SX,d)*Basis.FromScale(new(d.Length()*1.13f,Math.Max(.001f,wrap),Math.Max(.001f,wrap)));
                };
                On(f.Limb(green?"Living stem":"Dry stem",default,SX,(green?.3f:.23f)-.009f*j,green?SpringLeaf:DryStem,Surface.Bark),link);
            }
        }
        var crown=f.Hub("Bloom",default);
        crown.Animate=(p,t)=>{var top=Stem(1,t);p.Node.Position=top;p.Node.Basis=HcTurnTo(SZ,top-Stem(1-1f/links,t));};
        On(f.Ovoid("Calyx",default,SZ,.6f,.5f,PineGreen,Surface.Mint),crown);
        for(int ring=0;ring<2;ring++)for(int j=0;j<8-ring*2;j++){
            int count=8-ring*2;var o=SX.Rotated(SZ,j*Mathf.Tau/count+ring*.4f);
            foreach(bool fresh in new[]{false,true}){
                var petal=On(f.Ovoid(fresh?"Living petal":"Dead petal",o*(.17f-.05f*ring)+SZ*.13f,(SZ+o*.08f).Normalized(),.52f-.08f*ring,1.36f-.28f*ring,
                    fresh?ring==0?RoseHeart:PollenGold:ring==0?OldLeaf:DryStem,Surface.Mint),crown);
                petal.Offset=new(0,0,(1.36f-.28f*ring)*.5f);
                petal.Hinge=SZ.Cross(o);
                // Hanging and brown, then open and pale, then folded shut: a flower's life in reverse.
                float w=.82f+.018f*j+.06f*ring;
                petal.Turn.AddRange([(0,143),(w,143),(w+.31f,77-22*ring),(1.33f,72-22*ring),(1.6f,-4)]);
                float when=w+.05f;
                petal.Animate=(p,t)=>{
                    float change=Ease(t,when,when+.28f),k=fresh?change:1-change;
                    p.Node.Basis=p.Node.Basis.ScaledLocal(new(Math.Max(.001f,k*(fresh?1.06f:1)),Math.Max(.001f,.23f*k),Math.Max(.001f,.55f+.45f*(fresh?change:1))));
                };
            }
        }
        // Two fallen petals lift off the ground and find their places.
        for(int j=0;j<5;j++){
            var from=root+across.Rotated(SZ,j*1.31f)*(1.25f+.2f*(j%2))+SZ*.09f;float when=.76f+.055f*j;
            var back=f.Hub("Returning petal",from);back.StartAt=.24f;
            back.Animate=(p,t)=>{
                float now=t+.24f,u=Ease(now,when,when+.5f);var top=Stem(1,now)+SZ*.3f;
                p.Node.Position=from.Lerp(top,u)+SZ*(.55f*Crest(u))-SZ*(.5f*(1-Ease(now,.24f,.42f)));
                p.Node.Basis=new Basis(across,u*5.4f).Scaled(Vector3.One*(1-.9f*Ease(now,when+.42f,when+.5f)));
            };
            HcSpan(Thin(On(f.Ovoid("Dry petal",from,across,.43f,.86f,j%2==0?OldLeaf:AmberDeep,Surface.Mint),back),.16f),.24f,when+.5f,.02f);
        }
        HcBurst(c,HcWorld(m),1.6f,4.3f,0);
        Brief(f.Light("Return",HcChest(c,m),4.7f,PollenGold,Surface.Starburst,.96f),1.57f,.46f,.25f).Sparks=(PollenGold,48,2.2f,1.5f);
        Brief(f.Floor("Living ground",HcFoot(c,m)+SZ*.1f,3.7f,SpringLeaf,Surface.Wave,.88f),1.59f,.92f,.2f);
        for(int j=0;j<9;j++){
            var o=face.Rotated(SZ,j*Mathf.Tau/9);var at=HcFoot(c,m)+o*(.96f+.13f*(j%3));
            var sprig=Blade(f,f.Hub("New grass bed",at),"New grass",at,(SZ+o*.35f).Normalized(),.17f,.52f+.13f*(j%3),SpringLeaf,.25f);
            sprig.StartAt=1.61f+.02f*j;SpUntil(sprig,2.72f,.05f);
            sprig.Path.AddRange([at-SZ*.8f,at,at,at-SZ*.9f]);sprig.PathAt.AddRange([0,.16f,.72f,1.02f]);
        }
        GreenRise(f,c,m,1.6f);
        return .1f;
    }

    // â”€â”€ Closed Bud Â· sepals take the next blow â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
    float BudLock(Casting c)
    {
        c.Beats(.519f,.941f,1.772f,2.829f);
        var f=GroveStage(c,2.94f);var s=PollenStudy!;int m=s.Patient;var tip=AmberTip(c);
        var face=HcCam(c);var root=HcFoot(c,m);var chest=HcChest(c,m);
        // The wound comes first. Health passes the mark at eight cells before anything answers.
        DenTrail(f,HcChest(c,s.Enemy),chest,SZ*.72f,ThornRed,.015f,.25f,1.1f);
        FuryReaction(c,m,.27f,.05f);
        Brief(f.Light("Blow",chest+face*.4f,2.7f,ThornRed,Surface.Starburst,.93f),.25f,.26f,.3f);
        AmberGlow(f,tip,.3f,.95f,2.4f);AmberGlow(f,tip,2,2.6f,1.2f);
        AmberRoad(f,tip,root+SZ*.1f,SZ*1.1f,SpringLeaf,.33f,.24f,7);
        Seedbed(f,root,3.5f,.4f,2.86f,SpringLeaf);
        float tall=HcCrown(c,m).Z+.85f;
        for(int ring=0;ring<2;ring++)for(int j=0;j<5;j++){
            var o=face.Rotated(SZ,(j+.5f*(1-ring))*Mathf.Tau/5);var hinge=SZ.Cross(o);
            float rad=1.18f-.13f*ring,start=.53f+.045f*j+.1f*ring;
            var foot=root+o*rad;
            var sepal=f.Hub("Sepal",foot);sepal.StartAt=start;
            sepal.Path.AddRange([foot-SZ*(tall+.5f),foot,foot,foot-SZ*(tall+.8f)]);sepal.PathAt.AddRange([0,.33f,2.02f-start+.03f*j,2.5f-start+.03f*j]);
            sepal.Hinge=hinge;
            // Leaning out as they rise, shut at 1.6, and peeling away once the ward holds.
            sepal.Turn.AddRange([(0,27),(.3f,31),(1.28f-start,22),(1.6f-start,-9),(1.8f-start,-9),(2.13f-start,29)]);
            int parts=6;
            for(int k=0;k<parts;k++){
                float a=k/(float)parts,b=(k+1)/(float)parts;
                // Each sepal is a bowed keel of overlapping plates that narrows to a point.
                Vector3 P(float u)=>foot+SZ*(tall*u)+o*(.34f*Crest(u)-.62f*u*u);
                float wide=1.24f*MathF.Pow(1-.86f*a,.6f);
                var mid=(P(a)+P(b))*.5f;var up=(P(b)-P(a)).Normalized();
                var plate=On(f.Ovoid("Sepal plate",mid,up,wide,(P(b)-P(a)).Length()*1.55f,(k+ring)%2==0?SepalGreen:SepalGreen.Lerp(SpringLeaf,.3f),Surface.Mint),sepal);
                // Flatten along the way out, whatever way the plate was turned.
                plate.Animate=(p,_)=>{
                    var basis=p.Node.Basis;float dx=MathF.Abs(basis.X.Normalized().Dot(o)),dy=MathF.Abs(basis.Y.Normalized().Dot(o));
                    p.Node.Basis=basis.ScaledLocal(dx>dy?new(.2f,1,1):new(1,.2f,1));
                };
                On(f.Limb("Keel",P(a)+o*.13f,P(b)+o*.13f,.12f-.013f*k,k==parts-1?RosePetal:PollenGold,Surface.Bark),sepal);
            }
        }
        // The pressure left in the wound is pushed out through the seams.
        for(int j=0;j<8;j++){
            var o=face.Rotated(SZ,(j+.5f)*Mathf.Tau/8);
            var ember=f.Ovoid("Pressed out",chest,o,.14f,.36f,ThornRed,Surface.Mint);
            Arc(ember,chest+o*.5f,(root+o*(1.9f+.2f*(j%3))) with{Z=-.25f},.4f,8);
            Brief(ember,1.34f+.022f*j,.5f);ember.FadeOut=.02f;
        }
        HcBurst(c,HcWorld(m),1.6f,2.8f,0);
        Brief(f.Light("Bud shut",chest+face*.9f,3.9f,PollenGold,Surface.Starburst,.94f),1.57f,.34f,.25f);
        Brief(f.Floor("Closing ring",root+SZ*.1f,4.1f,SpringLeaf,Surface.Wave,.87f),1.58f,.78f,.25f);
        // The ward stays when the leaves have gone: a shell, its size on the bar and one turn of immunity.
        var shell=HcGrow(f.Ovoid("Ward",chest-SZ*.1f,SZ,1.95f,2.75f,Glowglass,Surface.Plasma,.3f),1.63f,.17f,2.8f,.2f);
        shell.UvScroll=new(.21f,-.17f);
        return .32f;
    }
}
