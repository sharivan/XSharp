using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Enemies;
using XSharp.Graphics;

namespace XSharp.Objects.X2;

/// <summary>Trimmed, right-facing cells from the two supplied sheets.
/// The pivots mirror the source group $22. The mounted sheet has extra
/// height above the handlebars and keeps the same hull pivot.</summary>
internal static class RideChaserVisuals
{
    internal const string Sheet = "X2 Cheval";
    internal const string Flash = Sheet + " Flash";
    private readonly record struct Cell(int Left, int Top, int Width, int Height, int X, int Y);

    // Assembly 0, 1, 2, 25, 50, 49, 14, 15, 16, 17, 18.
    private static readonly Cell[] Empty =
    [
        new(8, 29, 51, 26, 23, 14), new(64, 18, 51, 36, 24, 25), new(120, 18, 51, 36, 23, 25),
        new(8, 115, 53, 26, 23, 14), new(66, 105, 52, 36, 24, 25), new(123, 104, 51, 37, 23, 26),
        new(8, 67, 46, 27, 19, 13), new(57, 67, 36, 27, 8, 12), new(98, 65, 29, 27, 11, 14),
        new(132, 65, 29, 27, 16, 14), new(166, 68, 46, 24, 27, 13)
    ];
    private static readonly Cell[] Mounted =
    [
        new(172, 131, 51, 41, 23, 29), new(61, 128, 51, 44, 24, 33), new(2, 125, 51, 47, 23, 36),
        new(1, 185, 53, 41, 23, 29), new(58, 182, 52, 44, 24, 33), new(171, 179, 51, 47, 23, 36),
        new(2, 236, 46, 43, 19, 29), new(53, 240, 36, 39, 8, 24), new(98, 243, 29, 36, 11, 23),
        new(133, 243, 29, 36, 16, 23), new(217, 239, 46, 40, 27, 29)
    ];
    // Selectors $21 and $1E, including the different pivots of the
    // matching launch-end and flight silhouettes (31 and 36).
    private static readonly Cell[] Rounds =
    [
        new(543, 93, 6, 7, 3, 3), new(554, 88, 14, 16, 3, 8), new(573, 92, 15, 8, 3, 4),
        new(591, 88, 16, 15, -1, 8), new(622, 91, 10, 11, 2, 5), new(637, 88, 14, 16, 7, 7),
        new(656, 88, 15, 15, 8, 7), new(676, 88, 16, 15, 8, 7), new(697, 89, 14, 13, 7, 6)
    ];
    // Group $22 assemblies 3,4,5 and 37,38. Their pivots are off
    // the cell because the controller copies the vehicle origin.
    private static readonly Cell[] Trail =
    [
        new(394, 93, 8, 7, 30, -4), new(406, 92, 8, 8, 32, -1), new(418, 93, 7, 6, 34, -1),
        new(438, 89, 14, 16, 40, 6), new(458, 82, 23, 29, 48, 12)
    ];

    internal static int Image(int pose, bool occupied) => pose + (occupied ? Empty.Length : 0);

    internal static void Precache(BaseEngine engine)
    {
        if (engine.GetSpriteSheetByName(Sheet) != null) return;
        var source = typeof(RideChaserVisuals).Assembly;
        using var hull = engine.CreateImageTextureFromEmbeddedResource(source, "Objects.Cheval.png");
        using var rider = engine.CreateImageTextureFromEmbeddedResource(source, "Objects.RideChaser.png");
        var colors = new List<Color> { Color.Transparent };
        var seen = new HashSet<int>();
        Read(hull, Empty, 0x9C8060);
        Read(hull, Rounds, 0x506050);
        Read(hull, Trail, 0x506050);
        Read(rider, Mounted, 0x00FF00);
        var sheet = engine.CreateSpriteSheet(Sheet, false, true);
        sheet.CurrentPalette = engine.PrecachePalette(Sheet, colors.ToArray());
        // The first fifteen opaque entries belong to the empty hull. Map
        // their sheet order to $85:B500 before selecting OBJ 0 ($85:B240).
        // Retain the extra colors used by the legacy combined pilot.
        ReadOnlySpan<byte> hullIndices = [15, 3, 6, 1, 2, 7, 11, 12, 10, 13, 5, 14, 4, 9, 8];
        for (int i = 0; i < hullIndices.Length; i++)
            colors[i + 1] = Enemy.FLASHING_PALETTE[hullIndices[i]];
        engine.PrecachePalette(Flash, colors.ToArray());
        var bodies = sheet.AddFrameSquence("Original");
        sheet.CurrentTexture = hull;
        foreach (var c in Empty) bodies.AddFrame(c.X, c.Y, c.Left, c.Top, c.Width, c.Height);
        var shots = sheet.AddFrameSquence("Shot");
        foreach (var c in Rounds) shots.AddFrame(c.X, c.Y, c.Left, c.Top, c.Width, c.Height);
        var trail = sheet.AddFrameSquence("Trail");
        foreach (var c in Trail) trail.AddFrame(c.X, c.Y, c.Left, c.Top, c.Width, c.Height);
        sheet.CurrentTexture = rider;
        foreach (var c in Mounted) bodies.AddFrame(c.X, c.Y, c.Left, c.Top, c.Width, c.Height);
        sheet.ReleaseCurrentTexture();

        void Read(ITexture texture, Cell[] cells, int background)
        {
            var data = texture.LockRectangle();
            try
            {
                foreach (var cell in cells)
                {
                    if (cell.Left + cell.Width > texture.Width || cell.Top + cell.Height > texture.Height)
                        throw new InvalidDataException("Cheval frame outside its source sheet.");
                    for (int row = cell.Top; row < cell.Top + cell.Height; row++)
                    for (int x = cell.Left; x < cell.Left + cell.Width; x++)
                    {
                        int pixel = Marshal.ReadInt32(data.DataPointer, row * data.Pitch + 4 * x);
                        if ((pixel & 0xFFFFFF) != background && seen.Add(pixel)) colors.Add(Color.FromBgra(pixel));
                    }
                }
            }
            finally { texture.UnlockRectangle(); }
        }
    }
}
