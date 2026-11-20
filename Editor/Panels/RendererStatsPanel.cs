using System.Numerics;
using System.Text;
using Engine.Renderer;
using Engine.Renderer.Pipeline;
using Engine.Scene;
using ImGuiNET;

namespace Editor.Panels;

public class RendererStatsPanel(ISceneContext sceneContext, IGraphics2D graphics2D, IGraphics3D graphics3D)
{
    public bool IsVisible { get; set; } = true;

    public void Draw(string hoveredEntityName, Vector3 cameraPosition, Vector3 focalPoint, float cameraRotation, Action? renderPerformanceMonitor)
    {
        if (!IsVisible)
            return;

        var isVisible = IsVisible;
        ImGui.Begin("Stats", ref isVisible);
        IsVisible = isVisible;
        
        ImGui.Text($"Hovered Entity: {hoveredEntityName}");
        
        renderPerformanceMonitor?.Invoke();
        
        ImGui.Separator();
        
        ImGui.Text("Editor Camera");
        ImGui.Text($"Position: ({cameraPosition.X:F2}, {cameraPosition.Y:F2}, {cameraPosition.Z:F2})");
        ImGui.Text($"Focal: ({focalPoint.X:F2}, {focalPoint.Y:F2}, {focalPoint.Z:F2})");
        ImGui.Text($"Rotation: {cameraRotation:F1}°");

        ImGui.Separator();

        var dimension = sceneContext.ActiveScene?.Dimension ?? SceneDimension.TwoD;
        if (dimension == SceneDimension.TwoD)
        {
            var stats2D = graphics2D.GetStats();
            DrawCopyableSectionHeader("Renderer2D Stats", FormatRenderer2DStats(stats2D), "renderer2d");
            ImGui.Indent();
            ImGui.Text($"Quad Draw Calls: {stats2D.DrawCalls}");
            ImGui.Text($"Line Draw Calls: {stats2D.LineDrawCalls}");
            ImGui.Text($"Quads: {stats2D.QuadCount}");
            ImGui.Text($"Line Vertices: {stats2D.LineVertexCount}");
            ImGui.Text($"Vertices: {stats2D.GetTotalVertexCount()}");
            ImGui.Text($"Batch Count: {stats2D.BatchCount}");
            ImGui.Text($"Texture Binds: {stats2D.TextureBinds}");
            ImGui.Text($"Upload: {stats2D.UploadBytes / 1024.0:F1} KB");
            ImGui.Text($"CPU Flush: {stats2D.FlushMs:F3} ms");
            ImGui.Text($"GPU Quad Pass: {stats2D.GpuQuadPassMs:F3} ms");
            ImGui.Unindent();
        }
        else
        {
            DrawRenderer3DStats(graphics3D.GetStats());
        }
        
        ImGui.End();
    }

    private static void DrawRenderer3DStats(Statistics stats)
    {
        DrawCopyableSectionHeader("Renderer3D Stats", FormatRenderer3DStats(stats), "renderer3d");
        ImGui.Indent();

        ImGui.Text($"Draw Calls: {stats.DrawCalls}");
        ImGui.Text($"  Color / Dir Shadow / Point Shadow: {stats.ColorDrawCalls} / {stats.DirectionalShadowDrawCalls} / {stats.PointShadowDrawCalls}");
        ImGui.Text($"Cubes: {stats.CubeDraws}");
        ImGui.Text($"Mesh Draws: {stats.MeshDraws} (instanced: {stats.InstancedDraws})");
        ImGui.Text($"Instances: {stats.Instances}");
        ImGui.Text($"Vertices: {stats.Vertices}");
        ImGui.Text($"Triangles: {stats.Triangles}");

        ImGui.Separator();
        ImGui.Text($"Renderers: {stats.Renderers}");
        ImGui.Text($"Frustum Culled: {stats.FrustumCulled}");
        ImGui.Text($"Zone Culled: {stats.ZoneCulled}");
        ImGui.Text($"Shadow Caster Culled: {stats.ShadowCasterCulled}");
        ImGui.Text($"Material Batches: single {stats.SingleMaterialDraws} / multi {stats.MultiMaterialDraws}");
        ImGui.Text($"Max Batch Instances: {stats.MaxBatchInstances}");
        ImGui.Text($"Merged Groups: {stats.MergedGroups} (vertices {stats.MergedVertices}, rebuilds {stats.MergedRebuilds})");

        ImGui.Separator();
        ImGui.Text($"Directional Shadow: {(stats.DirectionalShadow ? "on" : "off")}");
        ImGui.Text($"Point Lights: {stats.PointLights} (shadow: {stats.PointShadowLights}, cache hits: {stats.PointShadowCacheHits})");
        ImGui.Text($"CPU Prepare: {stats.PrepareCpuMs:F2} ms");
        ImGui.Text($"CPU Scene: {stats.SceneCpuMs:F2} ms");
        ImGui.Text($"CPU Color: {stats.ColorCpuMs:F2} ms");
        ImGui.Text($"  Collect / Mesh Flush / Merge Flush: {stats.ColorCollectCpuMs:F2} / {stats.ColorMeshFlushCpuMs:F2} / {stats.ColorMergeFlushCpuMs:F2} ms");
        ImGui.Text($"CPU Shadows: {stats.ShadowCpuMs:F2} ms");
        ImGui.Text($"Scene Allocations: {stats.SceneAllocatedBytes / 1024.0:F1} KB");
        ImGui.Text($"Merge Rebuilds: {stats.MergedRebuilds}");

        ImGui.Unindent();
    }

