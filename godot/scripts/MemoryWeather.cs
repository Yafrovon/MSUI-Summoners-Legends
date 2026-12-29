using Godot;

namespace ScrollsAndSlots;

public partial class WarGame
{
    static void RescueFlight(Control c,float t){
        // The flock leaves the quay in waves and converges above the skiff.
        // Project two wing joints separately so the tips trail the downstroke.
        for(int i=0;i<41;i++){
            float age=t-17.26f-i*.085f;
            if(age<0)continue;
            float u=Mathf.Clamp(age/4.13f,0,1);
            float phase=i*2.4f+t*(i%3+1.4f);
            var roost=new Vector2(418+Mathf.Sin(phase)*(92+i%7*14),281+Mathf.Cos(phase)*42-(i%5)*14);
            var start=new Vector2(i%4==0?1370:-105,418+i%7*48);
            var pos=start.Lerp(roost,1-(1-u)*(1-u));
            pos.Y-=Mathf.Sin(u*Mathf.Pi)*250;
            float depth=(1-u)*(1-u),span=8+i%6+depth*(32+i%8*6);
            float wing=age*(11+i%5)+i*6.6f;
            var tint=new Color(.99f,.91f,.75f,1-Mathf.SmoothStep(24.42f,25.78f,t));
            foreach(int side in new[]{-1,1}){
                var elbow=pos+new Vector2(.46f*side,-.21f-.36f*Mathf.Cos(wing))*span;
                var tip=elbow+new Vector2(.52f*side,.08f-.44f*Mathf.Cos(wing-.76f))*span;
                var low=elbow+Vector2.Down*span*.2f;
                c.DrawPrimitive([pos,elbow,tip,low],[tint],[]);
                c.DrawLine(low,tip,tint.Darkened(.52f),Mathf.Max(1,span*.035f),true);
            }
            c.DrawCircle(pos,span*.093f,tint);
        }
        for(int i=0;i<96;i++){
            float age=Mathf.PosMod(t+i*.71f,1.81f),v=age/1.81f;
            var pos=new Vector2(610+Mathf.Sin(i*71)*570+v*73,509+Mathf.Cos(i*19)*59-332*v*(1-v));
            c.DrawCircle(pos,.9f+i%3*.53f,new Color(.86f,.95f,1,.59f*Mathf.Sin(v*Mathf.Pi)*Mathf.SmoothStep(13,16,t)*(1-Mathf.SmoothStep(24,25,t))));
        }
    }
    static void BreakLine(Control c,float age,Texture2D? shield){
        if(shield!=null){
            float t=Math.Max(0,age-.42f);
            float width=285+165*t;
            float x=312+298*t,y=569-419*t+588*t*t;
            c.DrawSetTransform(new(x,y),t*2.73f-.26f,new(1,.8f+.18f*Mathf.Cos(5*t)));
            c.DrawTextureRect(shield,new(-width/2,-width/2,width,width),false,new Color(1,1,1,Mathf.SmoothStep(0,.31f,age)));
            c.DrawSetTransform(Vector2.Zero);
        }
        for(int i=0;i<182;i++){
            float t=age-.37f-(i%3)*.49f;
            if(t<0||t>1.3f)continue;
            float x=329+i%3*233, vx=716*Mathf.Sin(i*17.15f),vy=-193-i%13*47;
            var at=new Vector2(x+t*vx,494+vy*t+505*t*t);
            var end=at+new Vector2(vx,vy+1010*t)*.017f;
            c.DrawLine(at,end,new Color(1,.46f+i%4*.12f,.16f,1-t/1.3f),1+i%3,true);
        }
    }
    static void Snowfall(Control c,float t,float opacity){
        // Separate bands of wind carry fine snow across the gorge and the trail.
        for(int i=0;i<190;i++){
            float depth=.27f+.68f*Mathf.Pow(Mathf.Abs(Mathf.Sin(i*13.36f)),3);
            var pos=new Vector2(Mathf.PosMod(i*391+t*depth*158+38*Mathf.Sin(t*1.6f+i),1370)-45,
                Mathf.PosMod(i*157+t*(35+88*depth)+14*Mathf.Cos(t*2.7f+i),790)-35);
            var tint=new Color(.98f,.975f,1,opacity*(.13f+.51f*depth));
            c.DrawLine(pos,pos+new Vector2(6,4)*depth, tint,depth*2.1f,true);
        }
    }
    static void Summer(Control c,float t){
        // Wind carries feathers along the quay, then pollen drifts over
        // Nell's field. The same wind moves the ribbon in the pass.
        float breeze=Mathf.SmoothStep(1,4,t)*(1-Mathf.SmoothStep(8,10,t));
        if(breeze>0)for(int i=0;i<12;i++){
            float z=.55f+.42f*Mathf.Sin(i*147.5f);
            float phase=3*t+4*i;
            var at=new Vector2(Mathf.PosMod(i*473+t*(112+z*127),1510)-105,
                Mathf.PosMod(171*i+t*(48+34*z)+27*Mathf.Sin(phase),815)-50);
            float tilt=1.06f*Mathf.Cos(phase*.76f);
            var longAxis=Vector2.Right.Rotated(tilt)*z*19;
            var minor=longAxis.Orthogonal()*.29f*Mathf.Cos(phase);
            var root=at-longAxis;
            var tip=at+longAxis;
            c.DrawPrimitive([root,at+minor,tip,at-minor*.74f],[new Color(.98f,.91f,.78f,.71f*breeze)],[]);
            c.DrawLine(root-longAxis*.24f,tip,new Color(1,.95f,.83f,.73f*breeze),1,true);
        }
        float warmth=Mathf.SmoothStep(42,44,t)*(1-Mathf.SmoothStep(63.5f,65,t))
            +Mathf.SmoothStep(205,207,t)*(1-Mathf.SmoothStep(218.5f,220,t))
            +Mathf.SmoothStep(229,231,t);
        if(warmth<=0)return;
        for(int i=0;i<82;i++){
            float phase=i*47.25f+t;
            var at=new Vector2(Mathf.PosMod(187*i+31*t+24*Mathf.Sin(phase),1360)-40,
                Mathf.PosMod(341*i-23*t+15*Mathf.Cos(phase),760)-20);
            float fade=warmth*(.43f+.38f*Mathf.Cos(phase*2.31f));
            c.DrawCircle(at,1.42f+.87f*Mathf.Cos(phase),new Color(1,.87f,.45f,fade));
            if(i%3==0)c.DrawCircle(at,5.32f,new Color(1,.72f,.18f,fade*.15f));
        }
    }

