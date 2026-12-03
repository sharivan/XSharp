namespace XSharp.Engine.Players;

/// <summary>Optional X2 data bindings; loading them requires no X1/X3 package.</summary>
internal static class X2CapsulePresentation
{
    internal const string BodyKey = "X2/Capsule/ArmorCapsuleBodyX2";
    internal const string HologramKey = "X2/Capsule/ArmorCapsuleHologramX2";
    internal static void PrecacheBody(BaseEngine engine)
        => CapsuleAtlasPresentation.Precache(engine, "ArmorCapsuleBodyX2", BodyKey, 0x88, 14, game: "X2");
    internal static void PrecacheHologram(BaseEngine engine)
        => CapsuleAtlasPresentation.Precache(engine, "ArmorCapsuleHologramX2", HologramKey, 0x89, 11, game: "X2");
}
