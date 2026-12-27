using System.Text.Json;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Consts;

namespace XSharp.LevelEditing;

/// <summary>
/// Sparse foreground map substitutions for camera preview. Repeated placements share the
/// engine's clock but keep their own cell identities. The authored layer and atlas stay intact.
/// </summary>
public sealed class MapAnimationPreview
{
    private sealed class Track(MapAnimationSequence sequence, int first, int[] indices)
    {
        public readonly MapAnimationSequence Sequence = sequence;
        public readonly int First = first;
        public readonly int[] Indices = indices;
        public int Current = first;
        public bool Visible = true;
    }

    private readonly TileLayer foreground;
    private readonly int width;
    private readonly List<Track> tracks = [];
    private readonly Dictionary<int, Track> cells = [];
    private long tick;
    private CameraRegion? lastViewport;

    public bool HasTracks => tracks.Count != 0;

    public MapAnimationPreview(MapDocument document, Func<string, TilemapPreview> resolveAtlas,
        Action<ProjectDiagnostic>? report = null)
    {
        var project = document.Project;
        foreground = project.Layers.Single(layer => layer.Name == "ForegroundLayout");
        var size = document.Size(foreground);
        width = size.Width;
        var definitions = project.EntityClasses.ToDictionary(c => c.Name, StringComparer.Ordinal);
        TilemapPreview? atlas = null;
        EntityClassSchema? schema = null;
        foreach (var entity in project.Entities)
        {
            definitions.TryGetValue(entity.ClassName, out var definition);
            if ((definition?.RuntimeClass ?? entity.ClassName) != "env_map_animation") continue;
            try
            {
                // Match compiled key names, imported runtime properties and class defaults.
                var properties = EntityClassKeyValues.RuntimeProperties(entity, definition);
                properties["origin"] = ProjectTemplate.Position(entity.X, entity.Y);
                schema ??= EntitySchema.Describe("env_map_animation", typeof(MapAnimation));
                var values = EntitySchema.ReadProperties(schema, JsonSerializer.SerializeToElement(properties));
                if (values.GetValueOrDefault(nameof(MapAnimation.Enabled)) is false) continue;
                if (values.GetValueOrDefault(nameof(MapAnimation.ReplacementTilemap)) as string != foreground.Tilemap ||
                    values.GetValueOrDefault(nameof(MapAnimation.Frames)) is not ushort[] frames ||
                    values.GetValueOrDefault(nameof(MapAnimation.Cells)) is not ushort[] offsets)
                    throw new InvalidDataException("Map animation requires the foreground tilemap, frames and cell offsets.");

                var sequence = new MapAnimationSequence(frames);
                var positions = MapAnimation.ResolvePositions((Vector)values[nameof(MapAnimation.Origin)],
                    offsets, width * MAP_SIZE, size.Height * MAP_SIZE);
                atlas ??= resolveAtlas(foreground.Tilemap);
                int first = frames[0];
                for (int i = 0; i < frames.Length; i += 2)
                    if (frames[i] >= atlas.Count || atlas.Collision(frames[i]) != atlas.Collision(first))
                        throw new InvalidDataException("Animated maps must exist and have matching collision codes.");

                var indices = new int[positions.Length];
                for (int i = 0; i < positions.Length; i++)
                {
                    int index = positions[i].Y.Floor() / MAP_SIZE * width + positions[i].X.Floor() / MAP_SIZE;
                    if (foreground.Cells[index] != first || cells.ContainsKey(index))
                        throw new InvalidDataException("Animation cells must contain the first map and cannot overlap another animation.");
                    indices[i] = index;
                }

                // Publish the entire track only after every placement passes.
                var track = new Track(sequence, first, indices);
                tracks.Add(track);
                foreach (int index in indices) cells.Add(index, track);
            }
            catch (Exception error) when (ProjectDiagnostics.Recoverable(error))
            {
                report?.Invoke(new(DiagnosticSeverity.Error, entity.ClassName, error.Message, entity.Id));
            }
        }
    }

    public int Resolve(TileLayer layer, int index)
    {
        int authored = layer.Cells[index];
        // An active editing stroke may have already changed the underlying cell.
        return ReferenceEquals(layer, foreground) && cells.TryGetValue(index, out var track) && authored == track.First
            ? track.Current : authored;
    }

    private bool Intersects(Track track, CameraRegion view)
    {
        if (view.Width <= 0 || view.Height <= 0) return false;
        foreach (int index in track.Indices)
        {
            int x = index % width * MAP_SIZE, y = index / width * MAP_SIZE;
            if (x < view.X + view.Width && x + MAP_SIZE > view.X &&
                y < view.Y + view.Height && y + MAP_SIZE > view.Y)
                return true;
        }
        return false;
    }

    /// <summary>Advance all clocks, but request a repaint only for visible frame changes.</summary>
    public bool Advance(int ticks, CameraRegion? viewport = null)
    {
        if (ticks <= 0 || !HasTracks) return false;
        tick += ticks;
        bool repaint = false;
        foreach (var track in tracks)
        {
            if (viewport != lastViewport)
                track.Visible = viewport == null || Intersects(track, viewport.Value);
            int next = track.Sequence.MapAtTick(tick);
            if (track.Current == next) continue;
            track.Current = next;
            repaint |= track.Visible;
        }
        lastViewport = viewport;
        return repaint && foreground.Visible && (foreground.DownLayerVisible || foreground.UpLayerVisible);
    }
}
