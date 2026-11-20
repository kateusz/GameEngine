using System.Numerics;
using Engine.Animation.Assets;

namespace Engine.Animation.Runtime;

public sealed class AnimationPose
{
    private readonly AnimatedModelData _model;
    private readonly LocalPose[] _locals;
    private readonly Matrix4x4[] _globals;
    private readonly Matrix4x4[] _nextGlobals;
    private readonly Matrix4x4[] _palettes;
    public ReadOnlyMemory<LocalPose> LocalPoses => _locals;
    public ReadOnlyMemory<Matrix4x4> Globals => _globals;
    public long Revision { get; private set; }

    public AnimationPose(AnimatedModelData model)
    {
        _model = model;
        _locals = new LocalPose[model.Nodes.Length]; _globals = new Matrix4x4[_locals.Length]; _nextGlobals = new Matrix4x4[_locals.Length];
        _palettes = new Matrix4x4[model.Skins.Sum(s => s.JointNodeIndices.Length)];
        AnimationSampler.Bind(model, _locals);
        Update(_locals);
    }

    public ReadOnlyMemory<Matrix4x4> GetPalette(int skinIndex)
    {
        if ((uint)skinIndex >= _model.Skins.Length) throw new ArgumentOutOfRangeException(nameof(skinIndex));
        var offset = 0;
        for (var i = 0; i < skinIndex; ++i) offset += _model.Skins[i].JointNodeIndices.Length;
        return _palettes.AsMemory(offset, _model.Skins[skinIndex].JointNodeIndices.Length);
    }

    internal void Update(ReadOnlySpan<LocalPose> locals)
    {
        if (locals.Length != _locals.Length) throw new ArgumentException("Pose size does not match model.");
        for (var i = 0; i < locals.Length; ++i)
        {
            var parent = _model.Nodes[i].ParentIndex;
            _nextGlobals[i] = locals[i].ToMatrix() * (parent < 0 ? Matrix4x4.Identity : _nextGlobals[parent]);
            if (!AnimationMatrix.IsFinite(_nextGlobals[i])) throw new ArgumentException("Animation produced a non-finite transform.");
        }
        locals.CopyTo(_locals);
        if (_nextGlobals.AsSpan().SequenceEqual(_globals)) return;
        _nextGlobals.CopyTo(_globals, 0);
        SkinPaletteBuilder.Build(_model, _globals, _palettes);
        Revision++;
    }

    internal void Reset()
    {
        AnimationSampler.Bind(_model, _locals);
        Update(_locals);
    }
}
