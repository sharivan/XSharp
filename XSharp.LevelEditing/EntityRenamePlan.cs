using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.IO;

namespace XSharp.LevelEditing;

public enum EntityReferenceKind { OutputTarget, InputParameter, Parent, Property, MemberList }

public sealed record EntityNameReference(Guid SourceId, string Source, EntityReferenceKind Kind,
    string Member, string Value, Guid? OutputId = null);

/// <summary>Preview a single placement rename. Constructing the plan never edits the project.</summary>
public sealed class EntityRenamePlan
{
    private readonly MapDocument document;
    private readonly ProjectEntity target;
    private readonly ProjectOutputIndex index;
    private readonly Func<ProjectEntity, EntityClassSchema?>? schemaFor;
    private readonly List<EntityNameReference> references = [];
    private readonly HashSet<string> otherSelectors = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> literalNames = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Func<string, bool>> patterns = new(StringComparer.Ordinal);
    private readonly string nameKey;
    private string? conflict;
    private bool checkpointReference;

    public string CurrentName { get; }
    public IReadOnlyList<EntityNameReference> References { get; }
    public int WildcardCount { get; private set; }
    public int UnverifiedParameterCount { get; private set; }

    public EntityRenamePlan(MapDocument document, Guid id, Func<ProjectEntity, EntityClassSchema?>? schemaFor = null)
    {
        this.document = document;
        this.schemaFor = schemaFor;
        var project = document.Project;
        target = project.Entities.Single(e => e.Id == id);
        var schemas = project.Entities.ToDictionary(e => e.Id, e => schemaFor?.Invoke(e));
        index = new ProjectOutputIndex(project, e => schemas[e.Id]?.Type);
        References = references.AsReadOnly();
        CurrentName = index.TargetName(target);
        var name = index.Property(target, "targetname");
        nameKey = KeyOf(name, "targetname");
        if (name != null && (name is not JsonValue text || !text.TryGetValue<string>(out _)) ||
            CurrentName.Length > 0 && !PlainName(CurrentName))
            conflict = "The current name is not a literal target name. Correct it in Properties first.";
        else if (HasAliases(name?.Parent as JsonObject ?? target.Properties, "targetname", null) ||
            CurrentName.Length > 0 && index.Resolve(target, CurrentName, classFallback: false).Matches.Count != 1)
            conflict = "The current name is ambiguous. Give each placement a unique target name in Properties first.";
        if (conflict != null) return;

        var fields = new Dictionary<EntityClassSchema, Field[]>();
        var parameterTypes = new Dictionary<(IReadOnlyList<ProjectEntity>, string, bool), Payload>();
        foreach (var entity in project.Entities)
        {
            ScanField(entity, new("Parent", "parentname", false), EntityReferenceKind.Parent);
            if (schemas[entity.Id] is { } schema)
            {
                if (!fields.TryGetValue(schema, out var keys))
                    fields[schema] = keys = ReferenceFields(schema).ToArray();
                foreach (var key in keys) ScanField(entity, key, EntityReferenceKind.Property);
                if (schema.Type == typeof(BackgroundTransition)) ScanLiteral(entity, nameof(BackgroundTransition.Target));
                if (schema.Type == typeof(CurrentParticles))
                {
                    ScanLiteral(entity, nameof(CurrentParticles.UpperCurrent));
                    ScanLiteral(entity, nameof(CurrentParticles.LowerCurrent));
                }
                if (schema.Type == typeof(CameraGroup)) ScanLiteral(entity, nameof(CameraGroup.Members), list: true);
            }
            foreach (var output in entity.Outputs)
            {
                string member = $"{output.Output} → {output.Input}";
                Track(entity, output.Target, EntityReferenceKind.OutputTarget, member, output.Id);
                if (string.IsNullOrWhiteSpace(output.Parameter)) continue;
                // SetParent is inherited by every entity, including runtime-only recipients.
                if (string.Equals(output.Input, nameof(Entity.SetParent), StringComparison.OrdinalIgnoreCase))
                {
                    Track(entity, output.Parameter, EntityReferenceKind.InputParameter, member, output.Id);
                    continue;
                }

                // Broadcasts can share a large target set. Inspect a given input signature once per set.
                var matches = index.ResolveConnection(entity, output).Matches;
                bool numeric = ushort.TryParse(output.Parameter, out _);
                var key = (matches, output.Input, numeric);
                if (!parameterTypes.TryGetValue(key, out var payload))
                    parameterTypes[key] = payload = InspectInput(matches, output.Input, numeric, e => schemas[e.Id]);
                if (payload.Entity)
                {
                    bool exact = Track(entity, output.Parameter, EntityReferenceKind.InputParameter, member, output.Id);
                    if (exact && payload.Other) conflict = $"Input '{output.Input}' has recipients with incompatible parameter types.";
                    if (exact && payload.Checkpoint) checkpointReference = true;
                }
                else if (output.Parameter.Equals(CurrentName, StringComparison.OrdinalIgnoreCase))
                    UnverifiedParameterCount++;
            }
        }
    }

