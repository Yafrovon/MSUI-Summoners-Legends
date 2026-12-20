shader_type canvas_item;
render_mode blend_add, unshaded;
// The border of the skill in use. Two lights chase each other round the button's edge, each a white-gold head
// with a long tail in the caster's colour and a few sparks shed behind it. The rim swells and the glow
// outside it brightens as a light passes. Nothing is drawn over the face of the button. It arrives with a
// short flash that settles inward.
uniform vec2 size = vec2(283.0, 119.0);
uniform float inset = 16.0;
uniform float radius = 9.0;
uniform vec3 tint : source_color = vec3(1.0, 0.8, 0.35);
uniform float intro = 1.0;

float box(vec2 p, vec2 b, float r) {
    vec2 q = abs(p) - b + r;
    return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - r;
}
// Distance round the rounded border as a fraction, clockwise from the left end of the top edge. Corners are
// measured by angle, so the value is continuous everywhere outside the box as well as on it.
float along(vec2 p, vec2 b, float r) {
    vec2 c = b - r;
    float arc = r * 1.5707963;
    float total = 4.0 * (c.x + c.y) + 4.0 * arc;
    float s;
    if (abs(p.x) <= c.x) s = p.y < 0.0 ? p.x + c.x : 2.0 * c.x + 2.0 * c.y + 2.0 * arc + c.x - p.x;
    else if (abs(p.y) <= c.y) s = p.x > 0.0 ? 2.0 * c.x + arc + p.y + c.y : 4.0 * c.x + 2.0 * c.y + 3.0 * arc + c.y - p.y;
    else if (p.x > 0.0 && p.y < 0.0) s = 2.0 * c.x + r * atan(p.x - c.x, -(p.y + c.y));
    else if (p.x > 0.0) s = 2.0 * c.x + arc + 2.0 * c.y + r * atan(p.y - c.y, p.x - c.x);
    else if (p.y > 0.0) s = 4.0 * c.x + 2.0 * c.y + 2.0 * arc + r * atan(-(p.x + c.x), p.y - c.y);
    else s = 4.0 * c.x + 4.0 * c.y + 3.0 * arc + r * atan(-(p.y + c.y), -(p.x + c.x));
    return s / total;
}
float hash(vec2 v) { return fract(sin(dot(v, vec2(127.1, 311.7))) * 43758.5453); }
// One light: x is how far behind the head a point is, as a fraction of the border. Returns its long tail and
// its head, which has a short soft lead in front so it never ends in a hard edge.
vec2 comet(float behind) {
    float ahead = 1.0 - behind;
    return vec2(exp(-behind * 5.0) + 0.6 * exp(-ahead * 70.0), exp(-behind * 38.0) + exp(-ahead * 120.0));
}
void fragment() {
    vec2 p = (UV - 0.5) * size;
    vec2 b = size * 0.5 - inset;
    float grow = (1.0 - intro) * 8.0;
    float d = box(p, b + grow, radius + grow);
    float t = along(p, b, radius);
    float turn = TIME * 0.38;
    vec2 one = comet(fract(turn - t)), two = comet(fract(turn + 0.5 - t));
    float tail = min(one.x + two.x, 1.3), head = min(one.y + two.y, 1.0);
    float width = 1.2 + 1.3 * tail + 1.5 * head;
    float rim = smoothstep(width, 0.0, abs(d)) * (0.36 + 0.6 * tail + 0.9 * head);
    float outside = step(0.0, d) * exp(-d / (2.4 + 5.0 * tail + 3.5 * head)) * (0.06 + 0.4 * tail + 0.5 * head);
    float inside = step(d, 0.0) * exp(d / 2.4) * (0.05 + 0.14 * tail);
    // Sparks: small round motes shed just outside the rim where a tail is passing. Each lives a fraction of a
    // second and drifts outward as it fades.
    float length_px = 4.0 * (b.x + b.y - 2.0 * radius) + 6.2831853 * radius;
    float run = t * length_px;
    float slot = floor(run / 11.0);
    float beat = TIME * 3.2 + hash(vec2(slot, 3.0));
    float life = fract(beat);
    vec2 seed = vec2(slot, floor(beat));
    vec2 away = vec2(run - (slot + 0.25 + 0.5 * hash(seed)) * 11.0, d - 2.5 - 7.0 * life - 3.0 * hash(seed + 5.0));
    float spark = step(0.55, hash(seed + 11.0)) * smoothstep(1.9, 0.2, length(away)) * (1.0 - life) * tail;
    vec3 hot = mix(tint, vec3(1.0, 0.95, 0.8), clamp(head + 0.12 * tail, 0.0, 1.0));
    float flash = (1.0 - intro) * (1.0 - intro);
    vec3 colour = hot * (rim + outside + inside) + mix(tint, vec3(1.0), 0.6) * spark
        + vec3(1.0, 0.95, 0.82) * flash * (smoothstep(3.0, 0.0, abs(d)) * 1.3 + exp(-abs(d) / 7.0) * 0.55);
    COLOR = vec4(colour * clamp(intro * 2.0, 0.0, 1.0), 1.0);
}
