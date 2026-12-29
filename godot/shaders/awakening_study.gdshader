shader_type spatial;
render_mode unshaded, blend_add, depth_draw_never, cull_back, fog_disabled;
uniform vec3 ink : source_color;
uniform vec3 origin;
uniform int mode;
uniform float beat;
uniform float veil;
uniform bool armor;
uniform bool quiet;
uniform int beast;
uniform bool marks;
float stroke(vec2 p,vec2 start,vec2 end,float width){
    vec2 v=end-start;
    float u=clamp(dot(p-start,v)/dot(v,v),0.,1.);
    return (1.-smoothstep(.1,width,length(p-start-u*v)))*sin(3.14159*u);
}
varying vec3 pos;
float hash(vec3 p){
    p=fract(p*.1031);
    p+=dot(p,p.yzx+33.33);
    return fract((p.x+p.y)*p.z);
}
float cloud(vec3 p){
    vec3 i=floor(p);
    vec3 v=fract(p);
    vec3 r=v*v*(3.-2.*v);
    vec2 k=vec2(0.,1.);
    return mix(mix(mix(hash(i),hash(i+k.yxx),r.x),
        mix(hash(i+k.xyx),hash(i+k.yyx),r.x),r.y),
        mix(mix(hash(i+k.xxy),hash(i+k.yxy),r.x),
        mix(hash(i+k.xyy),hash(i+1.),r.x),r.y),r.z);
}
void vertex(){
    pos=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz-origin;
    vec3 n=normalize(MODEL_NORMAL_MATRIX*NORMAL);
    float ripple=sin(pos.y*6.-beat*2.+pos.x*5.);
    vec3 offset=n*(.012+.049*veil);
    if(mode==3){
        offset=n*(.004+.006*veil)+vec3(.031*ripple,.059+.047*ripple,0.)*veil;
    }
    if(veil>0.)VERTEX+=inverse(mat3(MODEL_MATRIX))*offset;
}
void fragment(){
    float edge=pow(1.-abs(dot(NORMAL,VIEW)),2.3);
    float rise=sin(beat*2.34-pos.y*3.8+pos.x*.8);
    float breath=.64+.36*sin(beat*2.34);
    vec3 m=pos*3.2-vec3(0.,beat*.54,0.);
    float n=cloud(m+.55*cloud(m*2.4));
    float vein=pow(1.-abs(n-.53),42.);
    float flicker=smoothstep(.38,.72,n);
    vec3 core=mix(ink,vec3(1.,.96,.81),.63);
    float a=0.;
    float hot=0.;
    if(mode==1){
        a=(.02+.76*edge)*(.82+.18*rise);
        hot=.19*edge;
    }else if(mode==2){
        a=(.02+.32*flicker+.21*edge)*(.49+.51*breath);
        hot=vein*(.62+.38*rise)*(.81+.19*flicker);
    }else{
        a=.015+edge*.27+.13*flicker*(.61+.39*rise);
        hot=(.08+.2*edge)*flicker+.32*vein*(.62+.38*rise);
    }
    if(armor){a*=1.35;hot*=1.35;}
    if(veil>0.){
        hot=0.;
        a=(1.-.27*veil)*(mode==1?.14+.22*edge:.16*flicker*flicker)*(.68+.32*breath);
    }
    if(quiet){
        a*=.53;
        hot*=.42;
        if(beast!=0&&!armor){
            bool wolf=beast==4;
            vec2 p=fract(UV)*256.;
            vec2 eye=wolf?vec2(55.,44.):vec2(68.,31.);
            vec2 d=p-eye;
            float light=length(vec2(d.x,d.y-.42*d.x)*vec2(.74,1.42));
            float gleam=1.-smoothstep(1.,4.,light);
            float glow=1.-smoothstep(.1,10.,length(d));
            a+=gleam*1.6+glow*glow*1.5;
            hot+=gleam*.84;
            float toes=1.-smoothstep(.035,wolf?.182:.197,pos.y);
            float claw=toes*(.11+.42*edge+.27*flicker)*(wolf?.66:1.);
            a+=claw*(.65+.35*breath);
            hot+=claw*.09;
            if(marks){
                vec2 q=wolf?d:vec2(-d.x,d.y);
                float flare=stroke(q,vec2(-4.,6.),vec2(-24.,-3.),2.1);
                flare+=stroke(q,vec2(-11.,4.),vec2(-25.,5.),1.65);
                flare+=stroke(q,vec2(-12.,7.),vec2(-20.,11.),1.3);
                flare+=stroke(q,vec2(3.,-4.),vec2(-4.,-18.),1.9);
                flare+=stroke(q,vec2(6.,-5.),vec2(6.,-13.),1.5);
                flare+=stroke(q,vec2(-9.,3.),vec2(-32.,-12.),2.65);
                flare+=stroke(q,vec2(-6.,9.),vec2(-29.,15.),2.25);
                flare*=.81+.19*sin(beat*2.56+q.x*.19);
                a+=flare*1.27;hot+=flare*.45;
            }
        }
    }
    ALBEDO=ink*a+core*hot;
    ALPHA=1.;
}
