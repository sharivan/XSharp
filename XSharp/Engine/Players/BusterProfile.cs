using System;
using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>Load-time buster policy independent of stage and player movement.
/// Native profiles select source art/audio; controller timing remains separately configurable.</summary>
[Serializable]
public abstract record BusterProfile
{
    public static BusterProfile Custom { get; } = new CustomBusterProfile();
    public static BusterProfile X1 { get; } = new MegaManXBusterProfile();
    public static BusterProfile X1Strict { get; } = new StrictMegaManXBusterProfile();
    public static BusterProfile X2 { get; } = new MegaManX2BusterProfile();
    public static BusterProfile X3 { get; } = new MegaManX3BusterProfile();
    public string Name { get; init; } = "custom";
    public OriginalGame? SourceGame
    {
        get; init;
    }
    public string SpritePrefix { get; init; } = "";
    public bool UseRegisteredFactories { get; init; } = true;
    public int MaximumShots { get; init; } = Consts.MAX_SHOTS;
    public int MinimumChargeFrames { get; init; } = 4;
    public int FullChargeFrames { get; init; } = 60;
    public FixedSingle LemonInitialSpeed { get; init; } = Consts.LEMON_INITIAL_SPEED;
    public FixedSingle LemonAcceleration { get; init; } = Consts.LEMON_ACCELERATION;
    public FixedSingle LemonMaximumSpeed { get; init; } = Consts.LEMON_TERMINAL_SPEED;
    /// <summary>Apply the speed cap to stored velocity after displacement.
    /// Native X1's integration can move a capped normal shot by6.25 pixels.</summary>
    public virtual bool ClampLemonSpeedAfterMovement => false;
    public FixedSingle ChargedInitialSpeed { get; init; } = Consts.SEMI_CHARGED_INITIAL_SPEED;
    public FixedSingle ChargedSpeed { get; init; } = Consts.CHARGED_SPEED;
    public FixedSingle LemonDamage { get; init; } = Consts.LEMON_DAMAGE;
    public FixedSingle SemiChargedDamage { get; init; } = Consts.SEMI_CHARGED_DAMAGE;
    public FixedSingle ChargedDamage { get; init; } = Consts.CHARGED_DAMAGE;
    /// <summary>Outgoing base damage; the receiving actor may apply its native resistance table.</summary>
    public virtual FixedSingle GetDamage(PlayerWeaponKind kind, bool dash = false)
    {
        return kind switch
        {
            PlayerWeaponKind.Lemon => dash ? 2 * LemonDamage : LemonDamage,
            PlayerWeaponKind.SemiCharged => SemiChargedDamage,
            PlayerWeaponKind.Charged => ChargedDamage,
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
    }

    public string Sequence(string name)
    {
        return SpritePrefix + name;
    }

    public virtual byte ShotCommand(PlayerWeaponKind kind)
    {
        return kind switch
        {
            PlayerWeaponKind.Lemon => 1,
            PlayerWeaponKind.SemiCharged => 4,
            PlayerWeaponKind.Charged => SourceGame == OriginalGame.X1 ? (byte) 2 : (byte) 5,
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
    }

    public virtual void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name) || SpritePrefix == null ||
            SourceGame.HasValue && !Enum.IsDefined(SourceGame.Value) || MaximumShots < 1 ||
            MinimumChargeFrames < 1 || FullChargeFrames < MinimumChargeFrames ||
            LemonInitialSpeed <= 0 || LemonAcceleration < 0 || LemonMaximumSpeed < LemonInitialSpeed ||
            ChargedInitialSpeed <= 0 || ChargedSpeed <= 0 || LemonDamage < 0 || SemiChargedDamage < 0 || ChargedDamage < 0)
            throw new ArgumentException("Invalid buster profile.");
    }
    public static BusterProfile FromName(string name)
    {
        return name?.Trim().ToLowerInvariant() switch
        {
            null or "" or "custom" or "legacy" => Custom,
            "x1" => X1,
            "x1-strict" => X1Strict,
            "x2" => X2,
            "x3" => X3,
            _ => throw new ArgumentException($"Unknown buster profile '{name}'.", nameof(name))
        };
    }
}

[Serializable]
public record CustomBusterProfile : BusterProfile;

[Serializable]
public record MegaManXBusterProfile : BusterProfile
{
    public override bool ClampLemonSpeedAfterMovement => true;
    /// <summary>Computed policy keeps existing serialized profile fields intact.
    /// The relaxed profile uses X2/X3 charge times and permits projectile coexistence.</summary>
    public virtual bool UseOriginalChargeRules => false;
    public MegaManXBusterProfile()
    {
        Name = "x1";
        SourceGame = OriginalGame.X1;
        SpritePrefix = "X1/";
        UseRegisteredFactories = false;
        MinimumChargeFrames = 20;
        FullChargeFrames = 80;
        LemonDamage = 1;
        SemiChargedDamage = 2;
        ChargedDamage = 4;
    }
}

[Serializable]
public sealed record StrictMegaManXBusterProfile : MegaManXBusterProfile
{
    public override bool UseOriginalChargeRules => true;
    public StrictMegaManXBusterProfile()
    {
        Name = "x1-strict";
        MinimumChargeFrames = 30;
        FullChargeFrames = 100;
    }
}

[Serializable]
public sealed record MegaManX2BusterProfile : BusterProfile
{
    public MegaManX2BusterProfile()
    {
        Name = "x2";
        SourceGame = OriginalGame.X2;
        SpritePrefix = "X2/";
        MinimumChargeFrames = 20;
        FullChargeFrames = 80;
        // X2 $06:F4A2/F4C8, weapon indexes 00/01/03. Bosses use their own rows.
        LemonDamage = 3;
        SemiChargedDamage = 5;
        ChargedDamage = 8;
    }
    public override FixedSingle GetDamage(PlayerWeaponKind kind, bool dash = false)
    {
        return kind == PlayerWeaponKind.Lemon && dash ? 5 : base.GetDamage(kind, dash);
    }
}

[Serializable]
public sealed record MegaManX3BusterProfile : BusterProfile
{
    public MegaManX3BusterProfile()
    {
        Name = "x3";
        SourceGame = OriginalGame.X3;
        SpritePrefix = "X3/";
        MinimumChargeFrames = 20;
        FullChargeFrames = 80;
        UseRegisteredFactories = false;
        // X3 $04:CEDE indexes the receiver's $06:E4A5 row by original weapon id.
        LemonDamage = X3BusterDamageData.Common(0);
        SemiChargedDamage = X3BusterDamageData.Common(1);
        ChargedDamage = X3BusterDamageData.Common(3);
    }
    public override FixedSingle GetDamage(PlayerWeaponKind kind, bool dash = false)
    {
        return kind == PlayerWeaponKind.Lemon && dash ? X3BusterDamageData.Common(6) : base.GetDamage(kind, dash);
    }
}
