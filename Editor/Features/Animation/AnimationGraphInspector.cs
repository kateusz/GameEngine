using Engine.Animation.Controllers;
using ImGuiNET;

namespace Editor.Features.Animation;

internal sealed class AnimationGraphInspector
{
    public void Draw(AnimationGraphPanel panel)
    {
        var document=panel.Document!; var definition=document.Definition;
        if(definition.States.FirstOrDefault(s => s.Id==panel.SelectedStateId) is { } state)
        {
            ImGui.SeparatorText("Stan"); var name=state.Name;
            if(ImGui.InputText("Nazwa",ref name,128,ImGuiInputTextFlags.EnterReturnsTrue))document.Apply(AnimationGraphEdit.SetState(state with { Name=name }));
            var clip=state.ClipId;
            if(ImGui.BeginCombo("Klip",clip))
            {
                if(panel.ModelData is { } model)foreach(var item in model.Clips)
                    if(ImGui.Selectable(item.Name,item.Id==clip))document.Apply(AnimationGraphEdit.SetState(state with { ClipId=item.Id }));
                ImGui.EndCombo();
            }
            if(ImGui.InputText("ID klipu",ref clip,256,ImGuiInputTextFlags.EnterReturnsTrue))document.Apply(AnimationGraphEdit.SetState(state with { ClipId=clip }));
            var loop=state.Loop; if(ImGui.Checkbox("Pętla",ref loop))document.Apply(AnimationGraphEdit.SetState(state with { Loop=loop }));
            var speed=state.Speed; if(ImGui.DragFloat("Tempo",ref speed,.01f,0,10))document.Apply(AnimationGraphEdit.SetState(state with { Speed=speed }));
            if(ImGui.Button("Ustaw jako wejście"))document.Apply(AnimationGraphEdit.SetEntry(state.Id));
            if(ImGui.Button("Usuń stan"))panel.DeleteSelection();
        }
        else if(definition.Transitions.FirstOrDefault(t => t.Id==panel.SelectedTransitionId) is { } edge)
        {
            ImGui.SeparatorText("Przejście");
            ImGui.TextWrapped($"{definition.States.FirstOrDefault(s=>s.Id==edge.SourceStateId)?.Name} → {definition.States.FirstOrDefault(s=>s.Id==edge.TargetStateId)?.Name}");
            var duration=edge.DurationSeconds; if(ImGui.DragFloat("Mieszanie (s)",ref duration,.01f,0,10))document.Apply(AnimationGraphEdit.SetTransition(edge with { DurationSeconds=duration }));
            var wait=edge.WaitForEnd; if(ImGui.Checkbox("Czekaj na koniec",ref wait))document.Apply(AnimationGraphEdit.SetTransition(edge with { WaitForEnd=wait }));
            var priority=edge.Priority; if(ImGui.InputInt("Priorytet",ref priority))document.Apply(AnimationGraphEdit.SetTransition(edge with { Priority=priority }));
            var order=edge.Order; if(ImGui.InputInt("Kolejność",ref order))document.Apply(AnimationGraphEdit.SetTransition(edge with { Order=order }));
            ImGui.SeparatorText("Warunki (wszystkie / AND)");
            for(var i=0;i<edge.Conditions.Count;i++)
            {
                var index=i; var condition=edge.Conditions[i]; var parameter=definition.Parameters.FirstOrDefault(p=>p.Id==condition.ParameterId);
                ImGui.PushID(i);
                void Set(AnimationCondition updated)
                { var conditions=edge.Conditions.ToList(); conditions[index]=updated; document.Apply(AnimationGraphEdit.SetTransition(edge with { Conditions=conditions })); }
                if(ImGui.BeginCombo("Parametr",parameter?.Name ?? "Brak parametru"))
                {
                    foreach(var p in definition.Parameters)if(ImGui.Selectable(p.Name,p.Id==condition.ParameterId))Set(condition with { ParameterId=p.Id,Comparison=p.Type is AnimationParameterType.Bool or AnimationParameterType.Trigger?AnimationComparison.IsSet:AnimationComparison.Greater });
                    ImGui.EndCombo();
                }
                var comparisons=parameter?.Type is AnimationParameterType.Bool or AnimationParameterType.Trigger
                    ? new[]{AnimationComparison.IsSet,AnimationComparison.IsNotSet}
                    : new[]{AnimationComparison.Greater,AnimationComparison.GreaterOrEqual,AnimationComparison.Less,AnimationComparison.LessOrEqual,AnimationComparison.Equal,AnimationComparison.NotEqual};
                var labels=new Dictionary<AnimationComparison,string> { [AnimationComparison.Greater]=">",[AnimationComparison.GreaterOrEqual]=">=",[AnimationComparison.Less]="<",[AnimationComparison.LessOrEqual]="<=",[AnimationComparison.Equal]="==",[AnimationComparison.NotEqual]="!=",[AnimationComparison.IsSet]="Ustawiony / true",[AnimationComparison.IsNotSet]="Nieustawiony / false" };
                if(ImGui.BeginCombo("Porównanie",labels[condition.Comparison]))
                { foreach(var comparison in comparisons)if(ImGui.Selectable(labels[comparison],comparison==condition.Comparison))Set(condition with { Comparison=comparison }); ImGui.EndCombo(); }
                if(parameter?.Type==AnimationParameterType.Int)
                { var value=(int)condition.Value; if(ImGui.InputInt("Próg",ref value))Set(condition with { Value=value }); }
                else if(parameter?.Type==AnimationParameterType.Float)
                { var value=(float)condition.Value; if(ImGui.InputFloat("Próg",ref value))Set(condition with { Value=value }); }
                if(ImGui.SmallButton("Usuń warunek")) { var conditions=edge.Conditions.ToList(); conditions.RemoveAt(index); document.Apply(AnimationGraphEdit.SetTransition(edge with { Conditions=conditions })); }
                ImGui.Separator(); ImGui.PopID();
            }
            if(ImGui.Button("+ Warunek") && definition.Parameters.FirstOrDefault() is { } first)
            { var conditions=edge.Conditions.ToList(); conditions.Add(new(first.Id,first.Type is AnimationParameterType.Bool or AnimationParameterType.Trigger?AnimationComparison.IsSet:AnimationComparison.Greater)); document.Apply(AnimationGraphEdit.SetTransition(edge with { Conditions=conditions })); }
            if(ImGui.Button("Usuń przejście"))panel.DeleteSelection();
        }
        else ImGui.TextWrapped("Wybierz stan lub strzałkę. Przeciągnij klip na graf. Połącz prawy port stanu z lewym portem drugiego stanu. Środkowy przycisk przesuwa graf, kółko zmienia skalę.");
    }
}
