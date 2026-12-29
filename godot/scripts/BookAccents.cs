using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{
    void BurnLane(Casting c,Color ember,Color gold)
    {
        var f=c.Stage(c.Contact-.24f,c.Centre);
        var a=W(Places[c.Marks.First()]-c.Centre);
        var b=W(Places[c.Marks.Last()]-c.Centre);
        var axis=a.DistanceTo(b)<.01f?Vector3.Right:(b-a).Normalized();
        var normal=SZ.Cross(axis).Normalized();
        a-=axis*.97f;
        b+=axis*.97f;
        for(int i=0;i<21;i++){
            float u=i/20f, delay=.021f*i;
            var p=a.Lerp(b,u)+normal*(.18f*MathF.Sin(i*7.3f))+SZ*.13f;
            float high=.75f+.27f*MathF.Sin(i*4.74f)+.35f*(i%3);
            var flame=Brief(f.Light("Burn front",p+SZ*.42f,high*1.27f,ember,Surface.Flame,.88f),delay,.87f,.22f);
            flame.Travel=SZ*.61f+normal*.28f;
            flame.UvScroll=new(.02f,.73f);
            flame.Sparks=(gold,9,.91f,.68f);
            var coal=Brief(f.Floor("Banked coals",p,1.52f,ember,Surface.Fracture,.91f),delay,.99f,.23f);
            coal.SpinDegreesPerSecond=i%2==0?34:-34;
            Brief(f.Limb("Firebreak",p,p+SZ*high*.79f+normal*.24f,.17f,gold,Surface.Plasma,.81f,Shape.Cone),delay+.04f,.58f,.12f);
            if(i%5==0)HcLamp(f.Hub("Smolder",p+SZ*.26f),c,ember,2.19f,1.5f,delay,delay+.76f);
        }
    }

    void BasaltVolley(Casting c,int charges)
    {
        var f=c.Stage(c.Contact-.85f,c.Centre);
        var (hand,forward,left)=HcFrame(c);
        var target=HcChest(c,c.Marks[0]);
        var dark=Rgb(.11f,.13f,.19f);var rim=Rgb(.72f,.95f,1);
        for(int j=0;j<charges;j++){
            float at=.85f+(j+1)*.171f, fly=.47f-j*.057f;
            var source=hand+left*(j==0?1.32f:j==1?-1.32f:0)+SZ*(j==2?1.32f:.47f);
            var course=HcBend(source,target,SZ*.8f+left*(j-1)*.87f);
            var carrier=HcRide(f,"Stored charge",course,.03f,at-fly,fly);
            var tip=source+forward*.51f;
            var flake=On(f.Limb("Obsidian flake",source,tip,.3f,dark,Surface.Masonry,kind:Shape.Cone),carrier);
            flake.Natural=true;
            Brief(flake,.11f*j,at-.11f*j+.035f,.38f).FadeOut=.038f;
            var edge=On(f.Limb("Glacial edge",source+SZ*.115f,tip,.067f,rim,Surface.Mint,.96f),carrier);
            Brief(edge,.11f*j,at-.11f*j,.17f).FadeOut=.05f;
            HcWake(f,"Ice dust",course,at-fly,fly,11,.41f,rim,dark);
            Brief(f.Light("Splinter",target,1.68f+.26f*j,rim,Surface.Starburst,.86f),at,.241f,.26f);
            Quake(c,c.Contact+at-.85f,j==2?.117f:.054f,.11f);
        }
    }

    static void FinishStroke(Sculpt f,string material,Vector3 side,float size,Color mid,Color hot,bool aid)
    {
        // Preserve a readable centre. Each material sheds, melts or disperses
        // differently, including where two members have the same target count.
        for(int i=0;i<6;i++){
            float s=i%2==0?1:-1, n=i/5f;
            var v=side*s*(.38f+.51f*n);
            var p=(v+SZ*(n-.46f))*size;
            float start=.04f+i*.023f;
            switch(material){
                case "coal":case "night":case "venom":case "blood":{
                    bool fire=material=="coal",shade=material=="night";
                    var piece=Brief(f.Light("Drifting vapour",p,size*(fire?1.52f:.92f),mid,fire?Surface.Flame:shade?Surface.Smoke:Surface.Plasma,.72f),start,.49f,.3f);
                    piece.Travel=(fire?SZ*1.07f+v*.26f:shade?-p+SZ*.82f:v*.61f-SZ*.62f);
                    piece.SpinDegreesPerSecond=s*113;
                    break;
                }
                case "arc":case "wind":case "brine":{
                    var a=p*.48f;var b=p+SZ*(i%2==0?.51f:-.43f);
                    Brief(f.Limb("Fork",a,b,.084f,hot,Surface.Edge,.92f),start,.26f,.23f);
                    Brief(f.Limb("Bent tip",b,b+v*.87f-SZ*.14f,.053f,mid,Surface.Silk,.91f),start+.036f,.27f,.24f);
                    if(i==0)Brief(f.Floor("Wave",SZ*-.48f,size*4.2f,mid,Surface.Wave,.74f),.086f,.52f,.16f);
                    break;
                }
                case "light":case "gold":case "moss":{
                    var ray=f.Ovoid("Suspended mote",p,SZ,.126f*size,.61f*size,hot,material=="moss"?Surface.Leaf:Surface.Feather,.9f);
                    Brief(ray,start,.49f,.1f);
                    ray.Travel=SZ*.87f+v*.33f;
                    ray.SwingDegrees=s*38;
                    break;
                }
                default:{
                    bool ice=material=="cold";
                    var chip=f.Limb("Ejecta",p,p+v*.42f+SZ*.23f,(ice?.158f:.222f)*size,ice?hot:mid,ice?Surface.Mint:Surface.Masonry,kind:Shape.Cone);
                    Arc(chip,p,p+v*.81f+SZ*(aid?.42f:-.71f),.51f+n*.34f,8);
                    Brief(chip,start,.53f,.25f);
                    chip.SpinDegreesPerSecond=s*231;
                    break;
                }
            }
        }
    }
}
