using System.Collections.Generic;
using System.IO;
using XSharp.Engine.Levels;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.Logical;

/// <summary>Animates placed foreground maps without modifying their shared block templates.</summary>
[Entity("env_map_animation")]
public sealed class MapAnimation : LogicalEntity, IEntitySnapshotListener
{
    [Property] public string ReplacementTilemap { get; set; }
    /// <summary>Alternating source map IDs and durations in milliseconds.</summary>
    [Property] public ushort[] Frames { get; set; } = [];
    /// <summary>Alternating X and Y pixel offsets from Origin, aligned to the foreground grid.</summary>
    [Property] public ushort[] Cells { get; set; } = [];

    [NotSerializable] private MapAnimationSequence sequence;
    [NotSerializable] private Map[] maps;
    [NotSerializable] private Vector[] positions;
    private bool[] retired;
    private int frame, remaining;

    protected override bool AutomaticallyRetireOffscreen => false;

    /// <summary>Returns absolute foreground positions. Origin, offsets and layout dimensions are all in pixels.</summary>
    public static Vector[] ResolvePositions(Vector origin, ushort[] cells, int width, int height)
    {
        MapAnimationSequence.ValidateCells(cells);
        int left = origin.X.Floor(), top = origin.Y.Floor();
        if (origin.X != left || origin.Y != top || left < 0 || top < 0 ||
            left % Consts.MAP_SIZE != 0 || top % Consts.MAP_SIZE != 0)
            throw new InvalidDataException("Map animation Origin must be on the nonnegative 16-pixel grid.");

        var result = new Vector[cells.Length / 2];
        for (int i = 0; i < result.Length; i++)
        {
            // Check before converting to the world's signed 16.16 coordinates.
            int x = left + cells[2 * i], y = top + cells[2 * i + 1];
            if (x >= width || y >= height || x > short.MaxValue || y > short.MaxValue)
                throw new InvalidDataException($"Map animation cell ({x}, {y}) exceeds the foreground or world coordinate range.");
            result[i] = new Vector(x, y);
        }
        return result;
    }

    private void Prepare()
    {
        if (string.IsNullOrWhiteSpace(ReplacementTilemap))
            throw new InvalidDataException("Map animation requires a ReplacementTilemap.");
        var layout = Engine.World.ForegroundLayout;
        positions = ResolvePositions(Origin, Cells, layout.Width, layout.Height);
        sequence = new MapAnimationSequence(Frames);
        maps = new Map[sequence.Count];
        var resolved = new Dictionary<int, Map>();
        for (int i = 0; i < maps.Length; i++)
        {
            int id = sequence.MapAtFrame(i);
            if (!resolved.TryGetValue(id, out var map))
                resolved.Add(id, map = Engine.ResolveLevelMap(ReplacementTilemap, id));
            if (map == null || i > 0 && map.CollisionData != maps[0].CollisionData)
                throw new InvalidDataException("Map animation requires existing foreground maps with matching collision.");
            maps[i] = map;
        }
    }

    protected override void OnSpawn()
    {
        Prepare();
        frame = 0;
        remaining = sequence.Duration(0);
        retired = new bool[positions.Length];
        base.OnSpawn();
    }

    void IEntitySnapshotListener.OnSnapshotRestored()
    {
        if (!Alive || MarkedToRemove) return;
        // The restored layout already contains both the displayed frame and
        // independent map edits. Rebind its new objects without rewriting cells.
        Prepare();
        if (retired?.Length != positions.Length || (uint)frame >= (uint)maps.Length ||
            remaining <= 0 || remaining > sequence.Duration(frame))
            throw new InvalidDataException("Invalid map animation snapshot.");
    }

    protected override void OnThink()
    {
        base.OnThink();
        AdvanceSequence();
    }

    internal void AdvanceSequence()
    {
        if (!Enabled || MarkedToRemove || Engine.Paused) return;

        var previous = maps[frame];
        sequence.Advance(ref frame, ref remaining);
        var next = maps[frame];
        if (ReferenceEquals(previous, next)) return;

        var layout = Engine.World.ForegroundLayout;
        for (int i = 0; i < positions.Length; i++)
        {
            if (retired[i]) continue;
            // A broken tile or explicit terrain edit owns this placement from
            // now on, even if another frame will later have the same map ID.
            // Temporary geometry sits above the underlay and is left in place.
            if (!ReferenceEquals(layout.GetUnderlyingMap(positions[i]), previous))
                retired[i] = true;
            else
                layout.SetMapLocal(positions[i], next);
        }
    }
}
