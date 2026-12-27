using System.Runtime.InteropServices;
using XSharp.Engine.Graphics;
using XSharp.Graphics;

namespace XSharp.Objects.X2;

/// <summary>Image bindings for the supplied Rabbit Ride Armor sheet. The authored
/// cells face right. The script images from assembly $1E face left, so each
/// trimmed cell keeps the mirrored native pivot, including the open cockpit.</summary>
public static class RabbitRideArmorVisuals
{
    public const string SheetName = "XSharp.Objects.X2.RabbitRideArmor";
    public const string SequenceName = "Original";
    internal const string ImagePath = "Objects.RabbitRideArmor.png";
    public const string ResourceName = "XSharp.Objects.X2.Assets." + ImagePath;
    public const int BackgroundRgb = 0x9C8060;
    public const int IdleImage = 26;
    private const int NativeImageCount = 36;
    public const int FrameCount = NativeImageCount + 2;

    public readonly record struct Frame(int X, int Y, int Width, int Height, int PivotX, int PivotY);
    public static Frame Idle => Frames[IdleImage];

    // Source rectangles are from the original rows at the left of the sheet.
    // The alternate edits on the right and the captions are outside every cell.
    private static readonly Frame[] Frames =
    [
        // Standing
        new(209, 13, 62, 55, 29, 28),

        // Walking
        new(8, 78, 62, 58, 29, 31),
        new(75, 79, 62, 57, 29, 30),
        new(142, 80, 62, 56, 29, 29),
        new(209, 79, 62, 57, 29, 30),
        new(276, 78, 62, 58, 29, 31),
        new(343, 79, 62, 57, 29, 30),
        new(410, 80, 62, 56, 29, 29),
        new(477, 79, 62, 57, 29, 30),

        // Ground punch
        new(12, 285, 51, 55, 25, 28),
        new(68, 285, 74, 55, 25, 28),
        new(147, 285, 76, 55, 24, 28),

        // Jump and landing
        new(8, 146, 62, 65, 29, 29),
        new(149, 154, 62, 57, 29, 30),
        new(283, 158, 62, 53, 29, 26),
        new(350, 157, 62, 54, 29, 27),

        // Air punch
        new(12, 350, 51, 65, 24, 29),
        new(68, 351, 74, 64, 24, 28),
        new(147, 351, 76, 64, 23, 28),

        // Dash
        new(8, 221, 62, 54, 28, 27),
        new(75, 222, 62, 53, 26, 26),

        // Dash punch
        new(12, 425, 51, 53, 22, 26),
        new(68, 425, 74, 53, 21, 26),
        new(147, 425, 75, 53, 20, 26),

        // Boarding and settling, ending with the open cockpit
        new(142, 12, 62, 56, 32, 29),
        new(75, 16, 62, 52, 35, 25),
        new(8, 22, 62, 46, 38, 19),

        // Charging in place and while dashing
        new(8, 489, 62, 52, 26, 25),
        new(75, 489, 61, 52, 26, 25),
        new(141, 619, 62, 52, 26, 25),
        new(8, 619, 62, 52, 26, 25),

        // Charged releases
        new(353, 556, 75, 53, 21, 26),
        new(433, 556, 74, 53, 21, 26),
        new(274, 682, 74, 53, 21, 26),
        new(353, 682, 75, 53, 21, 26),
        new(433, 682, 74, 53, 21, 26),

        // Thrust companions for airborne image 12 and release image 30
        new(75, 146, 64, 65, 31, 29),
        new(75, 557, 67, 52, 31, 25),
    ];

    // $03:85ED, $03:867B and $03:871E request effect $12 independently of
    // the body script. Use the matching combined cells only on that request.
    public static int FrameIndex(int image, bool thrust) => image switch
    {
        12 when thrust => NativeImageCount,
        30 when thrust => NativeImageCount + 1,
        >= 0 and < NativeImageCount => image,
        _ => throw new ArgumentOutOfRangeException(nameof(image))
    };

    public static void RegisterFrames(SpriteSheet sheet)
    {
        var sequence = sheet.AddFrameSquence(SequenceName);
        foreach (var cell in Frames)
            sequence.AddFrame(cell.PivotX, cell.PivotY, cell.X, cell.Y, cell.Width, cell.Height, 1);
    }

    /// <summary>Read the two palette strips on the supplied sheet. Skipping
    /// column zero makes the opaque background map to transparent index zero.</summary>
    public static Color[] ReadPalette(ITexture texture)
    {
        if (texture.Width < 1460 || texture.Height < 950)
            throw new InvalidDataException("Rabbit Ride Armor atlas is missing its palette strips.");

        var data = texture.LockRectangle();
        try
        {
            if (data.DataPointer == IntPtr.Zero || data.Pitch < 1460 * sizeof(int))
                throw new InvalidDataException("Expected a BGRA Rabbit Ride Armor atlas.");

            Color Swatch(int column, int y) => Color.FromBgra(Marshal.ReadInt32(data.DataPointer,
                checked(y * data.Pitch + (78 + 7 * column) * sizeof(int))));

            if ((Swatch(0, 859).ToBgra() & 0xFFFFFF) != BackgroundRgb ||
                (Swatch(0, 920).ToBgra() & 0xFFFFFF) != BackgroundRgb)
                throw new InvalidDataException("Rabbit Ride Armor atlas background does not match its palette strips.");

            var colors = new Color[31];
            colors[0] = Color.Transparent;
            for (int i = 1; i < 16; i++)
            {
                colors[i] = Swatch(i, 859);
                colors[15 + i] = Swatch(i, 920);
            }
            return colors;
        }
        finally
        {
            texture.UnlockRectangle();
        }
    }
}
