shader_type canvas_item;
render_mode unshaded;
uniform sampler2D landscape : source_color, filter_linear_mipmap;
uniform sampler2D cutout : source_color, filter_linear_mipmap;
uniform bool layered;
uniform vec4 window;
uniform vec4 figure;
uniform float sweep;
uniform float opacity = 1.;
uniform float seconds;
uniform float age;
uniform float haze;
uniform bool reverse;
uniform bool sparrow;
uniform bool water;
uniform bool rockslide;
uniform bool warmMist;
uniform bool leftMist;
uniform float burn;
float salt(vec2 pos) {
    vec3 p=fract(pos.xyx*vec3(.1031,.1030,.0973));
    p+=dot(p,p.yzx+33.33);
    return fract((p.x+p.y)*p.z);
}
float wash(vec2 p) {
    vec2 g=floor(p), t=fract(p);
    t=t*t*(3.-2.*t);
    return mix(mix(salt(g),salt(g+vec2(1,0)),t.x),
               mix(salt(g+vec2(0,1)),salt(g+vec2(1)),t.x),t.y);
}
void fragment(){
    vec2 uv=UV;
    vec2 p=window.xy+window.zw*(uv-.5);
    vec3 oil=texture(landscape,p).rgb;
    float t=seconds;
    // A blue smoke bank crosses the pass and the valley behind the bugler.
    vec2 drift=vec2(uv.x*4.-t*.19,uv.y*7.+t*.16);
    float mist=wash(drift)*.67+wash(drift*2.4+vec2(t*.21,0.))*.33;
    float cloud=smoothstep(.43,.89,mist);
    float depth=leftMist?1.-smoothstep(.23,.6,p.x):1.;
    vec3 fog=warmMist?vec3(1.,.86,.68):vec3(.51,.64,.73);
    oil=mix(oil,fog,cloud*depth*haze);
    if(sparrow) {
        // Candlelight spreads from the sparrow as the chalk circle wakes.
        float magic=smoothstep(3.,5.,age)*(1.-smoothstep(9.1,10.3,age));
        vec2 span=(p-vec2(.514,.625))*vec2(1.78,1.);
        oil+=vec3(1.,.62,.22)*exp(-length(span)*9.)*magic*(.62+.11*sin(t*6.));
    }
    if(water){
        vec2 ripple=vec2(p.x*67.-t*2.7,p.y*276.+t*6.);
        float crest=smoothstep(.67,.94,wash(ripple))*smoothstep(.42,.68,p.y)*(1.-smoothstep(.31,.54,p.x));
        oil+=crest*vec3(.19,.27,.3);
    }
    if(rockslide){
        // A growing cloud of rock dust engulfs the road after the shear.
        vec2 front=vec2(uv.x*4.-age*1.07,uv.y*5.+age*.39);
        float grit=.54*wash(front)+.31*wash(front*2.6)+.15*wash(front*7.);
        float cloudfront=smoothstep(-.16,.26,age*.31-uv.x-.55+grit+.32*uv.y);
        oil=mix(oil,vec3(.87,.75,.62)*(.6+.44*grit),cloudfront*(.38+.54*grit));
        oil+=vec3(.52,.38,.2)*exp(-abs(age-2.31)*5.)*grit;
    }
    float fire=smoothstep(.09,.49,oil.r-oil.b);
    float flutter=sin(t*5.+p.x*33.)*.06+sin(t*11.-p.x*18.)*.04;
    oil+=vec3(1.,.45,.13)*fire*burn*(flutter+.37*(mist-.43));
    if(layered){
        vec2 model=figure.xy+figure.zw*(uv-.5);
        vec4 hero=texture(cutout,model);
        hero.a*=step(0.,model.x)*step(model.x,1.)*step(0.,model.y)*step(model.y,1.);
        vec3 tint=vec3(1.,.62,.26);
        float rim=smoothstep(.32,.97,hero.r)*(.06+flutter);
        oil=mix(oil,hero.rgb+tint*rim*burn,hero.a);
    }
    // Bristles race ahead of broad strokes. The dry paper briefly carries
    // the value drawing before the wet colour fills it.
    vec2 grain=floor(uv*vec2(1280.,720.));
    float fibre=salt(grain);
    if(sweep<1.){
        vec2 b=vec2(uv.x,uv.y+.41*uv.x+.04*sin(uv.x*6.));
        if(reverse)b.x=1.-b.x;
        float tooth=.17*wash(b*vec2(5.,24.))+.085*wash(b*vec2(16.,139.))
                    +.045*wash(b*vec2(23.,370.))+.055*fibre;
        float edge=sweep*1.46-.14-(.71*b.x+.17*uv.y+tooth);
        vec3 paper=vec3(.98,.815,.56)*(.72+.27*fibre);
        float value=dot(oil,vec3(.27,.61,.12));
        vec3 sketch=paper*(.2+smoothstep(.02,.65,value)*.92);
        oil=mix(mix(paper,sketch,smoothstep(.0,.041,edge)),oil,smoothstep(.036,.22,edge));
        COLOR.a=smoothstep(-.012,.016,edge);
    }else{
        COLOR.a=1.;
    }
    COLOR.a*=opacity;
    vec2 oval=(uv-.5)*vec2(1.,1.18);
    COLOR.rgb=oil*(1.04-.58*dot(oval,oval))+.026*(fibre-.5);
}
