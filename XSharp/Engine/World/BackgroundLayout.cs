using XSharp.Engine.Entities;
using System.Linq;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Functions;

using Box = XSharp.Math.Fixed.Geometry.Box;

namespace XSharp.Engine.World;

/// <summary>Horizontal repeat period of the first one or two authored background scenes.</summary>
public readonly struct BackgroundRepeat(int sceneColumns)
{
    public int Width => System.Math.Clamp(sceneColumns, 1, 2) * Consts.SCENE_SIZE;

    public FixedSingle Wrap(FixedSingle source)
    {
        var x = source % Width;
        return x < 0 ? x + Width : x;
    }
}

public class BackgroundLayout : Layout
{
    public override Palette Palette => Engine.RenderBackgroundPalette ?? Engine.BackgroundPalette;

    public override ITexture Tilemap => Engine.BackgroundTilemap;

    internal BackgroundLayout(int sceneRowCount, int sceneColCount) : base(sceneRowCount, sceneColCount)
    {
    }

    public override void Render(IRenderTarget target)
    {
    }

    public void Render(int layer) => RenderGrid(this, layer);

    internal static IBackgroundScrollSource FindScroll()
    {
        // A scripted scenery transition may temporarily take over ordinary camera following.
        IBackgroundScrollSource scroll = null;
        foreach (var entity in Engine.Entities)
        {
            if (!entity.Alive || entity.MarkedToRemove || entity is not IBackgroundScrollSource { ControlsBackground: true } source ||
                Engine.IsInterfaceEntity(entity))
                continue;
            scroll = source;
            if (source is not XSharp.Engine.Entities.Logical.BackgroundFollow) break;
        }
        return scroll;
    }

    // $00:E07B..E08E shifts the camera before adding the signed
    // offsets. Only aligned pages can use this direct projection.
    // Displaced pages have their own tracking state.
    internal static Vector? X2DirectPosition(Checkpoint checkpoint, Vector screenLT)
    {
        if (checkpoint.Scroll != 0 || Engine.CurrentGame != Content.OriginalGame.X2 ||
            Engine.CurrentLevelPackage?.NativeControllersEnabled == false ||
            checkpoint.BackgroundPos != checkpoint.CameraPos.Scale(0.5f).RoundToFloor() + checkpoint.ForceBackground)
            return null;
        return screenLT.Scale(0.5f).RoundToFloor() + checkpoint.ForceBackground;
    }

    internal static void RenderGrid(Layout grid, int layer) => RenderGrid(grid, layer, FindScroll());

    internal static void RenderGrid(Layout grid, int layer, IBackgroundScrollSource scroll, int extraX = 0)
    {
        if (scroll?.BackgroundVisible == false) return;
        if (!grid.Visible || layer == 0 && !grid.DownLayerVisible || layer == 1 && !grid.UpLayerVisible || grid.Tilemap == null || grid.Palette == null) return;
        Checkpoint checkpoint = Engine.CurrentCheckpoint;
        if (checkpoint == null)
            return;

        var camera = Engine.Camera;
        if (camera == null)
            return;

        Vector screenLT = camera.LeftTop;
        Vector screenRB = camera.RightBottom;
        Vector backgroundPos = checkpoint.BackgroundPos;

        Vector screenDelta;
        if (scroll != null)
            screenDelta = screenLT - scroll.BackgroundCameraPosition;
        else if (X2DirectPosition(checkpoint, screenLT) is { } direct)
            screenDelta = screenLT - direct;
        else
            screenDelta = (checkpoint.Scroll & 0x2) != 0 ? Vector.NULL_VECTOR : (screenLT + checkpoint.CameraPos).Scale(0.5f) - backgroundPos;

        int? residentRow = scroll?.RepeatingSceneRow;
        bool repeat = residentRow.HasValue || (scroll?.RepeatHorizontally ?? (checkpoint.Scroll & 0x10) != 0);
        screenDelta += Engine.BackgroundShakeCorrection;
        screenDelta -= (extraX, 0);
        if (residentRow is int sourceRow)
        {
            if ((uint)sourceRow >= (uint)grid.SceneRowCount) return;
            // Keep destination coordinates continuous through either edge.
            // Only the source row repeats. The camera can span two copies.
            var top = screenLT.Y - Consts.WORLD_OFFSET.Y;
            screenDelta = new Vector(screenDelta.X, top - new BackgroundRepeat(1).Wrap(top - screenDelta.Y));
        }
        if (repeat)
        {
            if (grid.SceneColCount == 0) return;
            // Normalize before cell lookup so scrolling or shaking left of zero draws the previous page.
            var period = new BackgroundRepeat(grid.SceneColCount);
            screenDelta = new Vector(screenLT.X - period.Wrap(screenLT.X - screenDelta.X), screenDelta.Y);
        }

        Cell start = GetSceneCellFromPos(screenLT - screenDelta);
        Cell end = GetSceneCellFromPos(screenRB - screenDelta);

        for (int col = start.Col; col <= end.Col + 1; col++)
        {
            if (col < 0)
                continue;

            if (!repeat && col >= grid.SceneColCount)
                continue;

            int bkgCol = repeat ? col % System.Math.Min(2, grid.SceneColCount) : col;

            for (int row = start.Row; row <= end.Row + 1; row++)
            {
                int bkgRow = residentRow ?? row;
                if (bkgRow < 0 || bkgRow >= grid.SceneRowCount)
                    continue;

                Scene scene = grid[bkgRow, bkgCol];
                if (scene != null)
                {
                    Vector sceneLT = GetSceneLeftTop(row, col);
                    Box sceneBox = GetSceneBoundingBoxFromPos(sceneLT);
                    scene.RenderLayer(layer, grid.Tilemap, grid.Palette, grid.FadingControl, sceneBox + screenDelta);
                }
            }
        }
    }
}
