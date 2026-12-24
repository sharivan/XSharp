using System;
using System.Collections.Generic;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Functions;

namespace XSharp.Engine.World;

internal interface IWorldPlacement
{
    long PlacementOrder { get; }
    void RebuildGeometry();
    void ReleaseGeometry();
}

public abstract partial class Layout
{
    private sealed class Cover(Map original)
    {
        public Map Underlay = original;
        public readonly List<(Entity Owner, Map Map)> Layers = [];
    }

    private readonly Dictionary<Cell, Cover> covers = [];
    private readonly Dictionary<Entity, Cell[]> footprints = new(ReferenceEqualityComparer.Instance);
    internal readonly List<Sprite> StaticPoses = [];
    private long placementOrder;

    // Match SetMapLocal: edits target the terrain beneath all temporary placements.
    internal Map GetUnderlyingMap(Vector position)
        => covers.TryGetValue(GetMapCellFromPos(position), out var cover) ? cover.Underlay : GetMapFrom(position);

    internal long PlaceGeometry(Entity owner, (Vector Position, Map Map)[] pattern, long order = 0)
    {
        if (footprints.ContainsKey(owner))
            throw new InvalidOperationException("Entity already placed.");
        var cells = new Cell[pattern.Length];
        var unique = new HashSet<Cell>();
        for (int i = 0; i < pattern.Length; i++)
        {
            var (point, map) = pattern[i];
            Cell cell = cells[i] = GetMapCellFromPos(point);
            if (point.X < 0 || point.Y < 0 || point.X >= Width || point.Y >= Height ||
                cell.Row >= MapRowCount || cell.Col >= MapColCount || !unique.Add(cell) || map == null || !ReferenceEquals(GetMapByID(map.ID), map))
                throw new ArgumentException("Invalid world geometry footprint.", nameof(pattern));
        }

        footprints.Add(owner, cells);
        for (int i = 0; i < cells.Length; i++)
        {
            Cell cell = cells[i];
            var (point, map) = pattern[i];
            if (!covers.TryGetValue(cell, out var cover))
                covers.Add(cell, cover = new Cover(GetMapFrom(point)));
            cover.Layers.Add((owner, map));
            WriteLocalMap(point, map);
        }
        if (cells.Length == 0)
            StaticPoses.Add((Sprite) owner);
        placementOrder = System.Math.Max(placementOrder, order);
        return order == 0 ? ++placementOrder : order;
    }

    internal void RemoveGeometry(Entity owner)
    {
        if (!footprints.Remove(owner, out var cells)) return;
        if (cells.Length == 0)
            StaticPoses.Remove((Sprite) owner);
        foreach (Cell cell in cells)
        {
            var cover = covers[cell];
            var layers = cover.Layers;
            bool visible = ReferenceEquals(layers[^1].Owner, owner);
            layers.RemoveAll(layer => ReferenceEquals(layer.Owner, owner));
            if (!visible) continue;
            if (layers.Count == 0) covers.Remove(cell);
            WriteLocalMap(GetMapLeftTop(cell), layers.Count == 0 ? cover.Underlay : layers[^1].Map);
        }
    }

    private void ClearGeometry()
    {
        covers.Clear();
        footprints.Clear();
        StaticPoses.Clear();
        placementOrder = 0;
    }
}
