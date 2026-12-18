// Shared body of fx_surface.gdshader and fx_surface_top.gdshader (see those files).
#include "res://shaders/vfx/fx_common.gdshaderinc"

uniform int mode = 0;          // 0 glow, 1 ring, 2 arc slash, 3 beam, 4 decal, 5 flame, 6 fresnel, 7 pillar, 8 streak
uniform int pattern = 0;       // decal: 0 glyph, 1 frost, 2 cracks, 3 radiance, 4 swirl
uniform vec4 hot : source_color = vec4(1.0, 0.95, 0.8, 1.0);
uniform vec4 mid : source_color = vec4(1.0, 0.5, 0.15, 1.0);
uniform vec4 cool : source_color = vec4(0.5, 0.08, 0.02, 1.0);
uniform float energy = 2.0;    // HDR multiplier
uniform float progress = 0.0;
uniform float fade_in = 0.08;  // fraction of life spent fading in
uniform float fade_out = 0.45; // fraction of life spent fading out
uniform float width = 0.25;    // ring/arc band width (0..1 of radius)
uniform float scroll = 1.0;
uniform float seed = 0.0;
uniform float alpha = 1.0;
uniform float spin = 0.0;
uniform bool billboard = false;
varying vec3 vnormal;
varying vec3 vview;

void vertex() {
    if (billboard) {
        MODELVIEW_MATRIX = VIEW_MATRIX * mat4(INV_VIEW_MATRIX[0], INV_VIEW_MATRIX[1], INV_VIEW_MATRIX[2], MODEL_MATRIX[3]);
        MODELVIEW_MATRIX = MODELVIEW_MATRIX * mat4(vec4(length(MODEL_MATRIX[0].xyz), 0, 0, 0), vec4(0, length(MODEL_MATRIX[1].xyz), 0, 0), vec4(0, 0, length(MODEL_MATRIX[2].xyz), 0), vec4(0, 0, 0, 1));
        MODELVIEW_NORMAL_MATRIX = mat3(MODELVIEW_MATRIX);
    }
    vnormal = normalize((MODELVIEW_MATRIX * vec4(NORMAL, 0.0)).xyz);
    vview = normalize(-(MODELVIEW_MATRIX * vec4(VERTEX, 1.0)).xyz);
}

float life_fade(float p) {
    float a = smoothstep(0.0, max(0.001, fade_in), p);
    return a * (1.0 - smoothstep(1.0 - fade_out, 1.0, p));
}

