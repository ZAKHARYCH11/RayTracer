#version 330 core

in vec2 vTexCoord;

uniform vec4 uColor;
uniform sampler2D uLightmap;
uniform int uUseTexture;

out vec4 outColor;

void main()
{
    outColor = (uUseTexture == 1) ? vec4(texture(uLightmap, vTexCoord).rgb, 1.0) : uColor;
}