using System;
using XSharp.Engine.Content;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>Player configuration independent of stage content. The current shared
/// sprite projection can be replaced by a precached game/custom sprite sheet.</summary>
[Serializable]
public abstract record PlayerProfile
{
    public static PlayerProfile Custom { get; } = new CustomPlayerProfile();
    public static PlayerProfile X1 { get; } = new MegaManXPlayerProfile();
    public static PlayerProfile X1Strict { get; } = new StrictMegaManXPlayerProfile();
    public static PlayerProfile X2 { get; } = new MegaManX2PlayerProfile();
    public static PlayerProfile X3 { get; } = new MegaManX3PlayerProfile();
    public string Name { get; init; } = "custom";
    public OriginalGame? SourceGame
    {
        get; init;
    }
    /// <summary>Null retains the host's explicit or stage-default physics selection.</summary>
    public PlayerPhysicsProfile Physics
    {
        get; init;
    }
    public BusterProfile Buster { get; init; } = BusterProfile.Custom;
    public CommonAudioProfile Audio { get; init; } = CommonAudioProfile.Custom;
    public string SpriteSheetName { get; init; } = "X";
    public string NormalPaletteName { get; init; } = "x1NormalPalette";
    /// <summary>Menu supplied by this player bundle. Computed to preserve the
    /// serialized field layout of existing player-profile save envelopes.</summary>
    public virtual PauseMenuProfile PauseMenu => PauseMenuProfile.Custom;
    /// <summary>Opt-in X1 pickup clock; computed to preserve existing profile save fields.</summary>
    public virtual bool UseOriginalX1HeartTankTiming => false;
    public virtual bool UseOriginalX1SubTankTiming => false;
    /// <summary>Computed equipment policy preserves the binary layout of existing player profiles.</summary>
    public virtual ArmorProfile Armor => SourceGame is { } game ? ArmorProfile.ForGame(game) : ArmorProfile.Default;
    /// <summary>The built-in atlas projection supports composed armor layers;
    /// native X1/X2/X3 OAM and pose clocks remain a separate presentation policy.</summary>
    public bool UsesLegacyVisualProjection => SpriteSheetName == "X";
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(SpriteSheetName) ||
            string.IsNullOrWhiteSpace(NormalPaletteName) || Buster == null || Audio == null ||
            SourceGame.HasValue && !Enum.IsDefined(SourceGame.Value))
            throw new ArgumentException("Invalid player profile.");
        Physics?.Validate();
        Buster.Validate();
        Audio.Validate();
        Armor.Validate();
    }
    public static PlayerProfile FromName(string name)
    {
        return name?.Trim().ToLowerInvariant() switch
        {
            null or "" or "custom" => Custom,
            "x1" => X1,
            "x1-strict" => X1Strict,
            "x2" => X2,
            "x3" => X3,
            _ => throw new ArgumentException($"Unknown player profile '{name}'.", nameof(name))
        };
    }
}
[Serializable] public record CustomPlayerProfile : PlayerProfile;
[Serializable]
public record MegaManXPlayerProfile : PlayerProfile
{
    public override PauseMenuProfile PauseMenu => PauseMenuProfile.X1;
    public MegaManXPlayerProfile()
    {
        Name = "x1";
        SourceGame = OriginalGame.X1;
        Physics = PlayerPhysicsProfile.MegaManX;
        Buster = BusterProfile.X1;
        Audio = CommonAudioProfile.X1;
    }
}
[Serializable]
public sealed record StrictMegaManXPlayerProfile : MegaManXPlayerProfile
{
    public override bool UseOriginalX1HeartTankTiming => true;
    public override bool UseOriginalX1SubTankTiming => true;
    public override ArmorProfile Armor => ArmorProfile.X1 with { RequiredDashLegsGame = OriginalGame.X1 };
    public StrictMegaManXPlayerProfile()
    {
        Name = "x1-strict";
        Physics = PlayerPhysicsProfile.MegaManXStrict;
        Buster = BusterProfile.X1Strict;
    }
}
[Serializable]
public sealed record MegaManX2PlayerProfile : PlayerProfile
{
    public override PauseMenuProfile PauseMenu => PauseMenuProfile.X2;
    public MegaManX2PlayerProfile()
    {
        Name = "x2";
        SourceGame = OriginalGame.X2;
        Physics = PlayerPhysicsProfile.MegaManX2;
        Buster = BusterProfile.X2;
        Audio = CommonAudioProfile.X2;
    }
}
[Serializable]
public sealed record MegaManX3PlayerProfile : PlayerProfile
{
    public override PauseMenuProfile PauseMenu => PauseMenuProfile.X3;
    public MegaManX3PlayerProfile()
    {
        Name = "x3";
        SourceGame = OriginalGame.X3;
        Physics = PlayerPhysicsProfile.MegaManX3;
        Buster = BusterProfile.X3;
        Audio = CommonAudioProfile.X3;
    }
}
