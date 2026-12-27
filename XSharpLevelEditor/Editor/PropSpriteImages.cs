using XSharp.LevelEditing;

namespace XSharp.Editor;

/// <summary>Document-local animation bindings. No runtime sprite or file access is needed to draw or pick a prop.</summary>
internal sealed class PropSpriteImages : IDisposable
{
    private sealed record Track(SpriteAnimationSource Source, SpriteAnimationClip? Clip, string? Error);

    private readonly MapDocument document;
    private readonly Action<ProjectDiagnostic>? report;
    private readonly Dictionary<Guid, Track?> props = [];
    private Dictionary<SpriteAnimationSource, Track> tracks = [];
    private readonly List<(ProjectEntity Entity, SpriteAnimationClip Clip)> animations = [];
    private bool dirty = true;
    private (int Entities, int Classes, int Files, int Attachments) counts;

    // Both tags and repeated placements can refer to the same cropped frame.
    // Bound GDI bitmap and GPU texture retention even for a very long animation.
    private const int MaxFrames = 512;
    private const int MaxPixels = 16 * 1024 * 1024;
    private readonly Dictionary<EntitySpriteFrame, EntitySprites.Image> frames = new(ReferenceEqualityComparer.Instance);
    private readonly Queue<EntitySpriteFrame> age = [];
    private int pixels;

    internal PropSpriteImages(MapDocument document, Action<ProjectDiagnostic>? report)
    {
        this.document = document;
        this.report = report;
        document.Changed += OnChanged;
    }

    private void OnChanged() => dirty = true;

    private static Track Load(SpriteAnimationSource source)
    {
        try { return new(source, SpriteAnimationLibrary.Load(source), null); }
        catch (Exception error) when (ProjectDiagnostics.Recoverable(error)) { return new(source, null, error.Message); }
    }

    private void Bind(ViewportSurface surface)
    {
        var project = document.Project;
        var next = (Entities: project.Entities.Count, Classes: project.EntityClasses.Count,
            Files: document.Assets.Count, Attachments: project.Assets.Count);
        if (!dirty && counts == next) return;
        var names = project.EntityClasses.Where(c => c.RuntimeClass == "prop_sprite")
            .Select(c => c.Name).ToHashSet(StringComparer.Ordinal);
        if (project.EntityClasses.All(c => c.Name != "prop_sprite")) names.Add("prop_sprite");
        var previous = tracks;
        tracks = [];
        props.Clear();
        animations.Clear();
        foreach (var entity in project.Entities)
        {
            if (!names.Contains(entity.ClassName)) continue;
            props[entity.Id] = null;
            try
            {
                var source = SpriteAnimationLibrary.Resolve(document, entity);
                if (source == null) continue; // A legacy prop without an animation still has a selectable marker.
                if (!tracks.TryGetValue(source, out var track))
                {
                    if (!previous.Remove(source, out track)) track = Load(source);
                    tracks.Add(source, track);
                }
                props[entity.Id] = track;
                if (track.Clip is { Animated: true, Placement.Hidden: false } clip) animations.Add((entity, clip));
                if (track.Error != null)
                    report?.Invoke(new(DiagnosticSeverity.Error, entity.ClassName, track.Error, entity.Id));
            }
            catch (Exception error) when (ProjectDiagnostics.Recoverable(error))
            {
                report?.Invoke(new(DiagnosticSeverity.Error, entity.ClassName, error.Message, entity.Id));
            }
        }
        // A normal move or tile edit retains the same byte arrays and tags.
        if (previous.Count != 0) ReleaseFrames(surface);
        counts = next;
        dirty = false;
    }

    internal bool TryGetClip(ProjectEntity entity, ViewportSurface surface, out SpriteAnimationClip? clip)
    {
        clip = null;
        Bind(surface);
        if (!props.TryGetValue(entity.Id, out var track)) return false;
        if (track?.Source is { } source &&
            (!ReferenceEquals(document.Assets.GetValueOrDefault(source.Entry), source.Manifest) ||
             !ReferenceEquals(document.Assets.GetValueOrDefault(source.ImageEntry), source.Image)))
        {
            // In-memory resource replacement can precede the document's change notification.
            dirty = true;
            Bind(surface);
            props.TryGetValue(entity.Id, out track);
        }
        clip = track?.Clip;
        return true;
    }

    internal EntitySprites.Image Frame(SpriteAnimationClip clip, long tick, ViewportSurface surface)
    {
        var frame = clip.FrameAtTick(tick);
        if (frames.TryGetValue(frame, out var image)) return image;
        while (age.Count != 0 && (age.Count >= MaxFrames || pixels + frame.Pixels.Length > MaxPixels))
            ReleaseOldest(surface);
        image = EntitySprites.FromFrame(frame);
        frames.Add(frame, image);
        age.Enqueue(frame);
        pixels += frame.Pixels.Length;
        return image;
    }

    internal bool FrameChanged(long from, long to, ViewportSurface surface, Func<ProjectEntity, CameraRegion, bool> visible)
    {
        Bind(surface);
        // A moving pivot can bring a frame into view or expose the background.
        foreach (var (entity, clip) in animations)
            if (clip.FrameIndexAtTick(from) != clip.FrameIndexAtTick(to) &&
                (visible(entity, clip.BoundsAtTick(from)) || visible(entity, clip.BoundsAtTick(to))))
                return true;
        return false;
    }

    private void ReleaseOldest(ViewportSurface? surface)
    {
        var frame = age.Dequeue();
        var image = frames[frame];
        frames.Remove(frame);
        pixels -= frame.Pixels.Length;
        surface?.Forget(image.Bitmap);
        image.Bitmap.Dispose();
    }

    private void ReleaseFrames(ViewportSurface? surface)
    {
        while (age.Count != 0) ReleaseOldest(surface);
    }

    public void Dispose()
    {
        document.Changed -= OnChanged;
        ReleaseFrames(null);
        props.Clear();
        tracks.Clear();
        animations.Clear();
    }
}
