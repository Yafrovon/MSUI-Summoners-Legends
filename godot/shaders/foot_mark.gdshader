shader_type spatial;
render_mode unshaded, blend_premul_alpha, depth_draw_never, cull_disabled, shadows_disabled, fog_disabled, skip_vertex_transform;
// The light on the ground under a unit. See scripts/FootMark.cs. Three styles share this file, so a unit is always one
// sheet and one draw. The result is premultiplied: a dark bed goes down with the light, which keeps the colour
// readable on sunlit grass, where light alone would wash out.
uniform int style = 0;          // 0 living ground, 1 carved seal, 2 soft light
uniform int element = 0;        // in the order of School
uniform float waiting = 1.0;    // the player's three strengths, 1 is 100%
uniform float turning = 1.0;
uniform float aiming = 1.0;
uniform float turn = 0.0;       // 0 waiting, 1 this unit's turn
uniform float aim = 0.0;        // 0 none, 1 marked as a target
uniform bool ally = false;      // a marked friend gets petals opening out, a foe gets hooks closing in
uniform bool steady = false;    // the priority target of automatic play, which does not beat
uniform float crown = 0.0;      // 1 puts a boss in a band of runes
uniform float reach = 1.85;     // half the sheet, in marker radii
uniform float phase = 0.0;
uniform vec3 hot : source_color = vec3(1.0);
uniform vec3 mid : source_color = vec3(1.0);
uniform vec3 deep : source_color = vec3(0.0);
uniform vec3 second : source_color = vec3(1.0);
const float ROUND = 6.2831853;

