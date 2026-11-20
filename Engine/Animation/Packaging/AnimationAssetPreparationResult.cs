namespace Engine.Animation.Packaging;

public sealed record AnimationAssetPreparationResult(bool Success,IReadOnlyList<string> Errors,int ControllersValidated);
