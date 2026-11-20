#version 410 core
layout(location = 0) in vec3 a_Position;
layout(location = 2) in vec2 a_TexCoord;
#include "skinning.glsl"
uniform mat4 u_ViewProjection;
uniform mat4 u_Model;
out vec3 v_WorldPos;
out vec2 v_TexCoord;
void main()
{
    vec4 world = vec4(a_Position, 1.0) * skinMatrix() * u_Model;
    v_WorldPos = world.xyz;
    v_TexCoord = a_TexCoord;
    gl_Position = world * u_ViewProjection;
}
