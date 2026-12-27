using System.Text.Json.Nodes;
using XSharp.Engine.IO;

namespace XSharp.LevelEditing;

public sealed partial class MapDocument
{
    // Capture only the affected placements. Input order identifies the active
    // pick, while document order controls painting, hit testing and undo.
    private (int[] Indices, ProjectEntity[] Entities) SelectionRows(IReadOnlyCollection<Guid> ids)
    {
        var selected = ids.ToHashSet();
        if (selected.Count == 0 || selected.Count != ids.Count)
            throw new ArgumentException("Select one or more distinct entities.", nameof(ids));
        int[] indices = Enumerable.Range(0, Project.Entities.Count)
            .Where(i => selected.Contains(Project.Entities[i].Id)).ToArray();
        if (indices.Length != selected.Count)
            throw new InvalidOperationException("The selection includes an entity that no longer exists.");
        return (indices, LevelProject.Clone(indices.Select(i => Project.Entities[i]).ToArray()));
    }

    /// <summary>Translate the selection and its world-space volumes in one undo step.</summary>
    public void MoveEntities(IReadOnlyCollection<Guid> ids, int dx, int dy)
    {
        var (indices, before) = SelectionRows(ids);
        if (dx == 0 && dy == 0) return;
        var after = LevelProject.Clone(before);
        var proposed = Project.Entities.ToArray();
        for (int i = 0; i < indices.Length; i++)
        {
            var entity = after[i];
            entity.MoveTo(entity.X + dx, entity.Y + dy);
            proposed[indices[i]] = entity;
        }
        LevelProject.ValidateEntities(proposed, Project.EntityClasses);
        void Apply(ProjectEntity[] snapshot)
        {
            var replacements = LevelProject.Clone(snapshot);
            for (int i = 0; i < indices.Length; i++) Project.Entities[indices[i]] = replacements[i];
        }
        Edit("Move entities", () => Apply(before), () => Apply(after));
    }

    /// <summary>Remove a selection and retain its original positions in the draw order.</summary>
    public void RemoveEntities(IReadOnlyCollection<Guid> ids)
    {
        var (indices, before) = SelectionRows(ids);
        void Remove()
        {
            for (int i = indices.Length - 1; i >= 0; i--) Project.Entities.RemoveAt(indices[i]);
        }
        void Restore()
        {
            var restored = LevelProject.Clone(before);
            for (int i = 0; i < indices.Length; i++) Project.Entities.Insert(indices[i], restored[i]);
        }
        Edit("Delete entities", Restore, Remove);
    }

    /// <summary>Place the last pick at (x, y) and return the new IDs in the original pick order.</summary>
    public Guid[] DuplicateEntities(IReadOnlyList<Guid> ids, double x, double y) =>
        DuplicateEntities(ids, x, y, null);

    /// <summary>Use the editor's class bindings to identify entity-valued properties and input parameters.</summary>
    public Guid[] DuplicateEntities(IReadOnlyList<Guid> ids, double x, double y,
        Func<ProjectEntity, EntityClassSchema?>? schemaFor)
    {
        var (indices, copies) = SelectionRows(ids);
        var anchor = copies.Single(e => e.Id == ids[^1]);
        double originX = anchor.X, originY = anchor.Y;
        var keys = copies.ToDictionary(e => e.Id, _ => Guid.NewGuid());
        var result = ids.Select(id => keys[id]).ToArray();
        var schemas = new Dictionary<Guid, EntityClassSchema?>();
        EntityClassSchema? Schema(ProjectEntity source)
        {
            if (!schemas.TryGetValue(source.Id, out var schema))
                schemas[source.Id] = schema = schemaFor?.Invoke(source);
            return schema;
        }
        var index = new ProjectOutputIndex(Project, e => Schema(e)?.Type);
        for (int i = 0; i < copies.Length; i++)
        {
            var copy = copies[i];
            copy.MoveTo(x + (copy.X - originX), y + (copy.Y - originY));
            // Resolve !self and explicit output targets against the original placements.
            RebindSelectionLinks(Project.Entities[indices[i]], copy, keys, index, Schema);
            copy.Id = keys[copy.Id];
        }
        LevelProject.ValidateEntities([.. Project.Entities, .. copies], Project.EntityClasses);
        int start = Project.Entities.Count;
        void Add() => Project.Entities.InsertRange(start, LevelProject.Clone(copies));
        void Remove() => Project.Entities.RemoveRange(start, copies.Length);
        Edit("Duplicate entities", Remove, Add);
        return result;
    }

    private static void RebindSelectionLinks(ProjectEntity source, ProjectEntity copy, IReadOnlyDictionary<Guid, Guid> keys,
        ProjectOutputIndex index, Func<ProjectEntity, EntityClassSchema?> schemaFor)
    {
        // Rewrite explicit, internal GUID references only. Names and patterns can
        // intentionally address many placements. Opaque adapter data stays intact.
        string? Remap(string? selector)
        {
            if (string.IsNullOrEmpty(selector)) return null;
            bool prefixed = selector.StartsWith('@');
            var value = prefixed ? selector.AsSpan(1) : selector.AsSpan();
            if (!Guid.TryParse(value, out var id) || !keys.TryGetValue(id, out var replacement)) return null;
            return (prefixed ? "@" : "") + replacement.ToString(value.Length == 32 ? "N" : "D");
        }
        void RebindProperty(string name, string? alias)
        {
            // Inherited links need a local override on the copy. Preserve the
            // source spelling so that the runtime merge replaces the same key.
            var value = index.Property(copy, name, alias);
            if (value is JsonValue node && node.TryGetValue<string>(out var text) && Remap(text) is { } replacement)
                copy.Properties[EntityRenamePlan.KeyOf(node, name)] = replacement;
        }
        RebindProperty("Parent", "parentname");
        if (schemaFor(source) is { } schema)
            foreach (var field in EntityRenamePlan.ReferenceFields(schema, includeNamePatterns: false))
                RebindProperty(field.Name, field.Alias);
        foreach (var output in copy.Outputs)
        {
            // Mixed broadcasts can also deliver the parameter as ordinary text.
            if (Remap(output.Parameter) is { } parameter &&
                (string.Equals(output.Input, "SetParent", StringComparison.OrdinalIgnoreCase) ||
                 EntityRenamePlan.InspectInput(index.ResolveConnection(source, output).Matches, output.Input, false, schemaFor)
                     is { Entity: true, Other: false }))
                output.Parameter = parameter;
            if (Remap(output.Target) is { } target) output.Target = target;
            output.Id = Guid.NewGuid();
        }
    }
}
