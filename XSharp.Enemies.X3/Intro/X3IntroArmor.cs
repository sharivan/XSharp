using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;

namespace XSharp.Enemies.X3;

/// <summary>The flight and both fixed actors share the same equipment pages.
/// A costume follows X's inventory even while the active player is Zero.</summary>
internal static class X3IntroArmor
{
    private const string Sheet = "X3.Opening.Armor";
    // Pose cells in IntroArmor.bin, in the order of FlightX and CapturedX.
    // $33 images 42 and 43 share the $00 images 51 and 52.
    private static ReadOnlySpan<byte> Flight => [0, 3, 4, 5, 6, 7, 8, 9, 10];
    private static ReadOnlySpan<byte> Captive => [0, 1, 2, 11, 12, 13, 14, 15, 16, 17, 11, 12, 4];

    internal static void Precache(BaseEngine engine)
    {
        if (engine.GetSpriteSheetByName(Sheet) == null)
            engine.PrecacheObjectBank("Objects/X3/IntroArmor.bin", [Sheet], 0, 18 * 4, 0, 64, 96, 1, 128,
                typeof(X3IntroScene).Assembly, mirrorHorizontally: true);
    }

    internal static PlayerPoseOverlay Pose(BaseEngine engine, string sheet, int image)
    {
        var parts = engine.PlayerArmorParts;
        if (parts == ArmorParts.None || engine.GetSpriteSheetByName(Sheet) == null)
            return new(sheet, image) { UseSheetPalette = true };

        // The helmet replaces the base. The other three layers are independent.
        // Visiting pilots keep their slot selection in these X3-only poses.
        int start = 4 * (sheet == Mac.CapturedSheet ? Captive[image] : Flight[image]);
        bool helmet = (parts & ArmorParts.Helmet) != 0;
        return new(helmet ? Sheet : sheet, helmet ? start : image,
            (parts & ArmorParts.Arms) != 0 ? start + 1 : null,
            (parts & ArmorParts.Legs) != 0 ? start + 2 : null,
            (parts & ArmorParts.Body) != 0 ? start + 3 : null)
        {
            ArmsSheet = Sheet, LegsSheet = Sheet, BodySheet = Sheet,
            UseSheetPalette = true, UseX3HyperChipPalette = true
        };
    }
}