    internal readonly record struct Payload(bool Entity, bool Other, bool Checkpoint);

    internal static Payload InspectInput(IReadOnlyList<ProjectEntity> targets, string inputName, bool numeric,
        Func<ProjectEntity, EntityClassSchema?> schemaFor)
    {
        bool typed = false, other = false, checkpoint = false;
        foreach (var receiver in targets)
        {
            var input = schemaFor(receiver)?.Inputs.FirstOrDefault(i =>
                i.Name.Equals(inputName, StringComparison.OrdinalIgnoreCase)).Method;
            var parameters = input?.GetParameters() ?? [];
            var values = parameters.Where(p => p.ParameterType != typeof(EntityIOContext)).ToArray();
            var type = parameters.Length <= 2 && values.Length == 1 ? values[0].ParameterType : null;
            if (type == null || !typeof(Entity).IsAssignableFrom(type) || type == typeof(Checkpoint) && numeric)
                other = true;
            else
            {
                typed = true;
                checkpoint |= type == typeof(Checkpoint);
            }
            if (typed && other) break;
        }
        return new(typed, other, checkpoint);
    }

    internal readonly record struct Field(string Name, string? Alias, bool Checkpoint);

    internal static IEnumerable<Field> ReferenceFields(EntityClassSchema schema, bool includeNamePatterns = true)
    {
        foreach (var property in schema.Properties)
        {
            if (property.Name == nameof(Entity.Parent)) continue;
            // Only the engine's declared entity fields and these string selectors are links.
            bool selector = schema.Type == typeof(TriggerTeleport) && property.Name is "Target" or "Landmark" ||
                (typeof(EntryTrigger).IsAssignableFrom(schema.Type) || includeNamePatterns && schema.Type == typeof(FilterActivatorName)) &&
                    property.Name == "FilterName" ||
                schema.Type == typeof(FilterMulti) && property.Name is "Filter01" or "Filter02" or "Filter03" or "Filter04" or "Filter05";
            if (!selector && !typeof(Entity).IsAssignableFrom(property.PropertyType)) continue;
            var metadata = property.GetCustomAttribute<PropertyAttribute>();
            yield return new(metadata?.Name ?? property.Name, metadata?.Alias, property.PropertyType == typeof(Checkpoint));
        }
    }

    // Use the actual spelling of an inherited key for the placement override. Shared
    // defaults and opaque adapter data must survive rename and undo unchanged.
    internal static string KeyOf(JsonNode? node, string fallback) => node?.Parent is JsonObject owner
        ? owner.First(pair => ReferenceEquals(pair.Value, node)).Key : fallback;

