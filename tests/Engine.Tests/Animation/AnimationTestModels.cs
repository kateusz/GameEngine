using System.Numerics;
using Engine.Animation.Assets;

namespace Engine.Tests.Animation;

internal static class AnimationTestModels
{
    public static AnimatedModelData TwoSkins() => new(
        [new("root", -1, Matrix4x4.CreateTranslation(10, 0, 0)),
         new("helper", 0, Matrix4x4.CreateTranslation(0, 2, 0)),
         new("joint", 1, Matrix4x4.CreateTranslation(0, 1, 0)),
         new("meshA", 0, Matrix4x4.CreateTranslation(2, 0, 0)),
         new("meshB", 0, Matrix4x4.CreateTranslation(-2, 0, 0))],
        [new(0, 3, 0), new(1, 4, 1)],
        [new(0, 3, [2], [Matrix4x4.CreateTranslation(2, -3, 0)]),
         new(1, 4, [2], [Matrix4x4.CreateTranslation(-2, -3, 0)])],
        [new("move", "move", 1, [new(2, [new(0, new Vector3(0, 1, 0)), new(1, new Vector3(1, 1, 0))])])]);

    public static Matrix4x4[] BindGlobals(AnimatedModelData model)
    {
        var globals = new Matrix4x4[model.Nodes.Length];
        for (var i = 0; i < globals.Length; ++i)
            globals[i] = model.Nodes[i].BindTransform * (model.Nodes[i].ParentIndex < 0 ? Matrix4x4.Identity : globals[model.Nodes[i].ParentIndex]);
        return globals;
    }
}
