using System;
using System.Collections.Generic;
using XSharp.Engine.Collision;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Consts;

namespace XSharp.Engine.Entities;

public abstract partial class Sprite : IWorldPlacement
{
    long IWorldPlacement.PlacementOrder => PlacementOrder;
    void IWorldPlacement.RebuildGeometry() => RebuildGeometry();
    void IWorldPlacement.ReleaseGeometry() => ReleaseGeometry();
    [Property] public bool StartAsWorldGeometry { get; set; }
    // Row major, anchored at the cell containing Origin + WorldMapOffset.
    // 65535 leaves a hole. An omitted pattern keeps the sprite pose.
    [Property] public ushort[] WorldMaps { get; set; }
    [Property] public int WorldMapColumns { get; set; } = 1;
    [Property] public Vector WorldMapOffset { get; set; }
    public bool IsWorldGeometry => PlacementOrder != 0;
    internal long PlacementOrder { get; private set; }
    private CollisionData restoredCollision;
    private int[] placedMaps;
    private int placedColumns;
    private Vector placedOrigin;
    internal Box[] PlacedBoxes { get; private set; }

    [Output("OnMovedToWorld")] public event EntityEvent MovedToWorld;
    [Output("OnRestoredFromWorld")] public event EntityEvent RestoredFromWorld;

    [Input] public void MakeSolid() => SetSpriteCollision(CollisionData.SOLID);
    [Input] public void MakeNonSolid() => SetSpriteCollision(CollisionData.NONE);

    private void SetSpriteCollision(CollisionData value)
    {
        if (IsWorldGeometry) restoredCollision = value;
        else CollisionData = value;
    }

    [Input]
    public void MoveToWorld()
    {
        if (IsWorldGeometry || !Alive || MarkedToRemove || Engine.IsInterfaceEntity(this)) return;
        if (WorldMaps is { Length: > 0 } ids)
        {
            if (WorldMapColumns <= 0 || ids.Length % WorldMapColumns != 0 || Array.TrueForAll(ids, id => id == ushort.MaxValue))
                throw new ArgumentException("WorldMaps requires complete rows and at least one map.");
            placedMaps = Array.ConvertAll(ids, id => id == ushort.MaxValue ? -1 : Engine.ResolveLevelMap("ForegroundTilemap", id).ID);
            placedOrigin = Origin + WorldMapOffset;
            placedColumns = WorldMapColumns;
        }
        else
        {
            placedMaps = null;
            PlacedBoxes = new Box[HitboxPartCount];
            for (int i = 0; i < PlacedBoxes.Length; i++)
                PlacedBoxes[i] = GetHitboxPart(i).RoundOriginToFloor();
        }
        restoredCollision = CollisionData;
        RebuildGeometry();
        CollisionData = CollisionData.NONE;
        MovedToWorld?.Invoke(this);
    }

    internal void RebuildGeometry()
    {
        var layout = Engine.World.ForegroundLayout;
        var pattern = new List<(Vector, Map)>();
        if (placedMaps != null)
            for (int i = 0; i < placedMaps.Length; i++)
                if (placedMaps[i] >= 0)
                    pattern.Add((placedOrigin + (i % placedColumns * MAP_SIZE, i / placedColumns * MAP_SIZE),
                        layout.GetMapByID(placedMaps[i])));
        PlacementOrder = layout.PlaceGeometry(this, pattern.ToArray(), PlacementOrder);
    }

    [Input]
    public void RestoreFromWorld()
    {
        if (!IsWorldGeometry) return;
        ReleaseGeometry();
        RestoredFromWorld?.Invoke(this);
    }

    internal void ReleaseGeometry()
    {
        if (!IsWorldGeometry) return;
        Engine.World?.ForegroundLayout.RemoveGeometry(this);
        PlacementOrder = 0;
        CollisionData = restoredCollision;
        PlacedBoxes = null;
        placedMaps = null;
    }
}