    private static void DrawCopyableSectionHeader(string title, string clipboardText, string id)
    {
        ImGui.Text(title);
        ImGui.SameLine();
        if (ImGui.SmallButton($"Copy##{id}"))
            ImGui.SetClipboardText(clipboardText);
    }

    private static string FormatRenderer2DStats(Graphics2DStats stats)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Renderer2D Stats");
        sb.AppendLine($"Quad Draw Calls: {stats.DrawCalls}");
        sb.AppendLine($"Line Draw Calls: {stats.LineDrawCalls}");
        sb.AppendLine($"Quads: {stats.QuadCount}");
        sb.AppendLine($"Line Vertices: {stats.LineVertexCount}");
        sb.AppendLine($"Vertices: {stats.GetTotalVertexCount()}");
        sb.AppendLine($"Batch Count: {stats.BatchCount}");
        sb.AppendLine($"Texture Binds: {stats.TextureBinds}");
        sb.AppendLine($"Upload: {stats.UploadBytes / 1024.0:F1} KB");
        sb.AppendLine($"CPU Flush: {stats.FlushMs:F3} ms");
        sb.AppendLine($"GPU Quad Pass: {stats.GpuQuadPassMs:F3} ms");
        return sb.ToString().TrimEnd();
    }

    private static string FormatRenderer3DStats(Statistics stats)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Renderer3D Stats");
        sb.AppendLine($"Draw Calls: {stats.DrawCalls}");
        sb.AppendLine($"  Color / Dir Shadow / Point Shadow: {stats.ColorDrawCalls} / {stats.DirectionalShadowDrawCalls} / {stats.PointShadowDrawCalls}");
        sb.AppendLine($"Cubes: {stats.CubeDraws}");
        sb.AppendLine($"Mesh Draws: {stats.MeshDraws} (instanced: {stats.InstancedDraws})");
        sb.AppendLine($"Instances: {stats.Instances}");
        sb.AppendLine($"Vertices: {stats.Vertices}");
        sb.AppendLine($"Triangles: {stats.Triangles}");
        sb.AppendLine();
        sb.AppendLine($"Renderers: {stats.Renderers}");
        sb.AppendLine($"Frustum Culled: {stats.FrustumCulled}");
        sb.AppendLine($"Zone Culled: {stats.ZoneCulled}");
        sb.AppendLine($"Shadow Caster Culled: {stats.ShadowCasterCulled}");
        sb.AppendLine($"Material Batches: single {stats.SingleMaterialDraws} / multi {stats.MultiMaterialDraws}");
        sb.AppendLine($"Max Batch Instances: {stats.MaxBatchInstances}");
        sb.AppendLine($"Merged Groups: {stats.MergedGroups} (vertices {stats.MergedVertices}, rebuilds {stats.MergedRebuilds})");
        sb.AppendLine();
        sb.AppendLine($"Directional Shadow: {(stats.DirectionalShadow ? "on" : "off")}");
        sb.AppendLine($"Point Lights: {stats.PointLights} (shadow: {stats.PointShadowLights}, cache hits: {stats.PointShadowCacheHits})");
        sb.AppendLine($"CPU Prepare: {stats.PrepareCpuMs:F2} ms");
        sb.AppendLine($"CPU Scene: {stats.SceneCpuMs:F2} ms");
        sb.AppendLine($"CPU Color: {stats.ColorCpuMs:F2} ms");
        sb.AppendLine($"  Collect / Mesh Flush / Merge Flush: {stats.ColorCollectCpuMs:F2} / {stats.ColorMeshFlushCpuMs:F2} / {stats.ColorMergeFlushCpuMs:F2} ms");
        sb.AppendLine($"CPU Shadows: {stats.ShadowCpuMs:F2} ms");
        sb.AppendLine($"Scene Allocations: {stats.SceneAllocatedBytes / 1024.0:F1} KB");
        sb.AppendLine($"Merge Rebuilds: {stats.MergedRebuilds}");
        return sb.ToString().TrimEnd();
    }
}
