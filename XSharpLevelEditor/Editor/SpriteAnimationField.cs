using System.ComponentModel;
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
    private static string Read(ProjectEntity entity, string key) =>
        entity.Properties.FirstOrDefault(p => p.Key.Equals(key, StringComparison.OrdinalIgnoreCase)).Value?.ToString() ?? "";

    private static void Write(ProjectEntity entity, string key, string value)
    {
        foreach (string alias in entity.Properties.Select(p => p.Key)
            .Where(k => k != key && k.Equals(key, StringComparison.OrdinalIgnoreCase)).ToArray())
            entity.Properties.Remove(alias);
        if (value.Length == 0) entity.Properties.Remove(key);
        else entity.Properties[key] = value;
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
        ? "Optional sequence from the selected animation. Reset to follow its first tag, or Default for an untagged animation."
        : "Use File > Import Aseprite Animation to create and attach a .xanim file. Reset clears the animation and its tag.";

    public override object GetValue(object? component)
    {
        // Show the effective tag without pinning the first sequence in the source project.
        string value = Read(Entity, Name);
        return tag && value.Length == 0 ? Tags().FirstOrDefault() ?? "" : value;
    }

    public override bool ShouldSerializeValue(object component) => Read(Entity, Name).Length > 0;
    public override bool CanResetValue(object component) => Entity.Properties.Any(p =>
        p.Key.Equals(Name, StringComparison.OrdinalIgnoreCase) || !tag && p.Key.Equals(TagKey, StringComparison.OrdinalIgnoreCase));
    public override void ResetValue(object component) => SetValue(component, "");

    public override void SetValue(object? component, object? value)
    {
        string text = (string?) value ?? "";
        if (tag)
        {
            if (text.Length > 0 && !Tags().Contains(text, StringComparer.Ordinal))
                throw new ArgumentException("Choose a tag from the selected animation.");
            document.UpdateEntity(id, entity => Write(entity, TagKey, text), "Change animation tag");
            return;
        }

        string entry = text.Length == 0 ? "" : SpriteAnimationLibrary.Entries(document)
            .FirstOrDefault(path => path.Equals(text, StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException("Choose an animation attached to this project.");
        IReadOnlyList<string> tags = entry.Length == 0 ? [] : SpriteAnimationLibrary.Tags(document, entry);
        document.UpdateEntity(id, entity =>
        {
            string current = Read(entity, TagKey);
            Write(entity, AssetKey, entry);
            Write(entity, TagKey, tags.Contains(current, StringComparer.Ordinal) ? current : "");
        }, "Change sprite animation");
    }
}
