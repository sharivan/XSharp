using XSharp.Engine.Games;
using XSharp.Engine.Content;
using System;

namespace XSharp.Engine.Players;

/// <summary>Optional X1-only atlas bindings. Loading these assets does not load
/// X2/X3 data packages or imply that the complete X1 world scene is enabled.</summary>
internal static class X1CapsulePresentation
{
    internal const string CrystalKey = "X1/Capsule/ArmorCapsuleCrystalX1";
    internal static void PrecacheCrystal(BaseEngine engine)
        => CapsuleAtlasPresentation.Precache(engine, "ArmorCapsuleCrystalX1", CrystalKey, 0xA3, 4, game: "X1");
    internal static void PrecachePlayer(BaseEngine engine)
    {
        foreach (var game in new[] { OriginalGame.X1, OriginalGame.X2, OriginalGame.X3 })
        {
            string celebration = game == OriginalGame.X3 ? "ArmorCapsulePlayerX3" : "CapsuleCelebration" + game;
            foreach (var row in new[] { (Name: celebration, Key: X3CapsulePresentation.PlayerKeyFor(game), Count: 5),
                (Name: "CapsuleWait" + game, Key: X3CapsulePresentation.WaitKeyFor(game), Count: 20) })
                if (engine.GetSpriteSheetByName(row.Key) == null && (game == OriginalGame.X1 ||
                    engine.AssetExistsForPrecache($"Capsules/{game}/{row.Name}.json")))
                    CapsuleAtlasPresentation.Precache(engine, row.Name, row.Key, 0, row.Count, true, game.ToString());
        }
    }
    internal static Entities.PlayerPoseOverlay? SelectCelebration(ArmorLoadout equipment, Func<string, bool> prepared)
    {
        foreach (var slot in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs })
            if (equipment.Get(slot) is { } part && !prepared(X3CapsulePresentation.PlayerKeyFor(part.Game))) return null;
        string source = X3CapsulePresentation.PlayerKeyFor(equipment.Helmet?.Game ?? OriginalGame.X1);
        if (!prepared(source)) return null;
        return new Entities.PlayerPoseOverlay(source, equipment.Helmet != null ? 1 : 0,
            equipment.Arms != null ? 2 : null, equipment.Legs != null ? 4 : null, equipment.Body != null ? 3 : null)
        {
            ArmsSheet = equipment.Arms is { } arms ? X3CapsulePresentation.PlayerKeyFor(arms.Game) : null,
            LegsSheet = equipment.Legs is { } legs ? X3CapsulePresentation.PlayerKeyFor(legs.Game) : null,
            BodySheet = equipment.Body is { } body ? X3CapsulePresentation.PlayerKeyFor(body.Game) : null
        };
    }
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
