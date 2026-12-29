using Godot;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;

public partial class Sculpt
{
    // Loft an ordered set of ribs. The guides are edited in the plane normal
    // to the view. Each cross section has its own depth, roll and relief.
    internal static ArrayMesh SweepSection(Vector3[] guide,Vector3 normal,char tool,float radius)
    {
        var builder=new Builder();
        builder.Loft(guide,normal,tool,radius);
        return builder.Commit(true);
    }

    sealed partial class Builder
    {
        internal void Loft(Vector3[] guide,Vector3 normal,char kind,float radius)
        {
            bool square=kind is 'P' or 'K' or 'S' or 'B' or 'U' or 'N';
            bool angular=square||kind is 'I' or 'L' or 'X' or 'G';
            int sides=square?8:angular?6:12;
            int count=(guide.Length-1)*(angular?5:8);
            Vector3 Point(float t){
                float u=Math.Clamp(t,0,1)*(guide.Length-1);
                int i=Math.Min(guide.Length-2,(int)u);
                var a=guide[i];var b=guide[i+1];
                if(angular)return a.Lerp(b,u-i);
                return a.CubicInterpolate(b,guide[Math.Max(0,i-1)],guide[Math.Min(guide.Length-1,i+2)],u-i);
            }
            var tangent=Vector3.Right;
            for(int j=0;j<=count;j++){
                float t=(float)j/count, bulge=MathF.Sin(MathF.PI*t);
                var axis=Point(t+.006f)-Point(t-.006f);
                if(axis.LengthSquared()>.0000001f)tangent=axis.Normalized();
                var lateral=normal.Cross(tangent);
                if(lateral.LengthSquared()<.0001f)lateral=Vector3.Up.Cross(tangent);
                lateral=lateral.Normalized();
                var depth=tangent.Cross(lateral).Normalized();
                float taper=kind switch{
                    'F' or 'N' or 'X'=>1.12f-t*1.09f,
                    'H'=>MathF.Pow(1-t,.69f)*(1+.09f*MathF.Sin(34*t)),
                    'A' or 'W' or 'Y'=>MathF.Pow(Math.Max(0,bulge),.66f)*(1.36f-.57f*t),
                    'I'=>1.08f-MathF.Max(0,t-.34f)*1.59f,
                    'V'=>1-.74f*t,
                    'Q' or 'T'=>1.17f-.92f*t+.124f*MathF.Sin(4*MathF.PI*t),
                    'R'=>.93f+.07f*MathF.Sin(57*t),
                    'C'=>.67f+.33f*MathF.Cos(31.416f*t),
                    'O' or 'D' or 'G' or 'M'=>MathF.Sqrt(MathF.Max(0,bulge)),
                    'J'=>.69f+.31f*bulge,
                    'Z'=>MathF.Max(0,bulge),
                    _=>1
                };
                if(j==0||j==count)taper=.002f;
                else if(square)taper*=Math.Clamp(Math.Min(j,count-j)*.78f,0,1);
                float thick=kind switch{
                    'A' or 'W' or 'Y' or 'Z' or 'U'=>.22f,'P' or 'K'=>.57f,'S'=>1.24f,
                    'R' or 'V'=>.81f,'G' or 'M'=>.75f,_=>.96f};
                float twist=kind switch{
                    'W' or 'Y' or 'Q'=>.96f*t-.38f,'T'=>t*3.14f,'R'=>t*10,'C'=>t*15.7f,'I'=>t*.34f,_=>0};
                var mid=Point(t);
                var wide=lateral.Rotated(tangent,twist);
                var deep=depth.Rotated(tangent,twist);
                for(int k=0;k<=sides;k++){
                    float a=MathF.Tau*k/sides;
                    float x=MathF.Cos(a),y=MathF.Sin(a);
                    if(square){
                        float corner=(k%2==0?.13f:-.13f)+MathF.PI/8;
                        x=Math.Clamp(MathF.Cos(a+corner)*1.13f,-1,1);
                        y=Math.Clamp(MathF.Sin(a+corner)*1.13f,-1,1);
                    }
                    var p=mid+radius*taper*(wide*x+deep*(y*thick));
                    var n=(wide*x+deep*(y/thick)+tangent*(j==0?-1:j==count?1:0)).Normalized();
                    Vertex(p,n,(float)k/sides,t);
                    if(k==sides||j==count)continue;
                    int i=j*(sides+1)+k,next=i+sides+1;
                    idx.AddRange([i,next,i+1,i+1,next,next+1]);
                }
            }
        }
    }
}

