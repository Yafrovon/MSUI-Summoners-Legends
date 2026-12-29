// The energy that hangs on the edge of a conjured body and takes the hardness off it.
// It is worked out in world space about the body, so flame climbs, frost sinks and nothing swims when the body moves.
uniform int hem = 0;
uniform vec3 glow : source_color = vec3(.5,.8,1.0);
uniform vec3 core : source_color = vec3(.9,1.0,1.0);
uniform float layer = 0.0;
uniform float reach = .16;
uniform float rag = 1.0;
uniform float grain = 5.0;
uniform float power = 1.0;
uniform float fade = 1.0;
uniform float clock = 0.0;
uniform float seed = 0.0;
varying vec3 at;
varying float high;

float cell(vec3 p){p=fract(p*vec3(.1031,.1030,.0973));p+=dot(p,p.yxz+33.33);return fract((p.x+p.y)*p.z);}
float soft(vec3 p){
    vec3 i=floor(p),f=fract(p);f=f*f*(3.0-2.0*f);
    return mix(mix(mix(cell(i),cell(i+vec3(1,0,0)),f.x),mix(cell(i+vec3(0,1,0)),cell(i+vec3(1,1,0)),f.x),f.y),
        mix(mix(cell(i+vec3(0,0,1)),cell(i+vec3(1,0,1)),f.x),mix(cell(i+vec3(0,1,1)),cell(i+vec3(1,1,1)),f.x),f.y),f.z);
}
// 0 flame, 1 frost breath, 2 smoke, 3 static, 4 motes, 5 bloom, 6 tide
vec3 drift(){return hem==0?vec3(0.0,1.5,0.0):hem==1?vec3(0.0,-.7,0.0):hem==2?vec3(.25,.7,0.0):hem==4?vec3(.15,1.0,.1):vec3(0.0);}
float tongue_of(float w){return smoothstep(.42,.9,w)*1.6;}
vec3 shell(vec3 v,vec3 n,vec3 home){
    vec3 p=v-home;float w=soft(p*grain*.6-drift()*clock*1.6+seed);
    // Tongues, not a band: most of the shell stays on the body and a few places reach far.
    float tongue=smoothstep(.42,.9,w)*2.1;
    float wave=hem==6?.25+1.3*soft(vec3(p.x*3.0,p.y*5.0-clock*2.2,p.z*3.0)+seed):hem==3?.15+1.6*smoothstep(.5,.85,soft(p*7.0+floor(clock*14.0)*3.1)):hem==5?.8:.12+tongue;
    return v+n*reach*layer*wave+drift()*reach*layer*(.1+.9*tongue_of(w));
}
// How much of the energy is here. The further from the body, the more of it has torn away.
float veil(){
    vec3 p=at*grain;float n;
    if(hem==0)n=soft(vec3(p.x,p.y*.45,p.z)-vec3(0.0,clock*3.4,0.0)+seed)*.65+soft(p*2.3-vec3(0.0,clock*6.0,0.0)+seed)*.35;
    else if(hem==3){float j=floor(clock*14.0);n=1.0-abs(soft(p*1.3+j*5.3+seed)-.5)*5.0;}
    else if(hem==4)n=smoothstep(.5,.78,soft(p*2.6-drift()*clock*1.4+seed))*1.15;
    else if(hem==5)n=.72+.28*sin(clock*3.0+seed);
    else if(hem==6)n=.35+.75*soft(vec3(p.x*.7,p.y*1.6-clock*2.4,p.z*.7)+seed);
    else n=soft(p*.8-drift()*clock*1.1+seed)*.7+soft(p*2.0-drift()*clock*1.9+seed)*.3;
    float need=mix(.16,.78,layer)*rag;return smoothstep(need-.16,need+.2,n)*(1.0-smoothstep(1.0,2.2,layer))*smoothstep(-.02,.2,high);
}
