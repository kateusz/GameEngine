namespace SceneComponents.Animation;

internal enum AnimatorCommandKind { SetFloat, SetInt, SetBool, SetTrigger, ResetTrigger, Play, Pause, Resume, Stop, Seek, PlayClip, CrossFadeClip, UseController, TransitionToState }
internal readonly record struct AnimatorCommand(AnimatorCommandKind Kind, string? Name = null, double Value = 0, bool Flag = false);
