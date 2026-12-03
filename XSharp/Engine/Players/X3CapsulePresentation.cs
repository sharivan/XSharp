using System;
using XSharp.Engine.Games;
using XSharp.Engine.Content;

namespace XSharp.Engine.Players;

/// <summary>Loads the optional data-only X3 capsule assets during precache.
/// Simulation and save states retain sheet/palette names, not asset streams.</summary>
internal static class X3CapsulePresentation
{
    // Retained for callers validating existing X3 atlas metadata.
    internal sealed class Atlas : CapsuleAtlasMetadata { }

    internal static string OverlayName(ArmorParts part) => part switch
    {
        ArmorParts.Helmet => "ArmorCapsuleHelmetOverlayX3", ArmorParts.Arms => "ArmorCapsuleArmsOverlayX3",
        ArmorParts.Body => "ArmorCapsuleBodyOverlayX3", ArmorParts.Legs => "ArmorCapsuleLegsOverlayX3",
        _ => throw new ArgumentOutOfRangeException(nameof(part), "Select a single capsule reward part.")
    };
    internal static string Key(ArmorParts part) => "X3/Capsule/" + OverlayName(part);
    internal const string HologramName = "ArmorCapsuleHologramX3";
    internal const string HologramKey = "X3/Capsule/" + HologramName;
    internal const string PlayerKey = "X3/Capsule/ArmorCapsulePlayerX3";
    internal const string CrystalKey = "X3/Capsule/ArmorCapsuleCrystalX3";
    internal static string WaitKeyFor(OriginalGame game) => $"{game}/Capsule/CapsuleWait{game}";
    internal static Entities.PlayerPoseOverlay? SelectWaitPose(ArmorLoadout equipment, byte image,
        OriginalGame baseGame, Func<string, bool> prepared)
    {
        int offset = image switch { 0 => 0, 1 => 5, 2 => 10, 27 => 15, _ => -1 };
        if (offset < 0 || !prepared(WaitKeyFor(equipment.Helmet?.Game ?? baseGame))) return null;
        foreach (var slot in new[] { ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs })
            if (equipment.Get(slot) is { } part && !prepared(WaitKeyFor(part.Game))) return null;
        return new Entities.PlayerPoseOverlay(WaitKeyFor(equipment.Helmet?.Game ?? baseGame), offset + (equipment.Helmet != null ? 1 : 0),
            equipment.Arms != null ? offset + 2 : null, equipment.Legs != null ? offset + 4 : null,
            equipment.Body != null ? offset + 3 : null)
        {
            ArmsSheet = equipment.Arms is { } arms ? WaitKeyFor(arms.Game) : null,
            LegsSheet = equipment.Legs is { } legs ? WaitKeyFor(legs.Game) : null,
            BodySheet = equipment.Body is { } body ? WaitKeyFor(body.Game) : null
        };
    }
    internal static string PlayerKeyFor(OriginalGame game) => game == OriginalGame.X3 ? PlayerKey : $"{game}/Capsule/CapsuleCelebration{game}";
    internal static Entities.PlayerPoseOverlay? SelectPlayerPose(ArmorLoadout equipment, Func<string, bool> prepared)
    {
        foreach (var slot in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs })
            if (equipment.Get(slot) is { } part && !prepared(PlayerKeyFor(part.Game)))
                return null;
        return new Entities.PlayerPoseOverlay(PlayerKeyFor(equipment.Helmet?.Game ?? OriginalGame.X3), equipment.Helmet != null ? 1 : 0,
            equipment.Arms != null ? 2 : null, equipment.Legs != null ? 4 : null, equipment.Body != null ? 3 : null)
        {
            ArmsSheet = equipment.Arms is { } arms ? PlayerKeyFor(arms.Game) : null,
            LegsSheet = equipment.Legs is { } legs ? PlayerKeyFor(legs.Game) : null,
            BodySheet = equipment.Body is { } body ? PlayerKeyFor(body.Game) : null
        };
    }
    internal static void PrecachePlayer(BaseEngine engine)
    {
        Precache(engine, "ArmorCapsulePlayerX3", PlayerKey, 0, 5, true);
        Precache(engine, "CapsuleWaitX3", WaitKeyFor(OriginalGame.X3), 0, 20, true);
        foreach (var game in new[] { OriginalGame.X1, OriginalGame.X2 })
        {
            if (engine.AssetExistsForPrecache($"Capsules/{game}/CapsuleCelebration{game}.json"))
                Precache(engine, "CapsuleCelebration" + game, PlayerKeyFor(game), 0, 5, true, game.ToString());
            if (engine.AssetExistsForPrecache($"Capsules/{game}/CapsuleWait{game}.json"))
                Precache(engine, "CapsuleWait" + game, WaitKeyFor(game), 0, 20, true, game.ToString());
        }
    }
    internal static void PrecacheCrystal(BaseEngine engine) => Precache(engine, "ArmorCapsuleCrystalX3", CrystalKey, 0xA3, 4);
    internal static string BodyName(bool enhanced) => enhanced ? "ArmorCapsulePinkX3" : "ArmorCapsuleBlueX3";
    internal static string BodyKey(bool enhanced) => "X3/Capsule/" + BodyName(enhanced);
    internal static void PrecacheBody(BaseEngine engine, bool enhanced)
    {
        // Body and scene39 children share the same prepared sheets.
        if (engine.GetSpriteSheetByName(BodyKey(enhanced)) == null)
            Precache(engine, BodyName(enhanced), BodyKey(enhanced), 0x88, 14);
    }

    internal static void PrecacheOverlay(BaseEngine engine, ArmorParts part)
        => Precache(engine, OverlayName(part), Key(part), new X3ArmorCapsuleOverlayControl(part).SpriteAssembly, 30);

    internal static void PrecacheHologram(BaseEngine engine)
        => Precache(engine, HologramName, HologramKey, 0x89, 11);

    private static void Precache(BaseEngine engine, string name, string key, int assembly, int frameCount, bool player = false, string game = "X3")
        => CapsuleAtlasPresentation.Precache(engine, name, key, assembly, frameCount, player, game);

    internal static void Validate(Atlas atlas, ArmorParts part)
        => Validate(atlas, new X3ArmorCapsuleOverlayControl(part).SpriteAssembly, 30);

    internal static void ValidateHologram(Atlas atlas) => Validate(atlas, 0x89, 11);
    internal static void ValidateBody(Atlas atlas) => Validate(atlas, 0x88, 14);
    internal static void ValidatePlayer(Atlas atlas, string game = "X3") => Validate(atlas, 0, 5, game);
    internal static void ValidateCrystal(Atlas atlas) => Validate(atlas, 0xA3, 4);
    internal static void ValidateWait(Atlas atlas, string game) => Validate(atlas, 0, 20, game);

    private static void Validate(Atlas atlas, int assembly, int frameCount, string game = "X3")
        => CapsuleAtlasPresentation.Validate(atlas, assembly, frameCount, game);
}
