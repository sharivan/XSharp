using System.Runtime.CompilerServices;
using System.Text.Json;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;

namespace XSharp.LevelEditing;

/// <summary>Canonical project references. The byte arrays belong to the document and must be treated as read-only.</summary>
public sealed record SpriteAnimationSource(string Entry, string Tag, byte[] Manifest, byte[] Image)
{
    public SpriteAnimationPlacement Placement { get; init; }
    public string ImageEntry { get; init; } = "";
}

/// <summary>Resolves sprite props from attached source bytes only. Never follows file paths supplied by an entity.</summary>
public static class SpriteAnimationLibrary
{
    // Document edits replace asset arrays. Undo can keep old versions alive, so only small
    // metadata follows the lifetime of the source. Active clips own the decoded artwork.
    private static readonly ConditionalWeakTable<byte[], Lazy<Metadata>> manifests = new();

    private sealed class Metadata
    {
        private readonly ConditionalWeakTable<byte[], Lazy<SheetCache>> sheets = new();
        public SpriteAnimationManifest Animation { get; }
        public IReadOnlyList<string> Tags { get; }

        public Metadata(byte[] bytes)
        {
            Animation = SpriteAnimationManifest.Parse(bytes);
            Tags = Array.AsReadOnly(Animation.Tags.Count == 0
                ? new[] { Animation.ResolveTag("") }
                : Animation.Tags.Select(tag => tag.Name).ToArray());
        }

        public SheetCache GetSheet(byte[] image) => sheets.GetValue(image, bytes =>
            new Lazy<SheetCache>(() => new SheetCache(Animation, bytes))).Value;
    }

    private sealed class SheetCache
    {
        private readonly SpriteAnimationManifest animation;
        private readonly byte[] bytes;
        private readonly object gate = new();
        private WeakReference<SpriteAnimationSheet>? preview;
        private bool validated;
        private string? decodeError;

        public SheetCache(SpriteAnimationManifest animation, byte[] image)
        {
            animation.ValidatePngHeader(image);
            this.animation = animation;
            bytes = image;
        }

        private (int Width, int Height, uint[] Pixels) Decode()
        {
            // Many props can reference the same damaged sheet. Avoid repeatedly inflating
            // its payload while a user is repairing the project.
            if (decodeError != null) throw new InvalidDataException(decodeError);
            try
            {
                var decoded = ProjectPng.Decode(bytes);
                validated = true;
                return decoded;
            }
            catch (Exception error) when (ProjectDiagnostics.Recoverable(error))
            {
                decodeError = $"Cannot decode '{animation.Image}': {error.Message}";
                throw new InvalidDataException(decodeError, error);
            }
        }

        public SpriteAnimationSheet Load()
        {
            lock (gate)
            {
                if (preview != null && preview.TryGetTarget(out var existing))
                    return existing;
                var atlas = Decode();
                var sheet = new SpriteAnimationSheet(animation, atlas.Width, atlas.Pixels);
                preview = new(sheet);
                return sheet;
            }
        }

        public void Validate()
        {
            lock (gate)
            {
                if (!validated) Decode();
            }
        }
    }

    private static Metadata Parse(byte[] manifest) =>
        manifests.GetValue(manifest, static bytes => new Lazy<Metadata>(() => new Metadata(bytes))).Value;

    internal static string ImageName(byte[] manifest) => Parse(manifest).Animation.Image;

    internal static SpriteAnimationManifest ValidatePair(byte[] manifest, byte[] image)
    {
        var metadata = Parse(manifest);
        metadata.GetSheet(image).Validate();
        return metadata.Animation;
    }

    public static IReadOnlyList<string> Entries(MapDocument document) =>
        document.Project.Assets.Select(asset => asset.Entry)
            .Where(entry => SpriteAnimationManifest.IsEntryName(entry) && document.Assets.ContainsKey(entry))
            .Order(StringComparer.OrdinalIgnoreCase).ToArray();

    public static IReadOnlyList<string> Tags(MapDocument document, string entry) =>
        Find(document.Project, document.Assets, entry).Metadata.Tags;