public partial class Valley
{
    // Each command names a solid cross section and draws a separate part.
    // Control points, pivots and symmetry are authored per action, never
    // inferred from its name, element, class or place in the registry.
    static void DrawForms(Sculpt f,Piece parent,string drawing,Vector3 face,Vector3 right,
        Color dark,Color body,Color hot,float move,float hit,float stop,float scale)
    {
        var origin=parent.Origin;
        int line=0;
        foreach(var word in drawing.Split(' ',StringSplitOptions.RemoveEmptyEntries)){
            char op=word[0];
            int copies=op switch{'*'=>2,'+'=>4,'^'=>6,_=>1};
            int start=copies==1?0:1;
            char tool=word[start];
            var path=word[(start+1)..];
            float radius=tool switch{
                'D'=>.151f,'G'=>.307f,'O'=>.467f,'J'=>.197f,'M'=>.393f,'H'=>.29f,
                'I'=>.269f,'P'=>.215f,'K'=>.328f,'S'=>.359f,'B'=>.112f,
                'F'=>.188f,'W'=>.238f,'Y'=>.22f,'V'=>.134f,'U'=>.265f,
                'R'=>.082f,'L'=>.067f,'E'=>.044f,'C'=>.139f,'X'=>.094f,
                'T'=>.203f,'Q'=>.26f,'N'=>.125f,'A'=>.206f,'Z'=>.149f,
                _=>throw new InvalidDataException(word)
            };
            Surface surface=tool switch{
                'K' or 'B' or 'N' or 'C'=>Surface.Bronze,'P'=>Surface.Plank,'S'=>Surface.Masonry,
                'F' or 'J' or 'H'=>Surface.Ivory,'W' or 'Y' or 'V'=>Surface.Bark,
                'U'=>Surface.Folio,'O' or 'M'=>Surface.Carving,'R'=>Surface.Stud,
                'T' or 'Q' or 'L' or 'E' or 'Z'=>Surface.Plasma,_=>Surface.Mint};
            var color=tool switch{
                'F' or 'H'=>new Color(.56f,.48f,.33f).Lerp(hot,.22f),
                'J' or 'V' or 'S' or 'P' or 'M'=>dark.Lerp(body,.41f),
                'R' or 'B' or 'C'=>new Color(.58f,.32f,.092f).Lerp(hot,.28f),
                'L' or 'E' or 'Z' or 'N'=>hot,
                'A' or 'I' or 'W'=>body.Lerp(hot,.41f),
                'X'=>dark,
                _=>body};
            float delay=.033f*line;
            for(int repeat=0;repeat<copies;repeat++){
                float sign=op=='*'&&repeat>0?-1:1;
                var across=right*sign;var up=SZ;
                if(copies>2){
                    float phase=repeat*MathF.Tau/copies;
                    across=right.Rotated(face,phase);up=SZ.Rotated(face,phase);
                }
                float z=tool switch{'E' or 'X' or 'N'=>.37f,'B' or 'C' or 'D'=>.278f,
                    'F' or 'L' or 'G'=>.205f,'W' or 'Q' or 'V'=>-.126f,_=>0};
                var anchors=new Vector3[Math.Max(path.Length,2)];
                bool bead=path.Length==1;
                for(int i=0;i<anchors.Length;i++){
                    int p=path[bead?0:i]-'a';
                    float x=(p%5-2)*.527f,y=(2-p/5)*.511f;
                    float depth=z+.046f*line+.137f*MathF.Sin(i*1.54f+repeat*.57f);
                    anchors[i]=origin+(across*x+up*y+face*depth)*scale;
                    if(bead)anchors[i]+=up*((i==0?-1:1)*radius*scale);
                }
                Vector3 root=bead?anchors[0].Lerp(anchors[1],.5f):anchors[0];
                var points=anchors.Select(p=>p-root).ToArray();
                float extent=points.Max(p=>p.Length())+radius*scale;
                var part=On(f.Add(word,Shape.Sphere,root,extent*2,extent*2,color,surface),parent);
                part.Loft=SweepSection(points,face,tool,radius*scale);
                float at=.032f+delay+repeat*.021f;
                float end=stop+.026f*(line%3);
                HcGrow(part,at,Math.Min(.183f,hit*.24f),end,.098f);
                var free=anchors[^1]-root;
                float direction=free.Dot(across)<0?-sign:sign;
                float angle=tool switch{
                    'J'=>29,'F'=>-36,'H'=>22,'A'=>-48,'W'=>39,'V'=>31,'U'=>18,
                    'Y'=>-51,'Q'=>33,'I'=>-23,'T'=>-26,'N'=>15,'M'=>-19,'Z'=>29,_=>0};
                if(angle!=0){
                    part.Hinge=face;
                    part.Turn.Add((0,direction*angle*.31f));
                    part.Turn.Add((Math.Max(.03f,hit*.59f-at),angle*direction));
                    part.Turn.Add((Math.Max(.064f,hit-at-.018f),0));
                    part.Turn.Add((Math.Max(.103f,hit-at+.111f),-angle*direction*.24f));
                }
                if(tool is 'B' or 'K' or 'S' or 'P' or 'O' or 'C' or 'G'){
                    var radial=(root-origin).Normalized();
                    part.Path.Add(root+radial*.39f+face*.21f);part.PathAt.Add(0);
                    part.Path.Add(root);part.PathAt.Add(Math.Max(.11f,hit*.46f-at));
                    part.Path.Add(root);part.PathAt.Add(hit-at);
                    part.Path.Add(root+radial*(tool is 'P' or 'S'?.49f:.19f)-up*(tool=='S'?.42f:0));part.PathAt.Add(end-at);
                }
                // Keep rim, bosses and veins on the same moving armature.
                // They are modelled against the actual local curve, not billboards.
                if(!bead && tool is 'K' or 'B' or 'U' or 'W' or 'Y' or 'H' or 'F' or 'A' or 'P' or 'S' or 'I' or 'V' or 'J' or 'M' or 'O'){
                    float height=tool switch{'K' or 'P'=>.58f,'U' or 'W' or 'Y' or 'A'=>.235f,'S'=>1.22f,_=>.94f};
                    float width=radius*scale;
                    var metal=hot.Lerp(new Color(.63f,.42f,.14f),.39f);
                    bool pointed=tool is 'H' or 'A' or 'F' or 'W' or 'I' or 'Y' or 'V';
                    bool soft=tool is 'M' or 'O' or 'J';
                    for(int k=1;k<anchors.Length;k++){
                        float lo=(float)(k-1)/(anchors.Length-1),hi=(float)k/(anchors.Length-1);
                        Vector3 Relief(Vector3 p,float u){
                            float arch=soft?.17f+.83f*MathF.Sin(u*MathF.PI):pointed?1-.89f*u:1;
                            return p+face*(height*width*arch);
                        }
                        var from=Relief(anchors[k-1],lo);
                        var to=Relief(anchors[k],hi);
                        if(soft){
                            var centre=anchors[k-1].Lerp(anchors[k],.5f);
                            from=Relief(centre,(lo+hi)*.5f);
                        }
                        if(from.DistanceSquaredTo(to)<.0001f)continue;
                        var ridge=On(f.Limb("Inlay",from,to,scale*(pointed?.074f:.051f),metal,Surface.Bronze,kind:pointed?Shape.Cone:Shape.Cylinder),part);
                        HcGrow(ridge,at+.062f,.127f,end,.082f);
                        if(tool is 'P' or 'K' or 'J' or 'B'){
                            var pin=On(f.Ovoid("Peened head",from,face,.125f*scale,.084f*scale,metal,Surface.Stud),part);
                            HcGrow(pin,at+.087f,.085f,end,.056f);
                        }
                    }
                }
                if(tool is 'E' or 'T' or 'L' or 'D' or 'Z' or 'G'){
                    part.UvScroll=new(.31f,-1.23f);
                    var jewel=On(f.Light("Reflected edge",root+face*(radius*.82f*scale),scale*(tool=='G'?1.19f:.58f),hot,Surface.Spark,.67f),part);
                    Brief(jewel,Math.Max(at,hit-.22f+delay),.36f,.14f);
                    if(tool is 'L' or 'E' or 'T' or 'Z'){
                        for(int i=1;i<anchors.Length;i++){
                            var lineA=anchors[i-1]+face*radius*scale;
                            var lineB=anchors[i]+face*radius*scale;
                            var edge=On(f.Limb("Molten filament",lineA,lineB,radius*.56f*scale,hot,Surface.Plain,.87f),part);
                            HcGrow(edge,at+.026f*i,.098f,end,.088f);
                        }
                    }
                }
            }
            line++;
        }
    }
}
