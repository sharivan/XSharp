using System.Text.Json.Nodes;
using XSharp.LevelEditing;

namespace XSharp.Editor;

/// <summary>One row per placement. Links describe the authored startup graph, never later SetParent outputs.</summary>
internal sealed record EntityOutlineRow(Guid Id, Guid? ParentId, string ClassName, string Label, string ToolTip, string SearchText)
{
    private readonly record struct Link(Guid? ParentId, string Selector, string? Warning = null);

    internal static IReadOnlyList<EntityOutlineRow> Build(LevelProject project, ProjectOutputIndex index)
    {
        var links = project.Entities.ToDictionary(e => e.Id, e => ResolveParent(e, index));
        BreakCycles(links);

        // Parent-before-child order lets the UI build a connected tree in one pass, even
        // for forward references. Siblings retain source order, including duplicate names.
        var children = project.Entities.ToLookup(e => links[e.Id].ParentId);
        var stack = new Stack<ProjectEntity>(children[null].Reverse());
        var rows = new List<EntityOutlineRow>(links.Count);
        while (stack.TryPop(out var entity))
        {
            var link = links[entity.Id];
            string name = index.TargetName(entity);
            string label = string.IsNullOrWhiteSpace(name) ? entity.ClassName : $"{name}  ·  {entity.ClassName}";
            label += FormattableString.Invariant($"  ({entity.X:0.##}, {entity.Y:0.##})");
            if (Flag(index.Property(entity, "Visible")) == false || Flag(index.Property(entity, "Hidden", "StartHidden")) == true)
                label += "  [hidden]";
            if (index.InitiallyDisabled(entity)) label += "  [disabled]";
            if (link.Warning != null) label += $"  [{link.Warning}]";
            string tip = $"{label}\nID  {entity.Id}";
            if (link.Selector.Length != 0) tip += $"\nParent  {link.Selector}";
            // Support pasted compact coordinates without treating commas in names as spaces.
            string search = FormattableString.Invariant($"{label}  @{entity.Id:N}  @{entity.Id:D}  ({entity.X:0.##},{entity.Y:0.##})");
            rows.Add(new(entity.Id, link.ParentId, entity.ClassName, label, tip, search));
            foreach (var child in children[entity.Id].Reverse()) stack.Push(child);
        }
        return rows;
    }

    private static bool? Flag(JsonNode? node)
    {
        if (node is not JsonValue value) return null;
        string text = value.ToString();
        if (text is "0" or "1") return text == "1";
        return bool.TryParse(text, out bool flag) ? flag : null;
    }

    private static Link ResolveParent(ProjectEntity entity, ProjectOutputIndex index)
    {
        var value = index.Property(entity, "Parent", "parentname");
        if (value == null) return new(null, "");
        if (value is not JsonValue scalar) return new(null, "", "invalid parent");
        string selector = scalar.ToString();
        if (string.IsNullOrWhiteSpace(selector)) return new(null, "");
        // Startup links have no event caller. Output dispatch treats !caller differently.
        if (selector.Equals("!caller", StringComparison.OrdinalIgnoreCase)) return new(null, selector, "runtime parent");

        var result = index.Resolve(entity, selector, classFallback: false);
        if (result.Matches.Count != 0)
            return new(result.Matches[0].Id, selector, result.Matches.Count > 1 ? "first of multiple matches" : null);
        return new(null, selector, result.Kind switch
        {
            OutputTargetKind.Runtime => "runtime parent",
            OutputTargetKind.Invalid => "invalid parent",
            _ => "missing parent"
        });
    }

    private static void BreakCycles(Dictionary<Guid, Link> links)
    {
        // A node has at most one outgoing parent edge. Mark the entire cycle as roots
        // without detaching valid children of its members. Avoid a recursive parent walk.
        var visitedFrom = new Dictionary<Guid, Guid>();
        foreach (var start in links.Keys)
        {
            if (visitedFrom.ContainsKey(start)) continue;
            Guid? cursor = start;
            while (cursor is Guid id && visitedFrom.TryAdd(id, start))
                cursor = links[id].ParentId;
            if (cursor is not Guid cycle || visitedFrom[cycle] != start) continue;
            do
            {
                var link = links[cycle];
                links[cycle] = link with { ParentId = null, Warning = "parent cycle" };
                cycle = link.ParentId!.Value;
            }
            while (cycle != cursor);
        }
    }
}
