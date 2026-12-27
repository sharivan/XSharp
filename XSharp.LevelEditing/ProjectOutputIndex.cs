using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;

namespace XSharp.LevelEditing;

public enum OutputTargetKind { Matched, Runtime, Missing, Invalid }

public readonly record struct OutputTargetResult(OutputTargetKind Kind, IReadOnlyList<ProjectEntity> Matches);

/// <summary>
/// Authored connections for a single editor snapshot. Runtime-only selectors never
/// invent placements. MapDocument replaces entity objects on edit, undo and redo.
/// </summary>
public sealed class ProjectOutputIndex
{
    private readonly LevelProject project;
    private readonly ProjectEntity[] entities;
    private readonly EntityClassDefinition[] definitions;
    private readonly Dictionary<string, EntityClassDefinition> classes;
    private readonly Func<ProjectEntity, Type?>? typeLookup;
    private readonly Dictionary<Guid, ProjectEntity> byId;
    private readonly Dictionary<string, List<ProjectEntity>> byName = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, List<ProjectEntity>> byClass = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<(string, bool), OutputTargetResult> patterns = [];
    private readonly Dictionary<ProjectEntity, string> names = [];
    private readonly Dictionary<EntityOutput, OutputTargetResult> connections = [];
    private Dictionary<ProjectEntity, string[]>? aliases;

    public ProjectOutputIndex(LevelProject project, Func<ProjectEntity, Type?>? typeLookup = null)
    {
        this.project = project;
        this.typeLookup = typeLookup;
        entities = project.Entities.ToArray();
        definitions = project.EntityClasses.ToArray();
        classes = definitions.ToDictionary(d => d.Name, StringComparer.Ordinal);
        byId = entities.ToDictionary(e => e.Id);
        foreach (var entity in entities)
        {
            string name = TargetName(entity);
            names.Add(entity, name);
            if (name.Length > 0) Add(byName, name, entity);
        }
    }

    /// <summary>For MapDocument edits. Callers mutating a project in place must build a fresh index.</summary>
    public bool IsCurrent(LevelProject current) => ReferenceEquals(project, current) &&
        entities.SequenceEqual(current.Entities) && definitions.SequenceEqual(current.EntityClasses);

    public IEnumerable<(ProjectEntity Source, EntityOutput Output, OutputTargetResult Target)> Connections()
    {
        foreach (var entity in entities)
            foreach (var output in entity.Outputs)
                yield return (entity, output, ResolveConnection(entity, output));
    }

