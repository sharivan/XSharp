using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Functions;

using Box = XSharp.Math.Fixed.Geometry.Box;

namespace XSharp.Engine.World;

public class BackgroundLayout : Layout
{
    public override Palette Palette => Engine.BackgroundPalette;

    public override ITexture Tilemap => Engine.BackgroundTilemap;

    internal BackgroundLayout(int sceneRowCount, int sceneColCount) : base(sceneRowCount, sceneColCount)
    {
    }

    public override void Render(IRenderTarget target)
    {
    }

    public void Render(int layer) => RenderGrid(this, layer);

    internal static void RenderGrid(Layout grid, int layer)
    {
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

        Vector screenDelta = (checkpoint.Scroll & 0x2) != 0 ? Vector.NULL_VECTOR : (screenLT + checkpoint.CameraPos).Scale(0.5f) - backgroundPos;

        Cell start = GetSceneCellFromPos(screenLT - screenDelta);
        Cell end = GetSceneCellFromPos(screenRB - screenDelta);

        for (int col = start.Col; col <= end.Col + 1; col++)
        {
            if (col < 0)
                continue;

            if ((checkpoint.Scroll & 0x10) == 0 && col >= grid.SceneColCount)
                continue;

            int bkgCol = (checkpoint.Scroll & 0x10) != 0 ? col % System.Math.Min(2, grid.SceneColCount) : col;

            for (int row = start.Row; row <= end.Row + 1; row++)
            {
                if (row < 0 || row >= grid.SceneRowCount)
                    continue;

                Scene scene = grid[row, bkgCol];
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