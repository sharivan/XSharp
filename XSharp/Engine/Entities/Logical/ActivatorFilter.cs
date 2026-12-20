using System;
using System.IO;
using XSharp.Engine.IO;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.Logical;

/// <summary>A predicate when used by a volume, an output source only on explicit TestActivator.</summary>
[Entity("filter_base")]
public class ActivatorFilter : LogicalEntity
{
    [Property] public bool Negated { get; set; }

    [Output] public event LogicalEntityEvent OnPass;
    [Output] public event LogicalEntityEvent OnFail;

    [Input]
    public void TestActivator(EntityIOContext context)
    {
        if (!Enabled) return;
        if (Passes(context.Activator)) OnPass?.Invoke(this);
        else OnFail?.Invoke(this);
    }

    protected override void OnSpawn()
    {
        CheckTouchingEntities = false;
        base.OnSpawn();
    }

    public bool Passes(Entity actor)
    {
        if (!Engine.EntityOutputs.Selector.CanTarget(actor) ||
            !ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(actor)))
            return false;

        Span<int> ancestors = stackalloc int[32];
        int budget = 256;
        return Evaluate(actor, ancestors, 0, ref budget) == true;
    }

    // A cycle or disabled filter is distinct from a failed match. Negation
    // must not turn an invalid evaluation into a successful one.
    internal bool? Evaluate(Entity actor, Span<int> ancestors, int depth, ref int budget)
    {
        if (!Enabled) return null;
        if (depth >= ancestors.Length || --budget < 0 || ancestors[..depth].Contains(Index))
        {
            Engine.EntityOutputs.WarnOnce($"filter-cycle|{Index}", $"Cyclic or oversized filter chain at '{TargetName}'.");
            return null;
        }
        ancestors[depth] = Index;
        bool? result = Match(actor, ancestors, depth + 1, ref budget);
        return Negated ? !result : result;
    }

    protected virtual bool? Match(Entity actor, Span<int> ancestors, int depth, ref int budget) => true;
}

public abstract class PatternFilter : ActivatorFilter
{
    [NotSerializable] private string cachedPattern;
    [NotSerializable] private Func<string, bool> matcher;

    protected bool? Matches(string pattern, string candidate)
    {
        if (string.IsNullOrEmpty(pattern)) return false;
        if (pattern != cachedPattern)
        {
            cachedPattern = pattern;
            try { matcher = EntitySelector.CreateMatcher(pattern); }
            catch (Exception error) when (error is NotSupportedException or ArgumentException)
            {
                matcher = null;
                Engine.EntityOutputs.WarnOnce($"filter-pattern|{Index}", $"Unsupported pattern on filter '{TargetName}'.");
            }
        }
        return matcher?.Invoke(candidate);
    }
}

[Entity("filter_activator_name")]
public sealed class FilterActivatorName : PatternFilter
{
    [Property] public string FilterName { get; set; }

    protected override bool? Match(Entity actor, Span<int> ancestors, int depth, ref int budget) =>
        string.Equals(FilterName, "!player", StringComparison.OrdinalIgnoreCase)
            ? actor is Player : Matches(FilterName, actor.TargetName);
}

[Entity("filter_activator_class")]
public sealed class FilterActivatorClass : PatternFilter
{
    [Property] public string FilterClass { get; set; }

    protected override bool? Match(Entity actor, Span<int> ancestors, int depth, ref int budget) =>
        Matches(FilterClass, actor.MapClassName ?? EntitySelector.ClassName(actor.GetType()));
}

public enum FilterCombination { And, Or }

[Entity("filter_multi")]
public sealed class FilterMulti : ActivatorFilter
{
    [Property] public FilterCombination FilterType { get; set; }
    [Property] public string Filter01 { get; set; }
    [Property] public string Filter02 { get; set; }
    [Property] public string Filter03 { get; set; }
    [Property] public string Filter04 { get; set; }
    [Property] public string Filter05 { get; set; }

    [NotSerializable] private FilterLink[] links;

    protected override bool? Match(Entity actor, Span<int> ancestors, int depth, ref int budget)
    {
        links ??= new FilterLink[5];
        bool all = FilterType == FilterCombination.And;
        for (int i = 0; i < links.Length; i++)
        {
            string name = i switch { 0 => Filter01, 1 => Filter02, 2 => Filter03, 3 => Filter04, _ => Filter05 };
            if (string.IsNullOrWhiteSpace(name)) continue;
            var filter = links[i].Resolve(this, name);
            // Source compacts the valid members and skips unresolved slots.
            if (filter == null) continue;
            bool? result = filter.Evaluate(actor, ancestors, depth, ref budget);
            if (result != all) return result;
        }
        return all;
    }
}

// Never persist a cached handle or mistake a reused slot for its old occupant.
internal struct FilterLink
{
    private string selector;
    private string resolvedName;
    private ActivatorFilter target;

    internal ActivatorFilter Resolve(Entity owner, string name)
    {
        var engine = Entity.Engine;
        var io = engine.EntityOutputs;
        if (target != null && selector == name && target.TargetName == resolvedName && io.Selector.CanTarget(target) &&
            ReferenceEquals(engine.EntityLayout(owner), engine.EntityLayout(target)))
            return target;

        selector = name;
        target = null;
        try
        {
            if (io.Selector.FindFirst(name, new(owner, null, null)) is ActivatorFilter filter &&
                ReferenceEquals(engine.EntityLayout(owner), engine.EntityLayout(filter)))
            {
                resolvedName = filter.TargetName;
                return target = filter;
            }
        }
        catch (Exception error) when (error is InvalidDataException or NotSupportedException or ArgumentException) { }
        io.WarnOnce($"filter-link|{owner.Index}|{name}", $"Missing or invalid activator filter '{name}' on '{owner.TargetName}'.");
        return null;
    }
}
