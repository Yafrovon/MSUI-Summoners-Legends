// Shared procedural helpers for the spell VFX library (scripts/Vfx). No textures:
// every pattern is analytic so effects stay crisp at any scale and cost nothing to stream.
float fxh(vec2 p) { p = fract(p * vec2(123.34, 456.21)); p += dot(p, p + 45.32); return fract(p.x * p.y); }
float fxn(vec2 p) {
    vec2 i = floor(p); vec2 f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(fxh(i), fxh(i + vec2(1, 0)), f.x), mix(fxh(i + vec2(0, 1)), fxh(i + vec2(1, 1)), f.x), f.y);
}
float fbm(vec2 p) { float a = 0.5, s = 0.0; for (int i = 0; i < 4; i++) { s += a * fxn(p); p = p * 2.03 + 17.1; a *= 0.5; } return s; }
// Cellular distance (cracks, frost facets).
float cells(vec2 p) {
    vec2 i = floor(p); vec2 f = fract(p); float d1 = 8.0, d2 = 8.0;
    for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++) {
        vec2 g = vec2(float(x), float(y)); vec2 o = vec2(fxh(i + g), fxh(i + g + 7.7));
        float d = length(g + o - f); if (d < d1) { d2 = d1; d1 = d; } else if (d < d2) d2 = d;
    }
    return d2 - d1;
}
vec3 ramp3(vec3 c_hot, vec3 c_mid, vec3 c_cool, float t) { return t > 0.5 ? mix(c_mid, c_hot, (t - 0.5) * 2.0) : mix(c_cool, c_mid, t * 2.0); }
