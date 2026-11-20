layout(location = 6) in ivec4 a_Joints;
layout(location = 7) in vec4 a_Weights;
layout(std140, row_major) uniform Skin { mat4 u_Joints[256]; };
uniform mat4 u_RigidMeshToModel;

mat4 skinMatrix()
{
    float total = dot(a_Weights, vec4(1.0));
    if (total <= 0.0) return u_RigidMeshToModel;
    vec4 weights = a_Weights / total;
    return u_Joints[a_Joints.x] * weights.x + u_Joints[a_Joints.y] * weights.y
         + u_Joints[a_Joints.z] * weights.z + u_Joints[a_Joints.w] * weights.w;
}

vec3 safeNormalize(vec3 value, vec3 fallback)
{
    float lengthSquared = dot(value, value);
    return lengthSquared > 1e-12 && !any(isnan(value)) && !any(isinf(value))
        ? value * inversesqrt(lengthSquared) : fallback;
}