    static void Rockfall(Control c,float t){
        // A second wedge breaks away with the second low impact. Fragments
        // tumble on ballistic paths through the cloud at different depths.
        float fade=Mathf.SmoothStep(.07f,.39f,t)*(1-Mathf.SmoothStep(4.62f,6.04f,t));
        if(fade<=0)return;
        static float Hash(int i){
            float x=Mathf.Sin(i*13.573f)*3794.61f;
            return 2*(x-Mathf.Floor(x))-1;
        }
        for(int i=0;i<216;i++){
            float r=Hash(i*5),s=Hash(i*5+1);
            float age=t-(i%2==0?.07f:2.16f)-.85f*(Hash(i*5+2)+1);
            if(age<=0||age>2.8f)continue;
            float depth=1.6f+.58f*r-age*.23f;
            float size=(i%19==0?32:i%7==0?15:5)*(1.1f+.6f*s)/depth;
            float turn=r*7+age*(2.2f+2*s);
            var pos=new Vector2(397+334*s+(age*(268+192*Hash(i*5+3))-95)/depth,
                171+126*Hash(i*5+4)+(age*age*367-age*(185+103*s))/depth);
            if(pos.Y>795)continue;
            var u=Vector2.Right.Rotated(turn)*size;
            var v=u.Orthogonal()*(.73f+.22f*Mathf.Sin(turn*1.3f));
            float a=fade*Mathf.SmoothStep(0,.16f,age)*Mathf.Clamp(1.27f-.4f*depth,.3f,.94f);
            var left=pos-u;var top=pos+v;var right=pos+u*.73f;var low=pos-v*.76f;
            var face=pos+u*.22f+v*.18f;
            c.DrawPrimitive([left,top,right,low],[new Color(.099f,.084f,.08f,a)],[]);
            c.DrawPrimitive([left,top,face],[new Color(.43f,.315f,.22f,a*.84f)],[]);
            c.DrawPrimitive([top,right,face],[new Color(.23f,.185f,.153f,a)],[]);
            c.DrawLine(left,top,new Color(.85f,.6f,.31f,a*.6f),1,true);
        }
    }
}