void fragment() {
    float t = TIME * scroll + seed * 13.0;
    vec2 uv = UV;
    float a = 0.0;
    float heat = 0.0; // 1 = hot core colour, 0 = cool edge colour
    if (mode == 0) { // soft glow
        float r = length(uv * 2.0 - 1.0);
        a = pow(clamp(1.0 - r, 0.0, 1.0), 2.2);
        heat = a * a; // only the very centre reaches the hot colour; the body keeps the element hue
        a *= life_fade(progress);
    } else if (mode == 1) { // expanding shockwave ring
        vec2 c = uv * 2.0 - 1.0; float r = length(c); float ang = atan(c.y, c.x);
        float front = mix(0.08, 0.96, sqrt(progress));
        float band = width * (1.0 - progress * 0.5);
        float d = (r - front) / max(0.001, band);
        a = exp(-d * d * 3.0) * smoothstep(1.0, 0.92, r);
        float breakup = fbm(vec2(ang * 3.0 + seed * 10.0, r * 6.0 - t));
        a *= mix(0.55, 1.25, breakup);
        heat = clamp(1.0 - abs(d) * 0.7, 0.0, 1.0) * (1.0 - progress * 0.6);
        a *= 1.0 - smoothstep(0.55, 1.0, progress);
    } else if (mode == 2) { // crescent slash: uv.x along the arc, uv.y inner(0)->outer(1)
        float head = progress * 1.55;
        float tail = head - 0.75;
        float along = smoothstep(tail, tail + 0.35, uv.x) * (1.0 - smoothstep(head - 0.06, head, uv.x));
        float edge = pow(uv.y, 2.6);
        float streak = fbm(vec2(uv.x * 7.0 - t * 2.0, uv.y * 22.0 + seed * 9.0));
        a = along * edge * mix(0.45, 1.3, streak);
        heat = pow(uv.y, 7.0) * along;
        a *= 1.0 - smoothstep(0.75, 1.0, progress);
    } else if (mode == 3) { // beam: uv.x along, uv.y across
        float across = 1.0 - abs(uv.y * 2.0 - 1.0);
        float core = pow(across, 6.0);
        float flow = fbm(vec2(uv.x * 9.0 - t * 5.0, uv.y * 3.0 + seed * 5.0));
        a = (pow(across, 1.6) * mix(0.35, 1.0, flow) + core) * smoothstep(0.0, 0.04, uv.x) * smoothstep(1.0, 0.95, uv.x);
        heat = core + flow * 0.25;
        a *= life_fade(progress);
    } else if (mode == 4) { // ground decal
        vec2 c = uv * 2.0 - 1.0; float r = length(c); float ang = atan(c.y, c.x) + spin * TIME;
        float disc = smoothstep(1.0, 0.86, r);
        if (pattern == 0) { // holy/arcane glyph circle
            float rings = smoothstep(0.035, 0.0, abs(r - 0.9)) + smoothstep(0.02, 0.0, abs(r - 0.78)) * 0.8 + smoothstep(0.015, 0.0, abs(r - 0.45)) * 0.6;
            float runes = step(0.8, r) * step(r, 0.9) * step(0.55, fxn(vec2(ang * 9.0 / 3.14159 * 4.0, seed)));
            float spokes = smoothstep(0.06, 0.0, abs(sin(ang * 6.0)) * r) * step(r, 0.78) * step(0.45, r);
            a = rings + runes * 0.7 + spokes * 0.5 + (1.0 - r) * 0.12;
            heat = rings * 0.8;
        } else if (pattern == 1) { // frost: crystalline radial streaks
            float facets = cells(c * 5.0 + seed);
            float rays = pow(abs(sin(ang * 11.0 + fbm(c * 3.0) * 4.0)), 18.0) * (1.0 - r);
            a = (smoothstep(0.08, 0.0, facets) * 0.8 + rays + (1.0 - r) * 0.35) * disc;
            heat = rays;
        } else if (pattern == 2) { // glowing ground cracks
            float k = cells(c * 3.2 + seed * 3.0);
            a = smoothstep(0.07, 0.0, k) * smoothstep(1.0, 0.2, r) * 1.4;
            heat = a;
        } else if (pattern == 3) { // radiance: sunburst rays
            float rays = pow(abs(sin(ang * 8.0 + t * 0.4)), 10.0) * (1.0 - r);
            a = rays + pow(1.0 - r, 3.0);
            heat = pow(1.0 - r, 2.0);
        } else { // swirl
            float s = fbm(vec2(ang * 2.0 + r * 6.0 - t, r * 3.0));
            a = s * (1.0 - r) * 1.3;
            heat = s * s;
        }
        a *= disc * life_fade(progress);
    } else if (mode == 5) { // flame tongue (billboard, uv.y = 0 at top)
        vec2 p = vec2(uv.x * 2.0 - 1.0, 1.0 - uv.y);
        float n = fbm(vec2(p.x * 2.5 + seed * 7.0, p.y * 2.2 - t * 2.4));
        float shape = 1.0 - smoothstep(0.0, 1.0, abs(p.x) / max(0.05, (1.0 - p.y) * 0.75 + 0.05));
        shape *= smoothstep(0.0, 0.12, p.y) * (1.0 - smoothstep(0.55, 1.0, p.y + n * 0.35));
        float erode = progress * 0.9;
        a = smoothstep(erode, erode + 0.25, shape * (0.55 + n));
        heat = clamp(shape * (1.2 - p.y) * (0.6 + n), 0.0, 1.0);
        a *= life_fade(progress);
    } else if (mode == 6) { // fresnel shell (shields, orbs, ice)
        float f = pow(1.0 - abs(dot(normalize(vnormal), normalize(vview))), 2.5);
        float swirl = fbm(uv * vec2(8.0, 4.0) + vec2(t * 0.6, -t * 0.3));
        a = f * mix(0.6, 1.3, swirl) + swirl * 0.08;
        heat = f * f;
        a *= life_fade(progress);
    } else if (mode == 7) { // pillar of light (uv.y 0 top)
        float across = 1.0 - abs(uv.x * 2.0 - 1.0);
        float up = 1.0 - uv.y;
        float flow = fbm(vec2(uv.x * 6.0, uv.y * 4.0 + t * 3.0));
        a = pow(across, 2.0) * mix(0.5, 1.2, flow) * pow(1.0 - up, 0.6) * smoothstep(0.0, 0.08, up);
        heat = pow(across, 6.0) * (1.0 - up * 0.5);
        a *= life_fade(progress);
    } else { // streak (speed lines / thrusts): uv.x along
        float across = 1.0 - abs(uv.y * 2.0 - 1.0);
        float head = progress * 1.4;
        a = pow(across, 3.0) * smoothstep(head - 0.8, head, uv.x) * (1.0 - smoothstep(head, head + 0.05, uv.x));
        heat = pow(across, 8.0);
        a *= 1.0 - smoothstep(0.7, 1.0, progress);
    }
    vec3 col = ramp3(hot.rgb, mid.rgb, cool.rgb, clamp(heat, 0.0, 1.0));
    a = clamp(a * alpha, 0.0, 4.0);
    ALBEDO = col * a * energy;
}
