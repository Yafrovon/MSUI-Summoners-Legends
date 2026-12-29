using Godot;
using static ScrollsAndSlots.Sculpt;
using static ScrollsAndSlots.Carved;
namespace ScrollsAndSlots;

// What stands round an opened mouth. Each form is carved one unit tall, rooted at the origin, with +Y facing away from the mouth.
public partial class Valley
{
    public enum Kerb{None,Clod,Slab,Root,Icicle,Petal,Rib,Cog,Reed,Feather,Cobble,Shell,Candle,Splinter,Scale,Mushroom,Claw,Crystal,Thorn,Needle,Coin,Flame,Puff,Stele,Leaf,Drop,Fang,Blade,Link}
    static ArrayMesh RimForm(Kerb rim)=>Of("rim "+rim,RimShape(rim),new(-.56f,-.5f,-.16f),new(.56f,.5f,1.12f),.052f,p=>new Color(Math.Clamp(p.Z*.9f-.1f,0,1)*(rim is Kerb.Flame or Kerb.Candle?1:.25f),Math.Clamp(p.Y*2+.4f,0,1),Math.Clamp(.35f-p.Z,0,.6f)));
    static Vector3 V(float x,float y,float z)=>new(x,y,z);
    static Func<Vector3,float> RimShape(Kerb rim)=>rim switch{
        Kerb.Clod=>p=>{float d=Join(Egg(p,V(0,0,.26f),V(.44f,.32f,.36f)),Egg(p,V(.2f,.06f,.5f),V(.24f,.22f,.26f)),.14f)+.035f*MathF.Sin(p.X*17+p.Z*9)*MathF.Sin(p.Y*15+p.Z*13);foreach(float s in new[]{-.2f,-.05f,.12f,.27f})d=Join(d,Rod(p,V(s,.02f,.55f),V(s*1.5f,.12f+s*.2f,.95f),.06f,.022f),.05f);return d;},
        Kerb.Slab=>p=>{var q=p.Rotated(SX,-.12f);return Slab(q,V(0,0,.42f),V(.34f-.09f*q.Z+.03f*MathF.Sin(q.Z*14),.11f,.52f),.05f)+.018f*MathF.Sin(p.X*23+p.Z*11);},
        Kerb.Root=>p=>Chain(p,.06f,(V(0,0,-.1f),.17f),(V(.05f,.12f,.32f),.13f),(V(-.12f,.24f,.62f),.1f),(V(-.02f,.1f,.9f),.07f),(V(.2f,.02f,.84f),.04f)),
        Kerb.Icicle=>p=>{float r=.24f*(1-p.Z*.97f)+.012f;var q=V(MathF.Abs(p.X),MathF.Abs(p.Y),0);float hex=Math.Max(q.X*.866f+q.Y*.5f,q.Y)-r;return Math.Max(hex*.9f,Math.Max(p.Z-1.02f,-p.Z-.12f));},
        Kerb.Petal=>p=>{float z=Math.Clamp(p.Z,0,1),w=.42f*MathF.Pow(MathF.Sin(MathF.PI*(.12f+.86f*z)),.7f),c=.34f*z*z-.35f*p.X*p.X;return Math.Max(MathF.Abs(p.Y-c)-.05f,Math.Max(MathF.Abs(p.X)-w,Math.Max(p.Z-1.02f,-p.Z-.05f)))*.75f;},
        Kerb.Rib=>p=>Join(Chain(p,.03f,(V(0,.02f,-.1f),.12f),(V(0,.27f,.3f),.09f),(V(0,.26f,.65f),.075f),(V(0,-.02f,1),.035f)),Egg(p,V(0,.02f,0),V(.17f,.14f,.12f)),.06f),
        Kerb.Cog=>p=>{var q=p-SZ*.42f;float a=MathF.Atan2(q.Z,q.X),r=MathF.Sqrt(q.X*q.X+q.Z*q.Z);float d=Math.Max(r-.4f-.075f*Math.Clamp(MathF.Sin(a*8)*2,-1,1),MathF.Abs(q.Y)-.085f);return Math.Max(d,.13f-r)*.8f;},
        Kerb.Reed=>p=>Join(Chain(p,.02f,(V(0,0,-.1f),.05f),(V(.03f,.05f,.5f),.042f),(V(.08f,.13f,.98f),.02f)),Rod(p,V(.045f,.075f,.6f),V(.07f,.11f,.84f),.095f,.085f),.03f),
        Kerb.Feather=>p=>{float z=Math.Clamp(p.Z,0,1),w=.27f*MathF.Pow(MathF.Sin(MathF.PI*(.1f+.86f*z)),.55f),c=.2f*z*z;float notch=.05f*Math.Max(0,MathF.Sin((p.Z+MathF.Abs(p.X)*.9f)*38));return Join(Math.Max(MathF.Abs(p.Y-c)-.042f,Math.Max(MathF.Abs(p.X)-w+notch,Math.Max(p.Z-1.03f,.14f-p.Z)))*.8f,Rod(p,V(0,0,-.1f),V(0,.2f,.98f),.05f,.02f),.02f);},
        Kerb.Cobble=>p=>Egg(p,V(0,0,.24f),V(.42f,.34f,.32f))+.02f*MathF.Sin(p.X*9+p.Z*7)*MathF.Cos(p.Y*8),
        Kerb.Shell=>p=>{float a=MathF.Atan2(p.X,p.Z+.06f),r=MathF.Sqrt(p.X*p.X+(p.Z+.06f)*(p.Z+.06f));float c=.24f*r*r;return Math.Max(MathF.Abs(p.Y-c+.03f*MathF.Cos(a*15))-.055f,Math.Max(r-.86f-.03f*MathF.Cos(a*15),MathF.Abs(a)-.78f))*.75f;},
        Kerb.Candle=>p=>Join(Join(Rod(p,V(0,0,-.1f),V(0,0,.56f),.16f,.13f),Rod(p,V(.11f,.05f,.5f),V(.13f,.07f,.24f),.05f,.035f),.05f),Join(Egg(p,V(0,0,.76f),V(.085f,.085f,.13f)),Rod(p,V(0,0,.8f),V(.02f,0,1),.05f,.012f),.05f),.015f),
        Kerb.Splinter=>p=>Math.Max(Slab(p,V(0,0,.4f),V(.2f*(1.05f-p.Z*.75f),.09f*(1.1f-p.Z*.7f),.62f),.02f),p.Z-.72f-.3f*MathF.Abs(MathF.Sin(p.X*13+1)))*.8f+.01f*MathF.Sin(p.X*40),
        Kerb.Scale=>p=>{float c=.3f*p.X*p.X+.22f*p.Z*p.Z;float r=MathF.Sqrt(p.X*p.X*1.35f+MathF.Pow(p.Z-.42f,2));return Math.Max(MathF.Abs(p.Y-.18f+c)-.055f,r-.47f)*.8f;},
        Kerb.Mushroom=>p=>{float cap=Math.Max(Egg(p,V(0,.03f,.66f),V(.42f,.42f,.32f)),.62f-p.Z);return Join(cap,Rod(p,V(0,0,-.1f),V(0,.03f,.7f),.13f,.09f),.05f);},
        Kerb.Claw=>p=>Chain(p,.03f,(V(0,.08f,-.1f),.17f),(V(0,.2f,.3f),.14f),(V(0,.14f,.66f),.09f),(V(0,-.14f,1),.012f)),
        Kerb.Crystal=>p=>{float One(Vector3 q,float r,float h){float hex=Math.Max(MathF.Abs(q.X)*.866f+MathF.Abs(q.Y)*.5f,MathF.Abs(q.Y))-r;return Math.Max(hex,Math.Max((q.Z-h+.22f)*.55f+hex*.75f,-q.Z-.12f));}return Math.Min(One(p,.17f,1),Math.Min(One((p-SX*.2f).Rotated(SY,-.35f),.12f,.66f),One((p+SX*.2f).Rotated(SY,.4f),.1f,.52f)));},
        Kerb.Thorn=>p=>Join(Chain(p,.03f,(V(0,0,-.1f),.1f),(V(.03f,.1f,.45f),.075f),(V(-.03f,.05f,1),.012f)),Join(Rod(p,V(.02f,.06f,.35f),V(.26f,.12f,.5f),.06f,.01f),Rod(p,V(0,.07f,.58f),V(-.22f,.13f,.74f),.05f,.008f),.03f),.04f),
        Kerb.Needle=>p=>Math.Max(Rod(p,V(0,0,-.1f),V(0,.08f,1),.04f,.055f),-Rod(p,V(0,.06f,.8f),V(0,.075f,.92f),.024f,.024f)),
        Kerb.Coin=>p=>{var q=p-SZ*.4f;float r=MathF.Sqrt(q.X*q.X+q.Z*q.Z);return Math.Min(Math.Max(r-.42f,MathF.Abs(q.Y)-.055f),Math.Max(MathF.Abs(r-.37f)-.045f,MathF.Abs(q.Y)-.095f));},
        Kerb.Flame=>p=>Join(Chain(p,.08f,(V(0,0,0),.2f),(V(.06f,0,.3f),.19f),(V(-.05f,.04f,.66f),.09f),(V(.07f,.02f,1),.01f)),Chain(p,.06f,(V(.16f,0,.05f),.1f),(V(.27f,.03f,.32f),.07f),(V(.2f,.03f,.58f),.008f)),.07f),
        Kerb.Puff=>p=>Join(Join(Egg(p,V(0,0,.3f),V(.32f,.26f,.28f)),Egg(p,V(.25f,.04f,.24f),V(.22f,.2f,.2f)),.1f),Join(Egg(p,V(-.24f,.03f,.26f),V(.23f,.2f,.2f)),Egg(p,V(.05f,.03f,.54f),V(.22f,.2f,.2f)),.1f),.1f),
        Kerb.Stele=>p=>{float d=Math.Max(Slab(p,V(0,0,.42f),V(.27f,.11f,.55f),.03f),MathF.Sqrt(p.X*p.X+MathF.Pow(p.Z-.7f,2))-.3f+Math.Min(0,(p.Z-.7f))*2);return Math.Max(d,-Slab(p,V(0,.12f,.55f),V(.045f,.035f,.22f),.01f));},
        Kerb.Leaf=>p=>{float z=Math.Clamp(p.Z,0,1),w=.34f*MathF.Pow(z,.6f)*MathF.Pow(1.02f-z,.8f)*1.9f+.02f,c=.3f*z*z-.4f*z+.35f*MathF.Abs(p.X);return Math.Max(MathF.Abs(p.Y-c)-.045f,Math.Max(MathF.Abs(p.X)-w-.025f*MathF.Sin(p.Z*44),Math.Max(p.Z-1.04f,-p.Z-.08f)))*.75f;},
        Kerb.Drop=>p=>Join(Egg(p,V(0,0,.3f),V(.28f,.28f,.28f)),Rod(p,V(0,0,.44f),V(0,.03f,.96f),.15f,.008f),.14f),
        Kerb.Fang=>p=>Join(Chain(p,.03f,(V(0,0,-.1f),.2f),(V(0,.06f,.4f),.15f),(V(0,-.05f,1),.012f)),Egg(p,V(0,0,.02f),V(.27f,.22f,.13f)),.05f),
        Kerb.Blade=>p=>{float w=.15f*MathF.Pow(Math.Clamp(1.03f-p.Z,0,1),.45f);return Math.Max(MathF.Abs(p.X)/Math.Max(.02f,w)+MathF.Abs(p.Y)/.06f-1,Math.Max(p.Z-1.02f,-p.Z-.1f))*.055f;},
        _=>p=>{var q=p-SZ*.42f;float k=Math.Max(MathF.Abs(q.Z)-.2f,0);float o=MathF.Sqrt(q.X*q.X+k*k)-.21f;return MathF.Sqrt(o*o+q.Y*q.Y)-.085f;}};
}