    private static bool HasAliases(JsonObject values, string name, string? alias, string? referenced = null)
    {
        int count = 0;
        bool relevant = referenced == null;
        foreach (var pair in values)
        {
            if (!pair.Key.Equals(name, StringComparison.OrdinalIgnoreCase) &&
                !pair.Key.Equals(alias, StringComparison.OrdinalIgnoreCase)) continue;
            count++;
            if (pair.Value is JsonValue value && value.ToString().Equals(referenced, StringComparison.OrdinalIgnoreCase))
                relevant = true;
        }
        return count > 1 && relevant;
    }

    private void ScanField(ProjectEntity owner, Field field, EntityReferenceKind kind)
    {
        var node = index.Property(owner, field.Name, field.Alias);
        if (HasAliases(node?.Parent as JsonObject ?? owner.Properties, field.Name, field.Alias, CurrentName))
        {
            conflict = $"Multiple keys specify '{field.Name}' on {owner.ClassName}. Resolve the ambiguity first.";
            return;
        }
        if (node is not JsonValue value) return;
        string selector = value.ToString();
        if (field.Checkpoint && ushort.TryParse(selector, out _)) return;
        if (Track(owner, selector, kind, KeyOf(node, field.Name)) && field.Checkpoint) checkpointReference = true;
    }

