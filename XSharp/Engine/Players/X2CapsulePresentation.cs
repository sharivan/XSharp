using System;
using XSharp.Engine.Games;
using XSharp.Engine.Content;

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
    internal const string CrystalKey = "X2/Capsule/ArmorCapsuleCrystalX2";
    internal static void PrecacheCrystal(BaseEngine engine)
        => CapsuleAtlasPresentation.Precache(engine, "ArmorCapsuleCrystalX2", CrystalKey, 0xA3, 4, game: "X2");
    internal static void PrecachePlayer(BaseEngine engine)
    {
        foreach (var game in new[] { OriginalGame.X1, OriginalGame.X2, OriginalGame.X3 })
        {
            string celebration = game == OriginalGame.X3 ? "ArmorCapsulePlayerX3" : "CapsuleCelebration" + game;
            foreach (var row in new[] { (Name: celebration, Key: X3CapsulePresentation.PlayerKeyFor(game), Count: 5),
                (Name: "CapsuleWait" + game, Key: X3CapsulePresentation.WaitKeyFor(game), Count: 20) })
                if (engine.GetSpriteSheetByName(row.Key) == null && (game == OriginalGame.X2 ||
                    engine.AssetExistsForPrecache($"Capsules/{game}/{row.Name}.json")))
                    CapsuleAtlasPresentation.Precache(engine, row.Name, row.Key, 0, row.Count, true, game.ToString());
        }
    }
    internal static Entities.PlayerPoseOverlay? SelectCelebration(ArmorLoadout equipment, Func<string, bool> prepared)
    {
        foreach (var slot in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs })
            if (equipment.Get(slot) is { } part && !prepared(X3CapsulePresentation.PlayerKeyFor(part.Game))) return null;
        string source = X3CapsulePresentation.PlayerKeyFor(equipment.Helmet?.Game ?? OriginalGame.X2);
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
        ArmorParts.Helmet => "ArmorCapsuleHelmetOverlayX2", ArmorParts.Arms => "ArmorCapsuleArmsOverlayX2",
        ArmorParts.Body => "ArmorCapsuleBodyOverlayX2", ArmorParts.Legs => "ArmorCapsuleLegsOverlayX2",
        _ => throw new ArgumentOutOfRangeException(nameof(part))
    };
    internal static int OverlayAssembly(ArmorParts part) => part switch
    {
        ArmorParts.Helmet => 0x8D, ArmorParts.Arms => 0x8E, ArmorParts.Body => 0x8F, ArmorParts.Legs => 0x90,
        _ => throw new ArgumentOutOfRangeException(nameof(part))
    };
    internal static string OverlayKey(ArmorParts part) => "X2/Capsule/" + OverlayName(part);
    internal static void PrecacheOverlay(BaseEngine engine, ArmorParts part)
        => CapsuleAtlasPresentation.Precache(engine, OverlayName(part), OverlayKey(part), OverlayAssembly(part), 31, true, "X2");
    internal static int OverlayFrame(bool outbound, byte image) => X1CapsulePresentation.OverlayFrame(outbound, image);
}
