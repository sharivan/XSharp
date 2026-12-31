using XSharp.Engine.Content;
using XSharp.Graphics.Snes;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private NativeObjectArt.Frame zeroMenuPose;
    private bool drawZeroMenuPose;

    // $00:CDC2 selects pose zero of group $4A, attribute $22,
    // independently of X's armor. The other two equipment screens
    // have the same pose anchor shifted with the avatar column.
    private void DrawZeroMenuPose()
    {
        if (zeroMenuPose is not { } pose) return;
        var (x, y) = PauseMenu.SourceGame switch
        {
            OriginalGame.X1 => (128, 160),
            OriginalGame.X2 => (208, 33),
            _ => (208, 49)
        };
        for (int row = 0; row < pose.Height; row++)
        for (int column = 0; column < pose.Width; column++)
        {
            int px = x - pose.X + column, py = y - pose.Y + row;
            if ((uint)px >= 256 || (uint)py >= 224) continue;
            int color = pose.Pixels[row * pose.Width + column];
            if (color == 0) continue;
            ushort word = (ushort)((color >> 19 & 31) | (color >> 11 & 31) << 5 | (color >> 3 & 31) << 10);
            nativePausePixels[py * 256 + px] = SnesTileRenderer.Color(word);
        }
    }
}
