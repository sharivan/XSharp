using System;
using System.Collections.Generic;
using XSharp.Engine.Content;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

public enum CommonAudioAction : byte
{
    EnemyExplosion, EnemyDamage, BossDamage, ShotReflection, RideArmorPunch
}

[Serializable]
public sealed record NativeAudioCue(OriginalGame Game, byte Command, string Context = "Common");

/// <summary>Shared combat audio independent of stage, actor and buster source.
/// The default custom policy retains each actor's reviewed command and bank.</summary>
[Serializable]
public abstract partial record CommonAudioProfile
{
    public static CommonAudioProfile Custom { get; } = new CustomCommonAudioProfile();
    public static CommonAudioProfile X1 { get; } = new MegaManXCommonAudioProfile();
    public static CommonAudioProfile X2 { get; } = new MegaManX2CommonAudioProfile();
    public static CommonAudioProfile X3 { get; } = new MegaManX3CommonAudioProfile();
    public string Name { get; init; } = "custom";
    public OriginalGame? SourceGame
    {
        get; init;
    }
    public NativeAudioCue Explosion
    {
        get; init;
    }
    public NativeAudioCue EnemyDamage
    {
        get; init;
    }
    public NativeAudioCue BossDamage
    {
        get; init;
    }
    public NativeAudioCue Reflection
    {
        get; init;
    }
    public NativeAudioCue Punch
    {
        get; init;
    }
    // X2 $04:9CED and X3 $03:CA5F/$07:95D6 select $21, not
    // the surviving ordinary enemy's $20.
    internal static byte BossHit(OriginalGame game) => game == OriginalGame.X1 ? (byte)0x13 : (byte)0x21;

    public NativeAudioCue Resolve(CommonAudioAction action, OriginalGame sourceGame, byte? sourceCommand = null)
    {
        var explicitCue = action switch
        {
            CommonAudioAction.EnemyExplosion => Explosion,
            CommonAudioAction.EnemyDamage => EnemyDamage,
            CommonAudioAction.BossDamage => BossDamage,
            CommonAudioAction.ShotReflection => Reflection,
            CommonAudioAction.RideArmorPunch => Punch,
            _ => throw new ArgumentOutOfRangeException(nameof(action))
        };
        if (explicitCue != null)
            return explicitCue;
        var game = SourceGame ?? sourceGame;
        byte command = action switch
        {
            CommonAudioAction.EnemyExplosion => 0x23,
            CommonAudioAction.EnemyDamage => game == OriginalGame.X1 ? (byte) 0x11 : (byte) 0x20,
            CommonAudioAction.BossDamage => BossHit(game),
            CommonAudioAction.ShotReflection => game == OriginalGame.X1 ? (byte) 0x10 : (byte) 0x2A,
            CommonAudioAction.RideArmorPunch => game == OriginalGame.X1 ? (byte) 0x3C : (byte) 0x34,
            _ => throw new ArgumentOutOfRangeException(nameof(action))
        };
        // Selecting the same original bank must retain reviewed source variants
        // (for example X2 destruction23/26). Cross-game profiles use their own
        // common cue, and an explicit per-action override still wins above.
        bool preserveSource = sourceCommand.HasValue && (SourceGame == null || game == sourceGame);
        return new(game, preserveSource ? sourceCommand.Value : command);
    }
    internal IEnumerable<NativeAudioCue> DeclaredCues()
    {
        if (SourceGame is { } game)
            yield return new(game, 0);
        foreach (var cue in new[] { Explosion, EnemyDamage, BossDamage, Reflection, Punch })
            if (cue != null)
                yield return cue;
        foreach (CollectionAudioAction action in Enum.GetValues<CollectionAudioAction>())
            if (CollectionOverride(action) is { } cue)
                yield return cue;
    }
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name) || SourceGame.HasValue && !Enum.IsDefined(SourceGame.Value))
            throw new ArgumentException("Invalid common audio profile.");
        foreach (var cue in DeclaredCues())
            if (!Enum.IsDefined(cue.Game) || string.IsNullOrWhiteSpace(cue.Context) ||
                cue.Context is "." or ".." || cue.Context.Contains('/') || cue.Context.Contains('\\') || cue.Context.Contains(':'))
                throw new ArgumentException("Invalid native sound context in common audio profile.");
    }
    public static CommonAudioProfile FromName(string name)
    {
        return name?.Trim().ToLowerInvariant() switch
        {
            null or "" or "custom" => Custom,
            "x1" => X1,
            "x2" => X2,
            "x3" => X3,
            _ => throw new ArgumentException($"Unknown common audio profile '{name}'.", nameof(name))
        };
    }
}

[Serializable] public record CustomCommonAudioProfile : CommonAudioProfile;
[Serializable]
public sealed record MegaManXCommonAudioProfile : CommonAudioProfile
{
    public MegaManXCommonAudioProfile()
    {
        Name = "x1";
        SourceGame = OriginalGame.X1;
    }
}
[Serializable]
public sealed record MegaManX2CommonAudioProfile : CommonAudioProfile
{
    public MegaManX2CommonAudioProfile()
    {
        Name = "x2";
        SourceGame = OriginalGame.X2;
    }
}
[Serializable]
public sealed record MegaManX3CommonAudioProfile : CommonAudioProfile
{
    public MegaManX3CommonAudioProfile()
    {
        Name = "x3";
        SourceGame = OriginalGame.X3;
    }
}
