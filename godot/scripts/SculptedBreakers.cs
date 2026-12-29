using Godot;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

public partial class Valley
{
    // One casting, two materials. Iron catches the sunlight. The water keeps
    // its own colour so the fire in the chain can be read against the surf.
    static Piece Forged(Sculpt f,Piece mount,string name,Vector3[] points,Vector3 normal,char section,float radius,Color tint,Surface finish)
    {
        var p=On(f.Add(name,Shape.Sphere,mount.Origin,1,1,tint,finish),mount);
        p.Loft=SweepSection(points,normal,section,radius);
        p.Natural=true;
        return p;
    }

    float AnchorBlow(Casting c)
    {
        float hit=c.Contact;
        c.Beats(hit-.43f,hit-.26f,hit+.12f,hit+.78f);
        GiantLens(c,false);
        var f=c.Stage(hit-.69f,c.Centre);
        var (_,ahead,_)=HcFrame(c);
        var front=HcCam(c);
        var side=SZ.Cross(front);
        var steel=new Color("142336");var worn=new Color("b87127");var flare=new Color("ffe799");
        var centre=front*.35f-ahead*.26f;
        var eddy=centre-ahead*1.83f+front*.29f;
        var undertow=c.Stage(hit-.91f,c.Centre);
        Ground(undertow,eddy,4.71f,new Color("104268"),new Color("74edff"),true,1.69f);
        var crown=f.Hub("Admiralty anchor",Vector3.Zero);
        // Keep the shank on the caster side. Swing the crown up from below
        // the near arm, carry it through the victim, then pull it out of the sod.
        Vector3 Seat(float t){
            float heave=Math.Clamp(t/.4f,0,1),drop=Math.Clamp((t-.4f)/.29f,0,1),pull=Math.Clamp((t-.87f)/.3f,0,1);
            return centre-ahead*(2.47f-1.48f*heave-1.05f*drop+1.84f*pull)
                +front*(1.3f*MathF.Sin(3.14f*t/.69f)*Math.Clamp(1-drop,0,1))
                +SZ*(.26f+1.6f*MathF.Sin(heave*MathF.PI*.5f)-1.56f*drop*drop+.73f*pull);
        }
        crown.Animate=(p,t)=>{
            float fall=Math.Clamp((t-.4f)/.29f,0,1);
            float sink=Ease(t,1.01f,1.34f);
            p.Node.Position=Seat(t)-SZ*(2.71f*(1-Ease(t,0,.23f))+4.45f*sink);
            float rebound=Math.Clamp((t-.71f)/.16f,0,1);
            float angle=1.68f-1.21f*fall*fall+.18f*MathF.Sin(rebound*MathF.PI);
            p.Node.Basis=new Basis(front,angle)*new Basis(side,.23f);
        };
        void Iron(Piece p){On(p,crown);p.Natural=true;}
        for(int i=0;i<12;i++){
            var ray=side.Rotated(SZ,i*Mathf.Tau/12);
            var spray=Brief(f.Light("Undertow",eddy+ray*.51f+SZ*.13f,.87f,new Color("a7e5f8"),Surface.Smoke,.69f),1.09f+.008f*i,.34f,.15f);
            spray.Travel=ray*1.03f+SZ*(.38f+.34f*(i%3));
        }
        void Shaft(float from,float to,float width,Color colour)=>Iron(f.Limb("Stock band",SZ*from,SZ*to,width,colour,Surface.Bronze));
        Shaft(0,2.51f,.39f,steel);
        foreach(float z in new[]{.27f,1.72f,2.07f,2.43f})Shaft(z-.065f,z+.064f,.52f,worn);
        Iron(f.Limb("Heart of the forge",front*.2f+SZ*.31f,front*.2f+SZ*1.68f,.079f,flare,Surface.Plain));
        var ring=Enumerable.Range(0,17).Select(i=>SZ*(2.74f+.28f*MathF.Cos(i*MathF.Tau/16))+side*(.28f*MathF.Sin(i*MathF.Tau/16))).ToArray();
        Forged(f,crown,"Shackle",ring,front,'J',.1f,worn,Surface.Bronze);
        foreach(int sign in new[]{-1,1}){
            var r=side*sign;
            Iron(f.Limb("Cross stock",SZ*1.89f,SZ*1.89f+r*.96f,.23f,steel,Surface.Bronze));
            Iron(f.Ovoid("Counterweight",SZ*1.89f+r*.88f,r,.32f,.2f,worn,Surface.Bronze));
            Vector3[] bow=[-r*.12f,r*.56f+SZ*.07f,r*1.13f+SZ*.34f,r*1.53f+SZ*.93f];
            Forged(f,crown,"Bent iron",bow,front,'J',.24f,steel,Surface.Bronze);
            Forged(f,crown,"Gold weld",bow.Select(v=>v+front*.21f).ToArray(),front,'I',.063f,flare,Surface.Ivory);
            Forged(f,crown,"Chisel", [r*1.27f+SZ*.55f,r*1.53f+SZ*.91f,r*1.61f+SZ*1.56f],front,'P',.297f,worn,Surface.Bronze);
            Forged(f,crown,"Barb",[r*1.45f+SZ*.78f,r*1.62f+SZ*1.73f],front,'N',.436f,steel,Surface.Bronze);
            for(int i=0;i<3;i++)Iron(f.Ovoid("Rivet",bow[i+1]+front*.244f,front,.129f,.096f,worn,Surface.Bronze));
        }
        HcLamp(crown,c,flare,3.7f,2.5f,.35f,.83f);
        for(int j=0;j<9;j++){
            float u=j*.03f;
            Brief(f.Streak("Spray behind blade",Seat(.31f+u),Seat(.442f+u),.72f,new Color("75faff"),.69f),.399f+u,.19f);
        }
        Brief(f.Floor("Split earth",SZ*.106f,4.17f,worn,Surface.Fracture,.84f),.64f,.67f,.24f);
        Brief(f.Light("Strike",SZ*.69f+front*.85f,4.21f,flare,Surface.Starburst,1.46f),.671f,.268f).Natural=true;
        Brief(f.Floor("Foam",SZ*.17f,5.03f,new Color("72ebff"),Surface.Wave,1.4f),.666f,.59f,.28f).Natural=true;
        HcBurst(c,c.Centre+Vector3.Up*.49f,hit,1.45f,16);
        for(int i=0;i<31;i++){
            var r=side.Rotated(SZ,i*2.4f);
            float h=.39f+.27f*(i%5);
            bool rock=i%3==0;
            var flint=f.Ovoid(rock?"Shale":"Sea spray",r*.68f+SZ*.26f,r,rock?.389f:.195f,rock?.52f:.55f,
                rock?steel:new Color("9afaff"),rock?Surface.Masonry:Surface.Ivory);
            flint.Natural=true;flint.SpinDegreesPerSecond=rock?541:119;
            Arc(flint,flint.Origin,r*(1.71f+i%6*.35f)+ahead*.67f,h*1.24f);
            Brief(flint,.68f+.016f*(i%3),.31f+.17f*h);
        }
        return hit-.48f;
    }
}
