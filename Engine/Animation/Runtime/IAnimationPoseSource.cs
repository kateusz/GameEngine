using ECS;

namespace Engine.Animation.Runtime;

public interface IAnimationPoseSource
{
    bool TryGetPose(Context context, int entityId, out AnimationPoseSnapshot? pose);
}
