using System.ComponentModel;
using System.Text.Json.Nodes;
using XSharp.Engine.Entities.Objects;
using XSharp.LevelEditing;

namespace XSharp.Editor;

/// <summary>Keep an attached animation and its optional, case-sensitive tag in one undoable edit.</summary>
internal sealed class SpriteAnimationField(MapDocument document, Guid id, bool tag)
    : PropertyDescriptor(tag ? SpriteAnimationField.TagKey : SpriteAnimationField.AssetKey, [new CategoryAttribute("Animation"), RefreshPropertiesAttribute.All])
{
    internal const string AssetKey = nameof(PropSprite.AnimationAsset);
    internal const string TagKey = nameof(PropSprite.AnimationTag);

    private sealed class Choices(Func<IReadOnlyList<string>> read) : StringConverter
    {
        public override bool GetStandardValuesSupported(ITypeDescriptorContext? context) => true;
        public override bool GetStandardValuesExclusive(ITypeDescriptorContext? context) => true;
        public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext? context) => new(read().ToArray());
    }

    private ProjectEntity Entity => document.Project.Entities.Single(e => e.Id == id);
    private static KeyValuePair<string, JsonNode?> Find(JsonObject? values, string key) =>
        values?.FirstOrDefault(p => p.Key.Equals(key, StringComparison.OrdinalIgnoreCase)) ?? default;

    private static KeyValuePair<string, JsonNode?> Inherited(LevelProject project, ProjectEntity entity, string key)
    {
        var value = Find(entity.RuntimeProperties, key);
        return value.Key != null ? value :
            Find(project.EntityClasses.FirstOrDefault(c => c.Name == entity.ClassName)?.Defaults, key);
    }

    private static string Text(JsonNode? node) =>
        node?.ToString() is string text && !string.IsNullOrWhiteSpace(text) ? text : "";

    private string Read(ProjectEntity entity, string key)
    {
        var value = Find(entity.Properties, key);
        return Text(value.Key != null ? value.Value : Inherited(document.Project, entity, key).Value);
    }

    private static void Remove(ProjectEntity entity, string key, string? keep = null)
    {
        foreach (string alias in entity.Properties.Select(p => p.Key)
            .Where(k => k != keep && k.Equals(key, StringComparison.OrdinalIgnoreCase)).ToArray())
            entity.Properties.Remove(alias);
    }

    private static void Write(LevelProject project, ProjectEntity entity, string key, string value)
    {
        // RuntimeProperties merges JSON by exact key. Reuse the inherited spelling so a
        // case-insensitive runtime lookup sees only one binding. Never edit adapter data.
        var inherited = Inherited(project, entity, key);
        string? target = value.Length > 0 || Text(inherited.Value).Length > 0 ? inherited.Key ?? key : null;
        Remove(entity, key, target);
        if (target != null) entity.Properties[target] = value;
    }

    internal static void BindImport(LevelProject project, ProjectEntity entity, string entry, string? selectedTag)
    {
        Write(project, entity, AssetKey, entry);
        Write(project, entity, TagKey, selectedTag ?? "");
    }

    private IReadOnlyList<string> Tags()
    {
        string entry = Read(Entity, AssetKey);
        if (entry.Length == 0) return [];
        // A missing file must not keep the inspector from opening to repair the reference.
        try { return SpriteAnimationLibrary.Tags(document, entry); }
        catch (Exception error) when (ProjectDiagnostics.Recoverable(error)) { return []; }
    }

    public override Type ComponentType => typeof(EntityInspector);
    public override Type PropertyType => typeof(string);
    public override TypeConverter Converter => new Choices(() => tag ? Tags() : SpriteAnimationLibrary.Entries(document));
    public override bool IsReadOnly => tag && Read(Entity, AssetKey).Length == 0 && Read(Entity, TagKey).Length == 0;
    public override string Description => tag
        ? "Optional sequence from the selected animation. Reset restores a compatible inherited tag or follows the first sequence."
        : "Use File > Import Aseprite Animation to create and attach a .xanim file. Reset removes local asset and tag overrides.";

    public override object GetValue(object? component)
    {
        // Show the effective tag without pinning the first sequence in the source project.
        string value = Read(Entity, Name);
        return tag && value.Length == 0 ? Tags().FirstOrDefault() ?? "" : value;
    }

    public override bool ShouldSerializeValue(object component) => Find(Entity.Properties, Name).Key != null;

    // If a different sheet is selected, a blank override can be required to suppress an
    // inherited tag absent from that sheet. Resetting the asset restores both defaults.
    private bool NeedsBlankTag()
    {
        string inherited = Text(Inherited(document.Project, Entity, TagKey).Value);
        return inherited.Length > 0 && !Tags().Contains(inherited, StringComparer.Ordinal);
    }

    public override bool CanResetValue(object component) => tag
        ? ShouldSerializeValue(component) && (Read(Entity, TagKey).Length > 0 || !NeedsBlankTag())
        : ShouldSerializeValue(component) || Find(Entity.Properties, TagKey).Key != null;

    public override void ResetValue(object component)
    {
        if (!CanResetValue(component)) return;
        bool mask = tag && NeedsBlankTag();
        document.UpdateEntity(id, entity =>
        {
            if (!tag) Remove(entity, AssetKey);
            if (mask) Write(document.Project, entity, TagKey, "");
            else Remove(entity, TagKey);
        }, tag ? "Reset animation tag" : "Reset sprite animation");
    }

    public override void SetValue(object? component, object? value)
    {
        string text = (string?) value ?? "";
        if (tag)
        {
            if (text.Length > 0 && !Tags().Contains(text, StringComparer.Ordinal))
                throw new ArgumentException("Choose a tag from the selected animation.");
            document.UpdateEntity(id, entity => Write(document.Project, entity, TagKey, text), "Change animation tag");
            return;
        }

        string entry = text.Length == 0 ? "" : SpriteAnimationLibrary.Entries(document)
            .FirstOrDefault(path => path.Equals(text, StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException("Choose an animation attached to this project.");
        IReadOnlyList<string> tags = entry.Length == 0 ? [] : SpriteAnimationLibrary.Tags(document, entry);
        document.UpdateEntity(id, entity =>
        {
            string current = Read(entity, TagKey);
            Write(document.Project, entity, AssetKey, entry);
            bool compatible = tags.Contains(current, StringComparer.Ordinal);
            if (!compatible || Find(entity.Properties, TagKey).Key != null)
                Write(document.Project, entity, TagKey, compatible ? current : "");
        }, "Change sprite animation");
    }
}
