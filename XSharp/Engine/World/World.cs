using System;
using System.Collections.Generic;

using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;

using static XSharp.Engine.Consts;

using Box = XSharp.Math.Fixed.Geometry.Box;

namespace XSharp.Engine.World;

public partial class World : IDisposable
{
    public const int TILEMAP_WIDTH = 32 * MAP_SIZE;
    public const int TILEMAP_HEIGHT = 32 * MAP_SIZE;

    public const float TILE_FRAC_SIZE = 1f / 64;

    public static readonly Vector TILE_SIZE_VECTOR = new(TILE_SIZE, TILE_SIZE);
    public static readonly Vector TILE_FRAC_SIZE_VECTOR = new(TILE_FRAC_SIZE, TILE_FRAC_SIZE);

    public static BaseEngine Engine => BaseEngine.Engine;

    private PixelCollisionChecker collisionChecker;

    public ForegroundLayout ForegroundLayout
    {
        get;
    }

    public BackgroundLayout BackgroundLayout
    {
        get;
    }

    internal World(int sceneRowCount, int sceneColCount)
        : this(sceneRowCount, sceneColCount, sceneRowCount, sceneColCount)
    {
    }

    internal World(int foregroundSceneRowCount, int foregroundSceneColCount, int backgroundSceneRowCount, int backgroundSceneColCount)
    {
        ForegroundLayout = new ForegroundLayout(foregroundSceneRowCount, foregroundSceneColCount);
        BackgroundLayout = new BackgroundLayout(backgroundSceneRowCount, backgroundSceneColCount);

        collisionChecker = new PixelCollisionChecker();
    }

    public List<DecorativeLayout> DecorativeLayers { get; } = [];

    public void Clear()
    {
        ClearDecorativeLayers();
        ForegroundLayout.Visible = ForegroundLayout.DownLayerVisible = ForegroundLayout.UpLayerVisible = true;
        BackgroundLayout.Visible = BackgroundLayout.DownLayerVisible = BackgroundLayout.UpLayerVisible = true;
        ForegroundLayout.Clear();
        BackgroundLayout.Clear();
    }

    internal void ClearDecorativeLayers()
    {
        foreach (var layer in DecorativeLayers) { layer.Clear(); layer.ReleaseGraphics(); }
        DecorativeLayers.Clear();
    }

    public void Dispose()
    {
        try
        {
            Clear();
        }
        finally
        {
            GC.SuppressFinalize(this);
        }
    }

    public void RenderBackground(int layer) => RenderBackground(layer, BackgroundLayout.FindScroll());

    internal void RenderBackground(int layer, IBackgroundScrollSource scroll)
    {
        if (scroll?.TryDrawBackground(layer) != true &&
            (scroll is not Entities.Logical.X3BeetleSky sky || !Engine.DrawBeetleScenery(layer, sky)) &&
            (scroll is not X2OstrichBands bands || !Engine.DrawOstrichBands(layer, bands)))
            BackgroundLayout.RenderGrid(BackgroundLayout, layer, scroll);
        foreach (var extra in DecorativeLayers)
            if (extra.Background && extra.AboveActors == (layer == 1)) extra.Render(Engine);
    }

    public void RenderForeground(int layer)
    {
        ForegroundLayout.Render(layer);
        foreach (var extra in DecorativeLayers)
            if (!extra.Background && extra.AboveActors == (layer == 1)) extra.Render(Engine);
    }

    internal void OnFrame()
    {
        ForegroundLayout.OnFrame();
        BackgroundLayout.OnFrame();
        foreach (var extra in DecorativeLayers) extra.OnFrame();
    }

    internal void Tessellate()
    {
        ForegroundLayout.Tesselate();
        BackgroundLayout.Tesselate();
        foreach (var extra in DecorativeLayers) extra.Tesselate();
    }

    internal void OnDisposeDevice()
    {
        ForegroundLayout.OnDisposeDevice();
        BackgroundLayout.OnDisposeDevice();
        foreach (var extra in DecorativeLayers) extra.OnDisposeDevice();
    }

    public CollisionFlags GetCollisionFlags(Box collisionBox, CollisionFlags ignore = CollisionFlags.NONE, bool checkWithWorld = true, bool checknWithSolidSprites = false, params Sprite[] ignoreSprites)
    {
        collisionChecker.Setup(collisionBox, ignore, checkWithWorld, checknWithSolidSprites, false, ignoreSprites);
        return collisionChecker.GetCollisionFlags();
    }

    public CollisionFlags GetCollisionFlags(Box collisionBox, EntitySet<Sprite> ignoreSprites, CollisionFlags ignore = CollisionFlags.NONE, bool checkWithWorld = true, bool checknWithSolidSprites = false)
    {
        collisionChecker.Setup(collisionBox, ignore, ignoreSprites, checkWithWorld, checknWithSolidSprites, false);
        return collisionChecker.GetCollisionFlags();
    }

    public CollisionFlags GetCollisionFlags(Box collisionBox, BitSet ignoreSprites, CollisionFlags ignore = CollisionFlags.NONE, bool checkWithWorld = true, bool checknWithSolidSprites = false)
    {
        collisionChecker.Setup(collisionBox, ignore, ignoreSprites, checkWithWorld, checknWithSolidSprites, false);
        return collisionChecker.GetCollisionFlags();
    }

    public IEnumerable<CollisionPlacement> GetCollisionPlacements(Box collisionBox, CollisionFlags ignore = CollisionFlags.NONE, bool checkWithWorld = true, bool checknWithSolidSprites = false, params Sprite[] ignoreSprites)
    {
        collisionChecker.Setup(collisionBox, ignore, checkWithWorld, checknWithSolidSprites, true, ignoreSprites);
        collisionChecker.GetCollisionFlags();
        return collisionChecker.Placements;
    }

    public IEnumerable<CollisionPlacement> GetCollisionPlacements(Box collisionBox, EntitySet<Sprite> ignoreSprites, CollisionFlags ignore = CollisionFlags.NONE, bool checkWithWorld = true, bool checknWithSolidSprites = false)
    {
        collisionChecker.Setup(collisionBox, ignore, ignoreSprites, checkWithWorld, checknWithSolidSprites, true);
        collisionChecker.GetCollisionFlags();
        return collisionChecker.Placements;
    }

    public IEnumerable<CollisionPlacement> GetCollisionPlacements(Box collisionBox, BitSet ignoreSprites, CollisionFlags ignore = CollisionFlags.NONE, bool checkWithWorld = true, bool checknWithSolidSprites = false)
    {
        collisionChecker.Setup(collisionBox, ignore, ignoreSprites, checkWithWorld, checknWithSolidSprites, true);
        collisionChecker.GetCollisionFlags();
        return collisionChecker.Placements;
    }
}