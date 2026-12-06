#version 330 core
layout(location = 0) in vec3 aPosition;
uniform mat4 uViewProj;
uniform vec3 uCameraPos;
uniform float uExtent;
out vec3 vWorldPos;
void main()
{
    vec3 world = vec3(uCameraPos.x + aPosition.x * uExtent, 0.0,
                      uCameraPos.z + aPosition.z * uExtent);
    vWorldPos = world;
    gl_Position = uViewProj * vec4(world, 1.0);
}