void vertex() {
    // Drawn a hand's breadth nearer along the line of sight. It stays in the same place on screen and uneven
    // ground no longer cuts into it.
    vec3 eye = (MODELVIEW_MATRIX * vec4(VERTEX, 1.0)).xyz;
    VERTEX = eye - normalize(eye) * 0.07;
    NORMAL = vec3(0.0, 0.0, 1.0);
}
float hash(vec2 v) { return fract(sin(dot(v, vec2(127.1, 311.7))) * 43758.5453); }
float noise(vec2 p) {
    vec2 i = floor(p), f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i), hash(i + vec2(1, 0)), f.x), mix(hash(i + vec2(0, 1)), hash(i + vec2(1, 1)), f.x), f.y);
}
float cloud(vec2 p) { return 0.62 * noise(p) + 0.38 * noise(p * 2.3 + 7.0); }
float line(float d, float w) { return smoothstep(w, w * 0.25, abs(d)); }
// Angular runes between two radii. Each is a stem and two strokes chosen by its place in the band.
float runes(float round_at, float r, float middle, float half_band, float count) {
    float at = round_at * count, cell = floor(at);
    vec2 q = vec2(fract(at) - 0.5, (r - middle) / half_band);
    float one = hash(vec2(cell, 1.0)), two = hash(vec2(cell, 2.0));
    float ink = smoothstep(0.10, 0.04, abs(q.x + 0.12)) * step(abs(q.y), 0.72);
    ink = max(ink, smoothstep(0.13, 0.05, abs(q.x - 0.12 - q.y * (one > 0.5 ? 0.32 : -0.32))) * step(abs(q.y), 0.66) * step(-0.16, q.x));
    return max(ink, smoothstep(0.26, 0.1, abs(q.y - two + 0.5)) * step(abs(q.x), 0.24));
}
// Each element shows in the ground itself. Returns light, with how much ground it hides in the last part.
vec4 living(vec2 p, float r, float a, float t) {
    vec2 way = vec2(cos(a), sin(a));
    float wobble = 0.14 * (cloud(p * 2.2 + t * 0.25) - 0.5), rim = r - 1.0 - wobble;
    float body = 0.0, cover = 0.0;
    vec3 colour = mid;
    if (element == 0) {
        // Fire: a low ring of flame on charred earth, with coals inside it.
        float n = cloud(way * 3.4 + vec2(r * 1.3 - t * 0.9, t * 0.35)), fine = cloud(way * 7.0 - vec2(r * 3.0 - t * 1.6, 0.0));
        float tip = 1.02 + 0.42 * (n * 0.65 + fine * 0.35), foot = 0.80 + 0.08 * fine;
        float flame = smoothstep(foot, foot + 0.10, r) * smoothstep(tip, tip - 0.20, r), heat = clamp((tip - r) / 0.34, 0.0, 1.0);
        float coal = smoothstep(0.66, 0.82, noise(p * 7.0 + t * 0.3)) * smoothstep(1.0, 0.6, r) * smoothstep(0.15, 0.5, r);
        body = flame * (0.55 + 0.75 * heat) + coal * 0.45;
        colour = mix(mix(deep, mid, smoothstep(0.0, 0.45, heat)), mix(second, hot, 0.5), smoothstep(0.5, 1.0, heat) * flame);
        cover = smoothstep(1.12, 0.6, r) * 0.34;
    } else if (element == 1) {
        // Water: rings run outward over a lit film.
        float wave = 0.0;
        for (int k = 0; k < 3; k++) {
            float q = fract(t * 0.32 + float(k) / 3.0);
            wave += line(r - (0.36 + 0.86 * q) - wobble * 0.7, 0.075) * (1.0 - q) * smoothstep(0.0, 0.2, q);
        }
        float web = abs(cloud(p * 2.4 + vec2(t * 0.35, -t * 0.2)) - cloud(p * 2.4 + vec2(9.0 - t * 0.25, 9.0 + t * 0.3)));
        float caustic = pow(max(0.0, 1.0 - web * 2.6), 9.0), film = smoothstep(1.14, 0.95, r + wobble);
        body = wave * 0.95 + caustic * film * 0.42 + film * 0.20 + line(rim, 0.07) * 0.7;
        colour = mix(mid, hot, clamp(wave * 0.8 + caustic * 0.6, 0.0, 1.0));
        colour = mix(colour, second, 0.55 * smoothstep(0.3, 0.8, noise(p * 1.5 + 3.0)));
        cover = film * 0.22;
    } else if (element == 2) {
        // Wind: long blades of air sweep round and short ones overtake them.
        float gust = pow(0.5 + 0.5 * sin(a * 3.0 + r * 3.4 - t * 2.6), 5.0), blade = pow(0.5 + 0.5 * sin(a * 7.0 + r * 9.0 - t * 4.0), 8.0);
        float band = smoothstep(0.5, 0.96, r) * smoothstep(1.3, 1.02, r);
        body = (gust * 0.95 + blade * 0.4) * band + line(rim, 0.03) * 0.25;
        colour = mix(mix(mid, second, blade * 0.7), hot, gust * band * 0.55);
    } else if (element == 3) {
        // Light: rays stand out from a gold ring.
        float ray = pow(abs(cos(a * 8.0 + t * 0.25)), 14.0) * smoothstep(0.72, 1.0, r) * smoothstep(1.42, 1.02, r);
        float fine = pow(abs(cos(a * 24.0 - t * 0.15)), 10.0) * smoothstep(0.86, 0.98, r) * smoothstep(1.16, 1.0, r);
        body = ray * 0.85 + fine * 0.4 + line(r - 1.0, 0.045) * 0.85 + line(r - 0.86, 0.018) * 0.6 + smoothstep(1.0, 0.2, r) * 0.10;
        colour = mix(mix(mid, hot, clamp(line(r - 1.0, 0.03) + ray * 0.4, 0.0, 1.0)), second, fine * 0.5);
    } else {
        // Dark: smoke curls round, with a fel spark in it.
        float w = r * 2.0 + t * 0.45, s = cloud(vec2(cos(a + w), sin(a + w)) * 2.6 + vec2(r * 2.4, -t * 0.3));
        float band = smoothstep(0.4, 0.9, r) * smoothstep(1.36, 0.98, r);
        body = smoothstep(0.42, 0.72, s) * band * 1.05 + line(rim, 0.04) * 0.5;
        colour = mix(mix(mid, hot, smoothstep(0.6, 0.85, s)), second, smoothstep(0.68, 0.8, noise(p * 4.0 + t)) * 0.6 * band);
        cover = band * 0.45;
    }
    return vec4(colour * body, max(cover + clamp(body * 0.55, 0.0, 0.8), smoothstep(1.25, 0.35, r) * 0.42));
}
vec4 seal(vec2 p, float r, float around, float t, float px) {
    float ring = line(r - 1.0, max(0.035, px)) + line(r - 0.80, max(0.022, px)) + line(r - 1.07, max(0.014, px));
    float ink = runes(around + t * 0.02, r, 0.90, 0.10, 18.0), star = 0.0;
    for (int k = 0; k < 3; k++) {
        float at = t * 0.06 + float(k) * ROUND / 3.0, d = dot(p, vec2(cos(at), sin(at)));
        star = max(star, max(line(d - 0.39, max(0.018, px)), line(d + 0.39, max(0.018, px))) * step(r, 0.79));
    }
    float body = ring * 0.9 + ink * 0.95 + star * 0.7 + smoothstep(0.25, 0.0, abs(r - 0.9)) * 0.2;
    vec3 colour = mix(mix(mid, hot, clamp(ink * 0.5 + ring * 0.35, 0.0, 1.0)), second, star * 0.35);
    return vec4(colour * body, max(clamp(body * 0.6, 0.0, 0.85), smoothstep(1.12, 0.95, r) * 0.5));
}
void fragment() {
    vec2 p = (UV - 0.5) * 2.0 * reach;
    float r = length(p), a = atan(p.y, p.x), around = a / ROUND, t = TIME + phase, px = fwidth(r) * 1.1;
    float power = mix(waiting, turning, turn);
    vec4 sum = vec4(0.0);
    if (style == 1) sum = seal(p, r, around, t, px) * power;
    else if (style == 0 || turn > 0.01) sum = living(p, r, a, t) * power;
    if (style == 2) {
        float glow = smoothstep(1.2, 0.75, r) * smoothstep(0.25, 0.85, r);
        sum = mix(vec4(mid * glow * 0.20, smoothstep(1.25, 0.35, r) * 0.36) * waiting, sum, turn);
    }
    if (crown > 0.0) {
        float band = runes(around - t * 0.012, r, 1.27, 0.085, 26.0) * 0.9 + line(r - 1.155, max(0.018, px)) + line(r - 1.385, max(0.026, px));
        float bed = smoothstep(1.10, 1.16, r) * smoothstep(1.43, 1.38, r);
        float lit = crown * power * (style == 2 ? mix(0.7, 1.0, turn) : 1.0);
        sum = max(sum, vec4(0.0)) * (1.0 - bed * 0.75 * crown) + vec4(mix(mid, hot, 0.35) * band, max(bed * 0.5, clamp(band * 0.6, 0.0, 0.85))) * lit;
    }
    if (turn > 0.0) {
        // Only the unit in turn has a whole bright rim, outside its own ground, so it stands out even when every
        // waiting unit is lit at full strength. Two lights chase round it, as they do round the button of the skill
        // in use. The rim closes in from outside as the turn arrives.
        float lit = turn * turning, solid = min(lit, 1.0), off = abs(r - (1.16 + 0.3 * crown + 0.22 * (1.0 - turn)));
        float edge = smoothstep(0.13, 0.07, off) * 0.62, rim = line(off, max(0.05, px * 1.4)) + exp(-off / 0.10) * 0.30;
        sum = vec4(sum.rgb * (1.0 - edge * solid), max(sum.a, edge * solid)) + vec4(mix(mid, vec3(1.0, 0.97, 0.86), 0.55) * rim * lit, 0.0);
        for (int k = 0; k < 2; k++) {
            float behind = fract(t * 0.38 + float(k) * 0.5 - around);
            float tail = exp(-behind * 5.0), head = exp(-behind * 30.0) + exp(-(1.0 - behind) * 70.0);
            float m = (smoothstep(max(0.05 + 0.06 * tail + 0.09 * head, px), 0.0, off) * (0.6 * tail + 1.2 * head) + exp(-off / 0.13) * (0.25 * tail + 0.6 * head)) * lit;
            sum.rgb += mix(mid, vec3(1.0, 0.96, 0.84), clamp(head + 0.3 * tail, 0.0, 1.0)) * m;
            sum.a = max(sum.a, clamp(m * 0.5, 0.0, 0.7));
        }
    }
    if (aim > 0.0) {
        vec3 tone = ally ? vec3(0.16, 1.0, 0.55) : vec3(1.0, 0.20, 0.07), pale = ally ? vec3(0.85, 1.0, 0.9) : vec3(1.0, 0.78, 0.5);
        float beat = steady ? 0.5 : 0.5 + 0.5 * sin(TIME * 5.0);
        float quarter = (fract(around * 4.0 + 0.5) - 0.5) * ROUND / 4.0;
        // They arrive from a little farther out and settle. The dark edge keeps them readable on lava and snow.
        float ring = 1.05 + 0.40 * crown;
        vec2 q = vec2(r * cos(quarter) - (ring + 0.23 + 0.16 * turn - 0.07 * beat + 0.14 * (1.0 - aim)), r * sin(quarter));
        float arm = ally ? 0.10 - q.x - abs(q.y) * 0.62 : q.x - abs(q.y) * 0.62;
        float hook = smoothstep(-0.02, 0.01, arm) * smoothstep(0.21, 0.17, arm) * smoothstep(0.43, 0.38, abs(q.y));
        float edge = smoothstep(-0.10, -0.06, arm) * smoothstep(0.29, 0.24, arm) * smoothstep(0.51, 0.44, abs(q.y));
        float off = abs(r - ring), halo = smoothstep(max(0.035, px), max(0.035, px) * 0.25, off) * 0.75 + exp(-off / 0.12) * 0.3;
        float lit = aim * aiming, solid = min(lit, 1.0);
        sum.rgb = sum.rgb * (1.0 - edge * solid) + (mix(tone, pale, 0.22 + 0.33 * beat) * hook * 1.1 + tone * halo) * lit;
        sum.a = max(sum.a, max(edge * 0.92, halo * 0.5) * solid);
    }
    float fade = smoothstep(reach, reach * 0.94, r);
    ALBEDO = max(sum.rgb, vec3(0.0)) * fade;
    ALPHA = clamp(sum.a, 0.0, 0.92) * fade;
}
