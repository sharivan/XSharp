using System;
using XSharp.Engine.Entities;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

/// <summary>The encounter holds BG2 off the main screen. Its second
/// screen contributes to the actor while $00C1 is set.</summary>
public interface IX1ChameleonSubscreen : IBackgroundScrollSource
{
    bool UsesSubscreen { get; }
    bool BlackPalette { get; }
    byte DistortionPhase { get; }
}

internal sealed class X1ChameleonSubscreen : IBackgroundScrollSource
{
    public bool ControlsBackground => true;
    public bool RepeatHorizontally => false;
    public Vector BackgroundCameraPosition { get; set; }

    // $88:8D2F publishes seven 32-line indirect records. All restart
    // at the same phase of the signed BG2 horizontal scroll period.
    internal static int Offset(int row, int phase)
    {
        int sample = (row + phase) & 31;
        int magnitude = (sample & 15) switch
        {
            >= 5 and <= 10 => 2,
            >= 2 and <= 13 => 1,
            _ => 0
        };
        return sample < 16 ? magnitude : -magnitude;
    }

    internal static void Composite(Span<int> body, ReadOnlySpan<int> bg2, int width, int height,
        int viewWidth, int viewHeight, int phase)
    {
        if (width <= 0 || height <= 0 || viewWidth <= 0 || viewHeight <= 0 ||
            body.Length != checked(width * height) || bg2.Length != body.Length)
            throw new ArgumentException("Invalid Chameleon subscreen extent.");

        for (int y = 0; y < height; y++)
        {
            int row = (2 * y + 1) * viewHeight / (2 * height);
            int shift = (int)System.Math.Round(Offset(row, phase) * (double)width / viewWidth,
                MidpointRounding.AwayFromZero);
            for (int x = 0; x < width; x++)
            {
                int i = y * width + x;
                uint main = (uint)body[i];
                if ((main >> 24) == 0 || (uint)(x + shift) >= width) continue;
                uint sub = (uint)bg2[i + shift];
                if ((sub >> 24) == 0) continue;
                // CGADSUB=$10, CGWSEL=$02. Full five-bit addition on
                // the opaque pose, with independent saturation per channel.
                uint Channel(int bit)
                {
                    uint sum = System.Math.Min(31u, ((main >> bit) & 31) + ((sub >> bit) & 31));
                    return sum << 3 | sum >> 2;
                }
                body[i] = unchecked((int)((main & 0xFF000000u) | Channel(19) << 16 | Channel(11) << 8 | Channel(3)));
            }
        }
    }
}

public abstract partial class BaseEngine
{
    private readonly X1ChameleonSubscreen chameleonPage = new();

    private bool DrawChameleonSubscreen(Sprite sprite, IX1ChameleonSubscreen source)
    {
        // A nested foreground blend already owns these targets. The
        // published encounter rooms disable that blend before admission.
        var grid = World.BackgroundLayout;
        if (Editing || snesPass == null || ActiveLayerBlend() != null || !drawBackground ||
            !GameplayLayerVisible("background") || !grid.Visible || grid.Tilemap == null || grid.Palette == null)
            return source.BlackPalette;

        bool native = blendPass != null && Camera.Width == blendPass.Width && Camera.Height == blendPass.Height;
        var pass = native ? blendPass : snesPass;
        var background = native ? blendPixels : snesPixels;
        var body = objectPixels.Length == background.Length ? objectPixels : fullSizeObjects ??= new int[background.Length];
        try
        {
            SetRenderTarget(0, pass.RenderTarget);
            Clear(Color.Transparent);
            DrawingLogicalActors = native;
            sprite.Render(this);
            DrawingLogicalActors = false;
            ReadSnesColorPixels(pass, body);

            Clear(Color.Transparent);
            chameleonPage.BackgroundCameraPosition = source.BackgroundCameraPosition;
            for (int layer = 0; layer < 2; layer++)
                global::XSharp.Engine.World.BackgroundLayout.RenderGrid(grid, layer, chameleonPage);
            ReadSnesColorPixels(pass, background);
        }
        finally
        {
            DrawingLogicalActors = false;
            SetRenderTarget(0, stageTexture.RenderTarget);
        }
        X1ChameleonSubscreen.Composite(body, background, pass.Width, pass.Height, Camera.Width.Floor(),
            Camera.Height.Floor(), source.DistortionPhase);
        UploadSnesPixels(native ? blendUpload : snesUpload, body);
        return true;
    }
}
