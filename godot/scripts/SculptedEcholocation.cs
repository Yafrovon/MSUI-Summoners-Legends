using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    public sealed record RoostCase(string Mode,bool Awake,int[] Others,int? Patient){
        public bool Off=>Mode=="off";
        public bool Resist=>Mode=="resist";
    }
    public RoostCase? RoostStudy;

    // Some of the flying bodies don't export a jaw socket. Track the animated
    // head when present and otherwise follow the body on the same flight path.
    Func<Vector3> RoostMouth(Casting c){
        var origin=Figures[c.Who.Id];
        var head=origin.GetChild<Node3D>(0).FindChild("Attachment_17",true,false) as Node3D;
        var d=W(K9Dir(c));
        return ()=>head!=null?W(head.GlobalPosition-c.Centre)+d*.233f:
            W(origin.GlobalPosition-c.Centre)+SZ*1.148f+d*.558f;
    }
    float RoostNeedles(Casting c){
        c.Beats(.518f,.674f,.924f,1.848f);
        var when=F63NeedleBite(c);
        var jaw=c.Stages[0];jaw.Tone=null;
        var f=DrillFloor(c,1.848f);var mouth=RoostMouth(c);var x=SZ.Cross(HcCam(c));
        foreach(var p in jaw.Pieces){
            if(p.Name.StartsWith("Fang ")||p.Name.StartsWith("Socket ")||p.Name.StartsWith("Glint ")){
                p.Scale*=1.476f;
            }
        }
        var q=HcChest(c,c.Marks[0]);
        var hinge=jaw.Pieces.Single(p=>p.Name=="Hinge");
        // Bridge both needles to the actual mouth through the hinge.
        // Use the same basic enlargement as Stage, including the local Y offsets.
        hinge.Animate=(p,t)=>{
            var rest=p.Origin;
            var local=F63Local(jaw.Position,jaw.Rotation.Y,c.Centre+new Vector3(mouth().X,mouth().Z,-mouth().Y),BasicScale);
            float close=Ease(t,.011f,.166f)*(1-Ease(t,.453f,.719f));
            p.Node.Position=local.Lerp(rest,close);
            p.Node.Scale*=.062f+.938f*close;
        };
        SocketLight(f,mouth,.973f,1.299f,MoonAmber);
        foreach(int sign in new[]{-1,1}){
            var tip=Brief(f.Light("Tooth",default,1.198f,MoonAmber,Surface.Corona,.886f),.062f,.637f);
            tip.Animate=(p,t)=>p.Node.Position=mouth().Lerp(q+SZ*.616f,Ease(t,.287f,.645f))+x*sign*.348f;
            DenTrail(f,q+x*sign*.232f,q-W(K9Dir(c))*2.136f,SZ*1.157f+x*sign*.419f,MoonRed,.884f,.287f,.689f);
        }
        HcBurst(c,HcWorld(c.Marks[0]),.78f,2.548f,7);
        return when;
    }

    float StolenBeats(Casting c){
        c.Beats(.669f,.843f,1.167f,2.163f);
        var when=F63EchoBite(c);var s=RoostStudy!;
        var fork=c.Stages[0];fork.Tone=null;
        float before=s.Off?0:s.Resist?.2f:1,gain=Math.Min(before,s.Awake?.55f:.45f);
        foreach(var p in fork.Pieces){
            if(p.Name.StartsWith("Echo ")){p.Thickness=.137f;p.Scale=1.663f;p.Colour=MoonAmber;}
            if(p.Name.StartsWith("Tempo "))p.Scale=1.674f;
        }
        if(gain==0)fork.Pieces.RemoveAll(p=>p.Name.StartsWith("Echo ")||p.Name.StartsWith("Tempo ")||p.Name=="Stolen tempo");
        var f=DrillFloor(c,2.163f);
        SocketLight(f,RoostMouth(c),.045f,.969f,MoonViolet);
        return when;
    }

    float SonicClap(Casting c){
        var when=F63HcGust(c);var f=DrillFloor(c,2.068f);
        foreach(int m in c.Marks){
            DenTrail(f,HcChest(c,m)-W(K9Dir(c))*1.612f,HcChest(c,m),arch:default,tint:MoonIce,at:.958f,length:.092f,size:1.329f);
        }
        return when;
    }

    float BlisterWax(Casting c){
        var when=F63Fever(c);var f=DrillFloor(c,2.134f);var s=RoostStudy!;
        foreach(var piece in c.Stages[1].Pieces)if(piece.Name.StartsWith("Wax "))piece.Scale*=1.54f;
        var start=HcChest(c,c.Who.Id);var cup=W(c.Stages[0].Position-c.Centre);
        DenTrail(f,start,cup,SZ*.593f,LionGold,.019f,.187f);
        foreach(int m in c.Marks){
            HcBurst(c,HcWorld(m),1.05f,2.534f,5);
            if(s.Off)continue;
        }
        return when;
    }

    float SanguineDive(Casting c){
        c.Beats(.578f,.929f,1.377f,2.548f);
        var s=RoostStudy!;var f=DrillFloor(c,2.548f);var m=c.Marks[0];var who=c.Who.Id;
        var x=SZ.Cross(HcCam(c));var d=W(K9Dir(c));var tip=RoostMouth(c);
        var q=HcChest(c,m);var home=HcChest(c,who);
        SocketLight(f,tip,.029f,1.218f,MoonRed);
        var mantle=f.Hub("Mantle",default);
        mantle.Animate=(p,t)=>{
            p.Node.Position=tip()-d*.449f;
            Seat(p,t,.043f,.491f,1.121f,1.309f,Basis.Identity);
        };
        foreach(int sign in new[]{1,-1}){
            var hand=x*sign*1.557f-d*.959f+SZ*.896f;
            On(f.Limb("V",default,hand,.193f,CanineGum,Surface.Ivory),mantle);
            for(int i=0;i<7;i++){
                float u=i/7f;
                var a=hand*u;var b=a-d*(.363f+Crest(u)*.731f)-SZ*.312f;
                On(f.Limb("Blade",a,b,.461f,BlackFur,Surface.Plasma,kind:Shape.Cone),mantle);
                On(f.Streak("Flight",a,b,.337f,MoonRed,.764f),mantle);
            }
        }
        var held=Brief(f.Ovoid("Sip",default,SZ,.576f,.816f,CanineGum,Surface.Plasma),.179f,1.766f);
        held.Animate=(p,t)=>{
            float u=Ease(t,1.167f,1.73f);
            p.Node.Position=t<1.021f?tip().Lerp(q,Ease(t,.879f,1.021f)):q.Lerp(home,u)+SZ*(1.128f*Crest(u));
        };
        Brief(f.Light("Bite",q,3.897f,MoonRed,Surface.Starburst,.935f),1.176f,.252f);
        HcBurst(c,HcWorld(m),1.2f,3.957f,9);
        DenTrail(f,q,home,SZ*1.128f,MoonRed,1.346f,.563f,1.227f);
        if(!s.Off){
            GreenRise(f,c,who,1.916f);
        }else Slivers(f,home,x,2.031f,11,MoonRed,1.913f,.105f);
        return .929f;
    }

    float BloodDonor(Casting c){
        c.Beats(.738f,1.092f,1.779f,2.966f);
        var s=RoostStudy!;var f=DrillFloor(c,2.966f);var m=c.Marks[0];var who=c.Who.Id;
        var x=SZ.Cross(HcCam(c));var d=W(K9Dir(c));var cam=HcCam(c);
        var q=HcChest(c,m);var home=HcChest(c,who);var v=home+d*2.937f+SZ*1.776f+x*1.187f;
        foreach(int id in s.Others.Append(who)){
            bool chosen=id==s.Patient;
        }
        DenTrail(f,home,v,SZ*.441f,MoonIce,.045f,.471f);
        var curve=x*2.739f+cam*.711f+SZ*.108f;
        var tear=f.Hub("Heart",default);
        tear.Animate=(p,t)=>{
            float u=Ease(t,1.088f,1.592f);
            p.Node.Position=v.Lerp(q,u)+curve*Crest(u);
            Seat(p,t,.392f,.749f,1.577f,1.683f,Basis.Identity);
        };
        Vector3 Edge(float a)=>SZ*(MathF.Cos(a)*1.424f)+x*(MathF.Sin(a)*(.894f-.445f*MathF.Cos(a)));
        for(int j=0;j<22;j++){
            var a=Edge(j*MathF.Tau/22);var b=Edge((j+1)*MathF.Tau/22);
            On(f.Limb("Artery",a,b,.244f,j<11?MoonRed:CanineGum,Surface.Mint),tear);
            On(f.Streak("Icy edge",a+cam*.095f,b+cam*.095f,.113f,MoonIce,.809f),tear);
        }
        DenTrail(f,v,q,curve,MoonRed,1.088f,.512f,1.393f);
        Brief(f.Light("Prick",q,3.557f,MoonRed,Surface.Starburst,.951f),1.576f,.252f);
        HcBurst(c,HcWorld(m),1.6f,3.154f,8);
        for(int k=0;k<6;k++){
            float at=1.616f+k*.044f;var b=s.Patient is int id?HcChest(c,id):HcFoot(c,m)+x*(k-2.5f)*.291f;
            var bead=Brief(f.Ovoid("Bead",q,SZ,.394f,.595f,MoonRed,Surface.Plasma),at,.529f);
            for(int i=0;i<=10;i++){
                float u=i*.1f;
                bead.Path.Add(q.Lerp(b,u)+(x*1.299f+SZ*1.025f)*Crest(u));
                bead.PathAt.Add(.049f*i);
            }
            DenTrail(f,q,b,x*1.299f+SZ*1.025f,k==5?MoonHeal:MoonRed,at,.49f,.617f);
        }
        if(s.Patient is int patient){
            GreenRise(f,c,patient,2.192f);
        }
        return 1.092f;
    }

    float GlassFlutter(Casting c){
        c.Beats(.658f,1.069f,1.778f,2.946f);
        var f=DrillFloor(c,2.946f);
        var x=SZ.Cross(HcCam(c));var home=HcChest(c,c.Who.Id)+W(K9Dir(c))*1.265f+SZ*.872f;
        for(int k=0;k<c.Marks.Length;k++){
            int m=c.Marks[k],sign=k==0?1:-1;
            var q=HcChest(c,m);
            for(int i=0;i<8;i++){
                float a=(i+.5f)*.164f;
                var along=x*(sign*MathF.Cos(a))+SZ*MathF.Sin(a);
                var start=home+along*(1.411f+.111f*i);
                float at=.101f+.049f*i;float launch=1.061f+.023f*i;
                DenTrail(f,HcChest(c,c.Who.Id),start,SZ*.22f,MoonIce,at,.241f,.733f);
                var shard=f.Hub("Vane",default);
                Vector3 Route(float u)=>start.Lerp(q,u)+(x*sign*(.953f+.062f*i)+SZ*(.174f+.046f*i))*Crest(u);
                var arc=x*sign*(.953f+.062f*i)+SZ*(.174f+.046f*i);
                shard.Animate=(p,t)=>{
                    float u=Ease(t,launch,1.599f);
                    p.Node.Position=start.Lerp(q,u)+arc*Crest(u);
                    Seat(p,t,at+.153f,at+.316f,1.588f,1.695f,new Basis(HcCam(c),sign*u*3.472f));
                };
                On(f.Limb("Splinter",default,along*(1.416f-.051f*i),.373f,i%2==0?MoonIce:MoonHeal,Surface.Mint,kind:Shape.Cone),shard);
                On(f.Limb("Glint",default,along*1.417f,.073f,WhiteEdge,Surface.Mint),shard);
                for(int j=0;j<7;j++){
                    float u=j/7f;
                    Brief(f.Streak("Glide",Route(u),Route(u+1/7f),.217f,MoonHeal,.764f),launch+(1.6f-launch)*u,.135f);
                }
            }
            HcBurst(c,HcWorld(m),1.6f,3.467f,7);
            Brief(f.Light("Scatter",q,3.316f,MoonIce,Surface.Starburst,.892f),1.581f,.236f);
            Slivers(f,q,x*sign,2.621f,17,MoonIce,1.607f,.214f);
        }
        return 1.069f;
    }

    float SoundMap(Casting c){
        c.Beats(.601f,.962f,1.738f,2.937f);
        var s=RoostStudy!;var f=DrillFloor(c,2.937f);var x=SZ.Cross(HcCam(c));
        var d=W(K9Dir(c));var home=HcChest(c,c.Who.Id);var post=home+d*2.663f+SZ*.766f;
        int selected=s.Off?c.Marks[^1]:c.Marks[0];
        SocketLight(f,RoostMouth(c),.014f,1.183f,WhiteEdge);
        DenTrail(f,home,post,SZ*.357f,WhiteEdge,.084f,.241f);
        for(int j=0;j<8;j++){
            float z=(j-3.5f)*.393f;
            var slice=post+SZ*z;
            var brace=HcGrow(f.Limb("Level",slice-x*.667f,slice+x*.667f,.144f,LionGold,Surface.Mint),.246f+j*.053f,.128f,1.164f);
            brace.Travel=d*.398f;
            foreach(int m in c.Marks){
                var q=HcChest(c,m)+SZ*z;
                float go=.962f+j*.026f;
                var line=f.Hub("Read",default);
                line.Animate=(p,t)=>{
                    float u=Ease(t,go,1.6f);
                    p.Node.Position=slice.Lerp(q,u);
                    Seat(p,t,go-.04f,go+.065f,1.74f,2.197f,Basis.Identity);
                };
                float width=1.753f-Math.Abs(z)*.532f;
                for(int k=0;k<12;k++){
                    Vector3 At(int a)=>((float)Math.Cos(MathF.Tau*a/12)*x+(float)Math.Sin(MathF.Tau*a/12)*HcCam(c))*width;
                    var first=At(k);
                    var dash=On(f.Limb("Dash",At(k),At(k+1),.137f,j%2==0?WhiteEdge:LionGold,Surface.Mint),line);
                    dash.Animate=(p,t)=>{
                        float u=Ease(t,1.273f,1.593f),v=Ease(t,1.703f,2.046f);
                        p.Node.Position=first*(1-u*.433f+v*.991f);
                        p.Node.Scale*=1-u*.433f-v*.269f;
                    };
                }
            }
        }
        foreach(int m in c.Marks){
            HcBurst(c,HcWorld(m),1.6f,3.265f,7);
            Brief(f.Light("Sounding",HcChest(c,m),2.93f,LionGold,Surface.Starburst,.937f),1.579f,.259f);
        }
        return .962f;
    }

    float SonicTrap(Casting c){
        c.Beats(.706f,1.218f,1.761f,2.928f);
        var s=RoostStudy!;var f=DrillFloor(c,2.928f);int m=c.Marks[0],who=c.Who.Id;
        var face=HcCam(c);var x=SZ.Cross(face);var q=HcChest(c,m);
        Vector3 Peak(int id)=>HcCrown(c,id)+SZ*1.184f;

        var hollow=HcGrow(f.Ovoid("Hollow",q,face,2.796f,.195f,BlackFur,Surface.Plasma,.762f),.424f,.322f,1.914f);
        hollow.Blend=Blend.Alpha;hollow.Colour=new Color("250d39");
        hollow.Animate=(p,t)=>p.Node.Scale*=1-Ease(t,1.416f,1.881f)*.995f;
        for(int side=-1;side<=1;side+=2){
            for(int j=0;j<4;j++){
                var wall=f.Hub("Return",default);
                var lateral=x*side;float at=.457f+.071f*j;
                wall.Animate=(p,t)=>{
                    float u=Ease(t,1.217f,1.606f);
                    p.Node.Position=q+lateral*(1.491f-1.491f*u);
                    Seat(p,t,at,at+.179f,1.603f,1.842f,Basis.Identity);
                };
                Vector3 Part(float u)=>lateral*(Crest(u)*(.648f+.207f*j))+SZ*(3.884f*u-1.264f);
                for(int i=0;i<9;i++)
                    On(f.Limb("Wall",Part(i/9f),Part((i+1)/9f),.121f,j==0?MoonIce:MoonViolet,Surface.Mint),wall);
            }
            Brief(f.Streak("Clasp",q+x*side*2.101f,q,.543f,MoonViolet,.879f),1.449f,.294f);
        }
        Brief(f.Light("Pinch",q,3.529f,MoonViolet,Surface.Corona,.927f),1.493f,.338f);
        if(!s.Resist){
            var from=Peak(m);var to=Peak(who);
            DenTrail(f,from,to,SZ*.606f,LionGold,1.613f,.525f,1.173f);
            foreach(int side in new[]{-1,1}){
                var v=HcGrow(f.Limb("Stolen haste",from+x*side*.61f-SZ*.326f,from+SZ*.342f,.206f,LionGold,Surface.Mint),1.606f,.043f,2.194f);
                v.Animate=(p,t)=>{
                    float u=Ease(t,0,.525f);
                    p.Node.Position+=(to-from)*u+SZ*(.606f*Crest(u));
                };
            }
        }
        return 1.218f;
    }
}
