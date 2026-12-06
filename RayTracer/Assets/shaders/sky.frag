#version 330 core
in vec3 vDir;
uniform vec3 uColorTop;
uniform vec3 uColorBottom;
out vec4 outColor;
void main()
{
    float y = normalize(vDir).y;
    vec3 c = uColorBottom;
    if (y > -0.01)
        c = mix(uColorBottom, uColorTop, 0.5 * (y + 1.0));
    outColor = vec4(c, 1.0);
}