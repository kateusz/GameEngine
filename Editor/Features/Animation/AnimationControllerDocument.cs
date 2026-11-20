using System.Text.Json;
using Engine.Animation.Assets;
using Engine.Animation.Controllers;

namespace Editor.Features.Animation;

internal sealed class AnimationControllerDocument
{
    private static readonly JsonSerializerOptions CompareOptions=new() { IncludeFields=true };
    private readonly AnimationDocumentHistory _history=new();
    private string _saved;
    public AnimationControllerDefinition Definition { get; private set; }
    public string Path { get; }
    public long Revision { get; private set; }
    public bool IsDirty => Fingerprint(Definition)!=_saved;
    private AnimatedModelData? _validationModel;
    private string? _validatedPath;
    public AnimatedModelData? ValidationModel
    {
        get => _validationModel;
        set { _validationModel=value; _validatedPath=value is null?null:Definition.ModelPath; }
    }
    public IReadOnlyList<string> ValidationErrors => AnimationControllerValidator.Validate(Definition,ValidationModel);
    public Dictionary<Guid,double> PreviewValues { get; }=[];

    public AnimationControllerDocument(AnimationControllerDefinition definition,string path,bool isNew=false)
    {
        Definition=AnimationControllerSerializer.Clone(definition); Path=path;
        _saved=isNew ? "" : Fingerprint(Definition);
    }
    public bool Apply(AnimationGraphEdit edit)
    {
        var draft=edit.Update(AnimationControllerSerializer.Clone(Definition));
        if(Fingerprint(draft)==Fingerprint(Definition))return false;
        _history.Push(Definition); Definition=draft; Revision++; return true;
    }
    public bool Undo()
    {
        var previous=_history.Undo(Definition); if(previous is null)return false;
        Definition=previous; Revision++; return true;
    }
    public bool Redo()
    {
        var next=_history.Redo(Definition); if(next is null)return false;
        Definition=next; Revision++; return true;
    }
    public bool TrySave(out string? error)
    {
        if(ValidationModel is null || _validatedPath!=Definition.ModelPath)
        { error="Przed zapisem wczytaj i zweryfikuj bieżący model kontrolera."; return false; }
        var errors=ValidationErrors;
        if(errors.Count>0) { error=string.Join("\n",errors); return false; }
        if(!AnimationControllerSerializer.TrySave(Path,Definition,out error))return false;
        _saved=Fingerprint(Definition); return true;
    }
    private static string Fingerprint(AnimationControllerDefinition value) => JsonSerializer.Serialize(value,CompareOptions);
}
