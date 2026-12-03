using XSharp.Engine.Games;

namespace XSharp.Engine.Players;

/// <summary>Optional X1-only atlas bindings. Loading these assets does not load
/// X2/X3 data packages or imply that the complete X1 world scene is enabled.</summary>
internal static class X1CapsulePresentation
{
    internal static string OverlayName(ArmorParts part) => part switch
    {
        ArmorParts.Helmet => "ArmorCapsuleHelmetOverlayX1", ArmorParts.Arms => "ArmorCapsuleArmsOverlayX1",
        ArmorParts.Body => "ArmorCapsuleBodyOverlayX1", ArmorParts.Legs => "ArmorCapsuleLegsOverlayX1",
        _ => throw new System.ArgumentOutOfRangeException(nameof(part))
    };
    internal static int OverlayAssembly(ArmorParts part) => part switch
    {
        ArmorParts.Helmet => 0x1E, ArmorParts.Arms => 0x82, ArmorParts.Body => 0x3D, ArmorParts.Legs => 0x35,
        _ => throw new System.ArgumentOutOfRangeException(nameof(part))
    };
    internal static string OverlayKey(ArmorParts part) => "X1/Capsule/" + OverlayName(part);
    internal static void PrecacheOverlay(BaseEngine engine, ArmorParts part)
        => CapsuleAtlasPresentation.Precache(engine, OverlayName(part), OverlayKey(part), OverlayAssembly(part), 31, true, "X1");
    internal static int OverlayFrame(bool outbound, byte image)
    {
        if (outbound) return image switch { 0 => 28, 9 => 29, 10 => 30, _ => throw new System.ArgumentOutOfRangeException(nameof(image)) };
        return image switch { <= 8 => image, >= 11 and <= 29 => image - 2, _ => throw new System.ArgumentOutOfRangeException(nameof(image)) };
    }
    internal const string BodyName = "ArmorCapsuleBodyX1", HologramName = "ArmorCapsuleHologramX1";
    internal const string BodyKey = "X1/Capsule/" + BodyName, HologramKey = "X1/Capsule/" + HologramName;
    internal static void PrecacheBody(BaseEngine engine)
        => CapsuleAtlasPresentation.Precache(engine, BodyName, BodyKey, 0x26, 14, game: "X1");
    internal static void PrecacheHologram(BaseEngine engine)
        => CapsuleAtlasPresentation.Precache(engine, HologramName, HologramKey, 0x9A, 11, game: "X1");
    internal const string HadoukenHologramName = "ArmorCapsuleHadoukenHologramX1";
    internal const string HadoukenHologramKey = "X1/Capsule/" + HadoukenHologramName;
    internal static void PrecacheHadoukenHologram(BaseEngine engine)
        => CapsuleAtlasPresentation.Precache(engine, HadoukenHologramName, HadoukenHologramKey, 0xAC, 11, game: "X1");
    internal static void ValidateBody(CapsuleAtlasMetadata atlas) => CapsuleAtlasPresentation.Validate(atlas, 0x26, 14, "X1");
    internal static void ValidateHologram(CapsuleAtlasMetadata atlas) => CapsuleAtlasPresentation.Validate(atlas, 0x9A, 11, "X1");
}