    public OutputTargetResult ResolveConnection(ProjectEntity source, EntityOutput output)
    {
        if (connections.TryGetValue(output, out var cached)) return cached;
        // ForwardCaller actions such as math_counter.OnGetValue deliver both
        // !self and !caller in the original requester's context.
        if ((string.Equals(output.Target, "!self", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(output.Target, "!caller", StringComparison.OrdinalIgnoreCase)) &&
            typeLookup?.Invoke(source) is { } type)
        {
            var binding = EntitySchema.Describe(source.ClassName, type).Outputs
                .FirstOrDefault(o => o.Name.Equals(output.Output, StringComparison.OrdinalIgnoreCase));
            if (binding.Event?.GetCustomAttribute<OutputAttribute>(true)?.ForwardCaller == true)
                return connections[output] = new(OutputTargetKind.Runtime, []);
        }
        return connections[output] = Resolve(source, output.Target);
    }

    /// <summary>Look up a single effective key without compiling potentially invalid sibling keyvalues.</summary>
    public JsonNode? Property(ProjectEntity entity, string name, string? alias = null)
    {
        bool TryRead(JsonObject values, out JsonNode? value)
        {
            if (values.TryGetPropertyValue(name, out value)) return true;
            foreach (var pair in values)
                if (pair.Key.Equals(name, StringComparison.OrdinalIgnoreCase) ||
                    pair.Key.Equals(alias, StringComparison.OrdinalIgnoreCase))
                {
                    value = pair.Value;
                    return true;
                }
            return false;
        }
        if (TryRead(entity.Properties, out var value) || TryRead(entity.RuntimeProperties, out value)) return value;
        return classes.TryGetValue(entity.ClassName, out var definition) && TryRead(definition.Defaults, out value) ? value : null;
    }

    public string TargetName(ProjectEntity entity) => names.TryGetValue(entity, out string? cached)
        ? cached : Property(entity, "targetname") is JsonValue v && v.TryGetValue<string>(out var text) ? text ?? "" : "";

    public bool InitiallyDisabled(ProjectEntity entity)
    {
        bool? Flag(string key)
        {
            if (Property(entity, key) is not JsonValue value) return null;
            string text = value.ToString();
            if (text is "0" or "1") return text == "1";
            return bool.TryParse(text, out bool flag) ? flag : null;
        }

        // LogicalEntity.OnSpawn requires both Enabled and the class's startup condition.
        return Flag("Enabled") == false || Flag("StartEnabled") == false || Flag("StartDisabled") == true;
    }

    // EntitySelector dispatch prefers non-empty target names over class aliases,
    // including for wildcards. Entity-valued properties use name-only resolution.
    public OutputTargetResult Resolve(ProjectEntity source, string? selector, bool classFallback = true)
    {
        if (string.IsNullOrWhiteSpace(selector)) return new(OutputTargetKind.Invalid, []);
        if (selector.Equals("!self", StringComparison.OrdinalIgnoreCase) ||
            selector.Equals("!caller", StringComparison.OrdinalIgnoreCase))
            return new(OutputTargetKind.Matched, [source]);
        if (EntitySelector.IsProcedural(selector))
            return new(EntitySelector.IsKnownProcedural(selector) ? OutputTargetKind.Runtime : OutputTargetKind.Invalid, []);
        if (selector.StartsWith('#') && int.TryParse(selector.AsSpan(1), out _)) return new(OutputTargetKind.Runtime, []);
        if (Guid.TryParse(selector.StartsWith('@') ? selector.AsSpan(1) : selector.AsSpan(), out var id))
            return byId.TryGetValue(id, out var entity) ? new(OutputTargetKind.Matched, [entity]) : new(OutputTargetKind.Missing, []);

        if (!EntitySelector.IsDynamic(selector))
        {
            if (byName.TryGetValue(selector, out var named)) return new(OutputTargetKind.Matched, named);
            if (classFallback)
            {
                EnsureClasses();
                if (byClass.TryGetValue(selector, out var typed)) return new(OutputTargetKind.Matched, typed);
            }
            return new(OutputTargetKind.Missing, []);
        }

        var key = (selector, classFallback);
        if (patterns.TryGetValue(key, out var cached)) return cached;
        Func<string, bool> match;
        try { match = EntitySelector.CreateMatcher(selector); }
        catch (Exception error) when (error is ArgumentException or NotSupportedException)
        {
            // Non-backtracking patterns can exceed the runtime's automaton limit.
            return patterns[key] = new(OutputTargetKind.Invalid, []);
        }
        var matches = entities.Where(e => names[e].Length > 0 && match(names[e])).ToArray();
        if (matches.Length == 0 && classFallback)
        {
            EnsureClasses();
            matches = entities.Where(e => aliases![e].Any(match)).ToArray();
        }
        return patterns[key] = new(matches.Length > 0 ? OutputTargetKind.Matched : OutputTargetKind.Missing, matches);
    }

    private static void Add(Dictionary<string, List<ProjectEntity>> index, string key, ProjectEntity entity)
    {
        if (!index.TryGetValue(key, out var entries)) index.Add(key, entries = []);
        entries.Add(entity);
    }

    private void EnsureClasses()
    {
        if (aliases != null) return;
        aliases = [];
        var typeNames = new Dictionary<Type, string>();
        foreach (var entity in entities)
        {
            var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { entity.ClassName };
            if (typeLookup?.Invoke(entity) is { } type)
            {
                keys.Add(type.Name);
                if (!typeNames.TryGetValue(type, out var name)) typeNames.Add(type, name = EntitySelector.ClassName(type));
                keys.Add(name);
            }
            aliases.Add(entity, keys.ToArray());
            foreach (string key in keys) Add(byClass, key, entity);
        }
    }
}
