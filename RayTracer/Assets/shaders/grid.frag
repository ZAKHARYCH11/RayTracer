#version 330 core
in vec3 vWorldPos;
uniform vec3 uCameraPos;
uniform float uExtent;
uniform vec4 uColor;
out vec4 outColor;
void main()
{
    vec2 coord = vWorldPos.xz;
    vec2 d = fwidth(coord);
    vec2 g = abs(fract(coord - 0.5) - 0.5) / d;
    float line = 1.0 - min(min(g.x, g.y), 1.0);

    float dist = length(vWorldPos.xz - uCameraPos.xz);
    float fade = 1.0 - smoothstep(0.5 * uExtent, uExtent, dist);
    fade *= smoothstep(0.1, 6.0, 1.0 / max(d.x, d.y));

    float alpha = line * fade * uColor.a;
    if (alpha < 0.01) discard;
    outColor = vec4(uColor.rgb, alpha);
}