    // These controllers call EntityFactory.GetEntitiesByTargetName directly. Its keys
    // are ordinal and it does not evaluate wildcards. Camera groups have an ordered list.
    private void ScanLiteral(ProjectEntity owner, string name, bool list = false)
    {
        if (index.Property(owner, name) is not JsonValue node || !node.TryGetValue<string>(out var text) ||
            string.IsNullOrEmpty(text)) return;
        string[] tokens = list ? text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries) : [text];
        bool found = false;
        foreach (string token in tokens)
            if (token == CurrentName) found = true;
            else literalNames.Add(token);
        if (!found) return;
        if (HasAliases(node.Parent as JsonObject ?? owner.Properties, name, null))
            conflict = $"Multiple keys specify '{name}' on {owner.ClassName}. Resolve the ambiguity first.";
        AddReference(owner, list ? EntityReferenceKind.MemberList : EntityReferenceKind.Property, KeyOf(node, name), text, null);
    }

    private bool Track(ProjectEntity owner, string? selector, EntityReferenceKind kind, string member, Guid? outputId = null)
    {
        if (string.IsNullOrWhiteSpace(selector) || EntitySelector.IsProcedural(selector)) return false;
        if (selector.Contains('*') || selector.Contains('?'))
        {
            WildcardCount++;
            if (!patterns.ContainsKey(selector))
            {
                try { patterns.Add(selector, EntitySelector.CreateMatcher(selector)); }
                catch (Exception error) when (error is ArgumentException or NotSupportedException)
                {
                    conflict = "A wildcard selector cannot be evaluated. Correct it before renaming.";
                }
            }
            return false;
        }
        if (!selector.Equals(CurrentName, StringComparison.OrdinalIgnoreCase))
        {
            otherSelectors.Add(selector);
            return false;
        }
        AddReference(owner, kind, member, selector, outputId);
        return true;
    }

    private void AddReference(ProjectEntity owner, EntityReferenceKind kind, string member, string selector, Guid? outputId)
    {
        string name = index.TargetName(owner);
        string source = string.IsNullOrWhiteSpace(name) ? $"{owner.ClassName} ({owner.X}, {owner.Y})" : $"{name} · {owner.ClassName}";
        references.Add(new(owner.Id, source, kind, member, selector, outputId));
    }

    private static bool PlainName(string name) => !string.IsNullOrWhiteSpace(name) && name == name.Trim() &&
        !name.Any(char.IsControl) && !EntitySelector.IsDynamic(name) &&
        !(name.StartsWith('#') && int.TryParse(name.AsSpan(1), out _)) &&
        !Guid.TryParse(name.StartsWith('@') ? name.AsSpan(1) : name.AsSpan(), out _);

    /// <returns>A reason to keep the dialog open, or null when the preview is safe to apply.</returns>
    public string? Validate(string? proposed)
    {
        if (!index.IsCurrent(document.Project)) return "The map changed. Reopen the rename preview.";
        if (conflict != null) return conflict;
        if (string.IsNullOrWhiteSpace(proposed) || !PlainName(proposed))
            return "Choose a literal name without wildcards, reserved selectors or surrounding spaces.";
        if (proposed == CurrentName) return "Enter a new target name.";
        if (proposed.Length > 16384) return "The name exceeds the input parameter limit of 16,384 characters.";
        if (checkpointReference && ushort.TryParse(proposed, out _)) return "Checkpoint references reserve numeric point IDs.";
        if (index.Resolve(target, proposed, classFallback: false).Matches.Any(e => e.Id != target.Id))
            return "Another placement already has this target name.";
        if (proposed.Contains(',') && references.Any(r => r.Kind == EntityReferenceKind.MemberList))
            return "Camera groups use commas between member names. Choose a name without a comma.";
        if (otherSelectors.Contains(proposed) || literalNames.Contains(proposed))
            return "An existing selector already uses this name. Renaming would capture that reference.";
        foreach (var (selector, matches) in patterns)
            if ((CurrentName.Length != 0 && matches(CurrentName)) != matches(proposed))
                return $"This changes which entities match '{selector}'. Choose a name preserving the wildcard.";
        return null;
    }

    public void Apply(string proposed)
    {
        if (Validate(proposed) is { } reason) throw new InvalidOperationException(reason);
        // A custom Edit may have changed properties in place, keeping the same
        // entity objects. Recheck the accepted preview once before publishing it.
        var fresh = new EntityRenamePlan(document, target.Id, schemaFor);
        if (fresh.CurrentName != CurrentName || fresh.nameKey != nameKey || fresh.Validate(proposed) != null ||
            !references.SequenceEqual(fresh.references) || fresh.WildcardCount != WildcardCount ||
            fresh.UnverifiedParameterCount != UnverifiedParameterCount)
            throw new InvalidOperationException("The map changed. Reopen the rename preview.");

        var affected = references.Select(r => r.SourceId).Append(target.Id).ToHashSet();
        var original = LevelProject.Clone(document.Project.Entities.Where(e => affected.Contains(e.Id)).ToArray());
        var updated = LevelProject.Clone(original);
        var byId = updated.ToDictionary(e => e.Id);
        var outputs = updated.SelectMany(e => e.Outputs).ToDictionary(o => o.Id);
        byId[target.Id].Properties[nameKey] = proposed;
        foreach (var link in references)
        {
            if (link.Kind == EntityReferenceKind.OutputTarget) outputs[link.OutputId!.Value].Target = proposed;
            else if (link.Kind == EntityReferenceKind.InputParameter) outputs[link.OutputId!.Value].Parameter = proposed;
            else byId[link.SourceId].Properties[link.Member] = link.Kind == EntityReferenceKind.MemberList
                ? RenameMembers(link.Value, proposed) : proposed;
        }
        Commit(document, original, updated);
    }

    private string RenameMembers(string members, string proposed)
    {
        string[] tokens = members.Split(',');
        for (int i = 0; i < tokens.Length; i++)
        {
            string token = tokens[i];
            if (token.Trim() != CurrentName) continue;
            int start = token.Length - token.TrimStart().Length;
            tokens[i] = token[..start] + proposed + token[(start + CurrentName.Length)..];
        }
        return string.Join(',', tokens);
    }

    // History retains just the changed placements. Build all replacement clones before
    // publishing any of them, so every observer sees a consistent index in one event.
    private static void Commit(MapDocument document, ProjectEntity[] original, ProjectEntity[] updated)
    {
        void Replace(ProjectEntity[] snapshot)
        {
            var replacements = LevelProject.Clone(snapshot).ToDictionary(e => e.Id);
            var entities = document.Project.Entities;
            for (int i = 0; i < entities.Count; i++)
                if (replacements.TryGetValue(entities[i].Id, out var entity)) entities[i] = entity;
        }
        document.Edit("Rename entity and update references", () => Replace(original), () => Replace(updated));
    }
}
