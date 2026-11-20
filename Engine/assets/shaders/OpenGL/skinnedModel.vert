#version 410 core
layout(location = 0) in vec3 a_Position;
layout(location = 1) in vec3 a_Normal;
layout(location = 2) in vec2 a_TexCoord;
layout(location = 3) in vec3 a_Tangent;
layout(location = 4) in vec3 a_Bitangent;
layout(location = 5) in int a_EntityID;
#include "frame.glsl"
#include "skinning.glsl"
uniform mat4 u_Model;
uniform mat4 u_NormalMatrix;
uniform int u_EntityID;
out vec3 v_FragPos;
out vec3 v_Normal;
out vec2 v_TexCoord;
out mat3 v_TBN;
flat out int v_EntityID;

void main()
{
    mat4 skin = skinMatrix();
    vec4 world = vec4(a_Position, 1.0) * skin * u_Model;
    mat3 linearSkin = mat3(skin);
    mat3 skinNormal = abs(determinant(linearSkin)) > 1e-10 ? transpose(inverse(linearSkin)) : mat3(1.0);
    vec3 normal = safeNormalize(a_Normal * skinNormal * mat3(u_NormalMatrix), vec3(0, 1, 0));
    vec3 tangent = a_Tangent * linearSkin * mat3(u_Model);
    tangent -= normal * dot(tangent, normal);
    vec3 axis = abs(normal.y) < .9 ? vec3(0, 1, 0) : vec3(1, 0, 0);
    tangent = safeNormalize(tangent, safeNormalize(cross(axis, normal), vec3(1, 0, 0)));
    v_FragPos = world.xyz;
    v_Normal = normal;
    v_TexCoord = a_TexCoord;
    v_TBN = mat3(tangent, cross(normal, tangent), normal);
    v_EntityID = u_EntityID >= 0 ? u_EntityID : a_EntityID;
    gl_Position = world * u_ViewProjection;
}
