using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace XSharp.LevelEditing;

public sealed partial class TiledMapImporter
{
    // The entity schema accepts at most 4096 unsigned words per array.
    private const int MaxPairs = 2048;
    private readonly record struct Frame(int TileId, ushort Milliseconds);
    private sealed record Animation(uint FirstGid, int LocalId, Frame[] Frames);
    private readonly record struct AnimationKey(uint RawGid, int SourceX, int SourceY);
    private sealed record AnimationTrack(ushort[] Frames, List<int>? Cells);

    private readonly Dictionary<uint, Animation> animations = [];
    private readonly Dictionary<AnimationKey, AnimationTrack> tracks = [];
    private int remainingAnimationFrames = MaxSourceCells;

    private void ReadAnimation(uint firstGid, int localId, JsonElement sourceFrames)
    {
        if (sourceFrames.GetArrayLength() is 0 or > MaxPairs || localId > TiledGraphics.GidMask - firstGid)
            throw new InvalidDataException($"Invalid or oversized animation for local tile {localId}.");
        var frames = new List<Frame>();
        foreach (var sourceFrame in sourceFrames.EnumerateArray())
        {
            int id = Integer(sourceFrame, "tileid"), duration = Integer(sourceFrame, "duration");
            if (id < 0 || duration <= 0)
                throw new InvalidDataException($"Tile {localId} needs nonnegative frame IDs and positive millisecond durations.");
            // Split only at the storage limit. Keep the original timescale,
            // including repeated frames and durations shorter than an update.
            while (duration > 0)
            {
                if (frames.Count >= MaxPairs || --remainingAnimationFrames < 0)
                    throw new InvalidDataException($"Animation for tile {localId} exceeds the import frame budget.");
                ushort step = (ushort)System.Math.Min(duration, ushort.MaxValue);
                frames.Add(new(id, step));
                duration -= step;
            }
        }
        if (!animations.TryAdd(firstGid + (uint)localId, new(firstGid, localId, frames.ToArray())))
            throw new InvalidDataException($"Duplicate animation for tile {localId} in tileset {firstGid}.");
    }

    private void ValidateAnimations(TiledGraphics graphics)
    {
        // A collection can have missing IDs even below the declared tilecount.
        foreach (var animation in animations.Values)
        {
            Validate(animation.LocalId);
            foreach (var frame in animation.Frames) Validate(frame.TileId);

            void Validate(int id)
            {
                if (!graphics.HasTile(animation.FirstGid, id))
                    throw new InvalidDataException($"Animated tile or frame {id} falls outside tileset {animation.FirstGid}.");
            }
        }
    }

    private bool IsAnimated(uint gid) => animations.ContainsKey(gid & TiledGraphics.GidMask);

    private TiledGraphics.AnimatedCell? AnimationForLayer(TiledGraphics graphics, Grid grid, string name, int x, int y)
    {
        if (animations.Count == 0) return null;
        if (name != Foreground || (tileWidth | tileHeight | x | y) % 16 != 0)
        {
            if (grid.Gids.Any(IsAnimated))
                Warn($"Animated tiles on '{name}' use the static atlas image. Playback requires whole aligned 16 × 16 cells in the foreground layout.");
            return null;
        }

        // The normal compositor supplies the same transformed source rectangle
        // and destination index as for static cells. An oversized Tiled tile can
        // therefore yield several synchronized maps, including constant areas.
        return (raw, sourceX, sourceY, cell) =>
        {
            if (!animations.TryGetValue(raw & TiledGraphics.GidMask, out var animation)) return null;
            var key = new AnimationKey(raw, sourceX, sourceY);
            if (!tracks.TryGetValue(key, out var track))
            {
                if ((remainingAnimationFrames -= animation.Frames.Length) < 0)
                    throw new InvalidDataException("The animated map cells exceed the import frame budget.");
                var frames = new ushort[animation.Frames.Length * 2];
                var rendered = new Dictionary<int, ushort>();
                bool changes = false;
                int offset = 0;
                foreach (var frame in animation.Frames)
                {
                    if (!rendered.TryGetValue(frame.TileId, out ushort mapId))
                    {
                        mapId = checked((ushort)graphics.AddFrame(raw, frame.TileId, sourceX, sourceY));
                        rendered.Add(frame.TileId, mapId);
                    }
                    frames[offset++] = mapId;
                    frames[offset++] = frame.Milliseconds;
                    changes |= mapId != frames[0];
                }
                track = new(frames, changes ? [] : null);
                tracks.Add(key, track);
            }
            track.Cells?.Add(cell);
            return track.Frames[0];
        };
    }

    private void AddAnimations(LevelProject project, string tilemap)
    {
        foreach (var (key, track) in tracks)
        {
            if (track.Cells == null) continue;
            foreach (var cells in track.Cells.Chunk(MaxPairs))
            {
                if (project.Entities.Count >= 1788)
                    throw new InvalidDataException("Tile animations and placed objects exceed the 1,788 entity limit.");
                int left = cells.Min(i => i % project.Width), top = cells.Min(i => i / project.Width);
                var offsets = new ushort[cells.Length * 2];
                for (int i = 0; i < cells.Length; i++)
                {
                    int x = cells[i] % project.Width, y = cells[i] / project.Width;
                    if (x * 16 > short.MaxValue || y * 16 > short.MaxValue)
                        throw new InvalidDataException("Animated cell coordinates cannot exceed 32752 pixels on either axis.");
                    offsets[i * 2] = (ushort)((x - left) * 16);
                    offsets[i * 2 + 1] = (ushort)((y - top) * 16);
                }
                string identity = FormattableString.Invariant(
                    $"XSharp/Tiled/animation/{project.Name}/{key.RawGid}/{key.SourceX}/{key.SourceY}/{cells[0]}");
                project.Entities.Add(new()
                {
                    Id = new Guid(SHA256.HashData(Encoding.UTF8.GetBytes(identity)).AsSpan(0, 16)),
                    ClassName = "env_map_animation",
                    X = left * 16,
                    Y = top * 16,
                    Properties = new()
                    {
                        ["ReplacementTilemap"] = tilemap,
                        ["Frames"] = JsonSerializer.SerializeToNode(track.Frames),
                        ["Cells"] = JsonSerializer.SerializeToNode(offsets)
                    }
                });
            }
        }
    }
}
