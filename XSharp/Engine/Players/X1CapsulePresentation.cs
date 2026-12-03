namespace XSharp.Engine.Players;

/// <summary>Optional X1-only atlas bindings. Loading these assets does not load
/// X2/X3 data packages or imply that the complete X1 world scene is enabled.</summary>
internal static class X1CapsulePresentation
{
    internal const string BodyName = "ArmorCapsuleBodyX1", HologramName = "ArmorCapsuleHologramX1";
    internal const string BodyKey = "X1/Capsule/" + BodyName, HologramKey = "X1/Capsule/" + HologramName;
    internal static void PrecacheBody(BaseEngine engine)
        => CapsuleAtlasPresentation.Precache(engine, BodyName, BodyKey, 0x26, 14, game: "X1");
    internal static void PrecacheHologram(BaseEngine engine)
        => CapsuleAtlasPresentation.Precache(engine, HologramName, HologramKey, 0x9A, 11, game: "X1");
    internal static void ValidateBody(CapsuleAtlasMetadata atlas) => CapsuleAtlasPresentation.Validate(atlas, 0x26, 14, "X1");
    internal static void ValidateHologram(CapsuleAtlasMetadata atlas) => CapsuleAtlasPresentation.Validate(atlas, 0x9A, 11, "X1");
}