    private static (string Entry, string ImageEntry, byte[] Manifest, byte[] Image, Metadata Metadata) Find(
        LevelProject project, IReadOnlyDictionary<string, byte[]> assets, string entry)
    {
        (string, byte[]) Attached(string name)
        {
            var asset = project.Assets.FirstOrDefault(a => name.Equals(a.Entry, StringComparison.OrdinalIgnoreCase));
            if (asset == null || !assets.TryGetValue(asset.Entry, out var data))
                throw new InvalidDataException($"Missing attached sprite animation source '{name}'.");
            return (asset.Entry, data);
        }

        if (!SpriteAnimationManifest.IsEntryName(entry))
            throw new InvalidDataException($"Invalid animation asset '{entry}'. Expected animations/name.xanim.");
        var (path, manifest) = Attached(entry);
        try
        {
            var metadata = Parse(manifest);
            var (imagePath, image) = Attached(metadata.Animation.ImagePath(path));
            metadata.GetSheet(image);
            return (path, imagePath, manifest, image, metadata);
        }
        catch (InvalidDataException error)
        {
            throw new InvalidDataException($"Cannot read '{path}': {error.Message}", error);
        }
    }

    /// <summary>Returns null for unrelated entities and legacy sprites. Invalid bindings receive a repairable error.</summary>
    public static SpriteAnimationSource? Resolve(MapDocument document, ProjectEntity entity) =>
        Resolve(document.Project, document.Assets, entity);

    internal static SpriteAnimationSource? Resolve(LevelProject project, IReadOnlyDictionary<string, byte[]> assets, ProjectEntity entity)
    {
        var definition = project.EntityClasses.FirstOrDefault(c => c.Name == entity.ClassName);
        if ((definition?.RuntimeClass ?? entity.ClassName) != "prop_sprite") return null;

        var properties = JsonSerializer.SerializeToElement(EntityClassKeyValues.RuntimeProperties(entity, definition));
        var (entry, tag) = PropSprite.ReadAnimationBinding(properties);
        if (entry == null) return null;

        var source = Find(project, assets, entry);
        return new(source.Entry, source.Metadata.Animation.ResolveTag(tag), source.Manifest, source.Image)
        {
            Placement = SpriteAnimationPlacement.Read(properties),
            ImageEntry = source.ImageEntry
        };
    }

    public static SpriteAnimationClip Load(SpriteAnimationSource source)
    {
        var metadata = Parse(source.Manifest);
        if (!SpriteAnimationManifest.IsEntryName(source.Entry) || source.ImageEntry.Length != 0 &&
            !metadata.Animation.ImagePath(source.Entry).Equals(source.ImageEntry, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Expected an animation entry and its sibling PNG.");
        string tag = metadata.Animation.ResolveTag(source.Tag);
        return new(metadata.GetSheet(source.Image).Load(), tag, source.Placement);
    }

    internal static IEnumerable<ProjectDiagnostic> Inspect(LevelProject project, IReadOnlyDictionary<string, byte[]> assets)
    {
        var inspected = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var entity in project.Entities)
        {
            ProjectDiagnostic? diagnostic = null;
            try
            {
                if (Resolve(project, assets, entity) is { } source)
                {
                    inspected.Add(source.Entry);
                    ValidatePair(source.Manifest, source.Image);
                }
            }
            catch (Exception error) when (ProjectDiagnostics.Recoverable(error))
            {
                diagnostic = new(DiagnosticSeverity.Error, entity.ClassName, error.Message, entity.Id);
            }
            if (diagnostic != null) yield return diagnostic;
        }

        // Custom sprites can load a sheet without any prop_sprite placement. Validate
        // the full PNG on build even when package preflight sees a valid header.
        foreach (var asset in project.Assets)
        {
            if (!SpriteAnimationManifest.IsEntryName(asset.Entry) || inspected.Contains(asset.Entry)) continue;
            ProjectDiagnostic? diagnostic = null;
            try
            {
                var pair = Find(project, assets, asset.Entry);
                ValidatePair(pair.Manifest, pair.Image);
            }
            catch (Exception error) when (ProjectDiagnostics.Recoverable(error))
            {
                diagnostic = new(DiagnosticSeverity.Error, asset.Entry, error.Message);
            }
            if (diagnostic != null) yield return diagnostic;
        }
    }
}
