using XSharp.Engine.IO;

namespace XSharp.LevelEditing;

public enum DiagnosticSeverity { Info, Warning, Error }
public sealed record ProjectDiagnostic(DiagnosticSeverity Severity, string Source, string Message, Guid? EntityId = null);

/// <summary>Read-only editing diagnostics. Invalid authored values remain in the document for repair.</summary>
public static class ProjectDiagnostics
{
    public static bool Recoverable(Exception error) => error is IOException or UnauthorizedAccessException or InvalidDataException or System.Text.Json.JsonException or ArgumentException or InvalidOperationException or KeyNotFoundException or FormatException or OverflowException;
    public static IReadOnlyList<ProjectDiagnostic> Inspect(MapDocument document)
    {
        var result = new List<ProjectDiagnostic>();
        foreach (var entity in document.Project.Entities.Where(e => e.ClassName == "trigger_change_dynamic_property"))
            if (entity.Properties["prop"]?.ToString() is { } property && property != property.Trim())
                result.Add(new(DiagnosticSeverity.Warning, entity.ClassName, "Whitespace in dynamic property name is ignored at runtime: '" + property + "'.", entity.Id));
        try
        {
            var entries = ProjectCompiler.Compile(document.Project, document.Assets, validateForRuntime: false);
            using var stream = new MemoryStream(); ProjectCompiler.WriteArchive(entries, stream); stream.Position = 0;
            var package = LevelPackage.Read(stream);
            foreach (var error in package.InspectEntities()) result.Add(new(DiagnosticSeverity.Error, error.ClassName, error.Message, error.EntityId));
            if (result.All(d => d.Severity != DiagnosticSeverity.Error))
                try { package.ValidateForRuntime(); }
                catch (Exception error) when (Recoverable(error)) { result.Add(new(DiagnosticSeverity.Error, "Runtime validation", error.Message)); }
        }
        catch (Exception error) when (Recoverable(error)) { result.Add(new(DiagnosticSeverity.Error, "Runtime validation", error.Message)); }
        // Missing or malformed animation pairs can stop package loading before InspectEntities runs.
        var reported = result.Where(d => d.Severity == DiagnosticSeverity.Error && d.EntityId.HasValue)
            .Select(d => d.EntityId).ToHashSet();
        result.AddRange(SpriteAnimationLibrary.Inspect(document.Project, document.Assets).Where(d => !reported.Contains(d.EntityId)));
        return result.Distinct().ToArray();
    }
}
