using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;

namespace XSharp.Objects.X2;

/// <summary>The five mounted X images in groups $00/$18 and the
/// matching fixed-slot armor components. X controls the facing.</summary>
public static class RideChaserPilot
{
    private const string Sheet = "X2.RideChaserPilot";
    private const int FirstImage = 104, Images = 5;

    public static void Precache(BaseEngine engine)
    {
        if (engine.GetSpriteSheetByName(Sheet) != null) return;
        engine.PrecacheObjectBank("Objects/X2/RideChaserPilot.bin", [Sheet], 0, 5 * Images, 0,
            64, 64, 1, 96, typeof(RideChaserPilot).Assembly, mirrorHorizontally: true);
    }

    public static PlayerPoseOverlay? Select(BaseEngine engine, int image)
    {
        int frame = image - FirstImage;
        if ((uint)frame >= Images || engine.GetSpriteSheetByName(Sheet)?.FrameCount != 5 * Images)
            return null;

        var equipment = engine.PlayerArmorEquipment;
        bool Equipped(ArmorParts slot) => equipment.Get(slot)?.Game == OriginalGame.X2;
        return new(Sheet, frame + (Equipped(ArmorParts.Helmet) ? Images : 0),
            Equipped(ArmorParts.Arms) ? 2 * Images + frame : null,
            Equipped(ArmorParts.Legs) ? 3 * Images + frame : null,
            Equipped(ArmorParts.Body) ? 4 * Images + frame : null);
    }
}
