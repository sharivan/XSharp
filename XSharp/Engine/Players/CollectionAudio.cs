using System;
using XSharp.Engine.Content;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

public enum CollectionAudioAction
{
    HealthFill, WeaponEnergyFill, ExtraLife, HeartTank, SubTank, SubTankFill, SubTankFull
}

public abstract partial record CommonAudioProfile
{
    protected virtual NativeAudioCue CollectionOverride(CollectionAudioAction action)
    {
        return null;
    }

    public NativeAudioCue ResolveCollection(CollectionAudioAction action, OriginalGame stageGame)
    {
        OriginalGame game = SourceGame ?? stageGame;
        bool firstGame = game == OriginalGame.X1;
        byte command = action switch
        {
            CollectionAudioAction.HealthFill or CollectionAudioAction.WeaponEnergyFill => firstGame ? (byte) 0x0C : (byte) 0x15,
            CollectionAudioAction.ExtraLife => firstGame ? (byte) 0x28 : (byte) 0x1A,
            CollectionAudioAction.HeartTank or CollectionAudioAction.SubTank => firstGame ? (byte) 0x29 : (byte) 0x19,
            CollectionAudioAction.SubTankFill => firstGame ? (byte) 0x0D : (byte) 0x16,
            CollectionAudioAction.SubTankFull => firstGame ? (byte) 0x2B : (byte) 0x17,
            _ => throw new ArgumentOutOfRangeException(nameof(action))
        };
        return CollectionOverride(action) ?? new NativeAudioCue(game, command);
    }
}

/// <summary>Optional pickup overrides. Separate subtype preserves the serialized layout
/// of profiles stored in existing save states.</summary>
[Serializable]
public record CustomCollectionAudioProfile : CustomCommonAudioProfile
{
    public NativeAudioCue HealthFill
    {
        get; init;
    }
    public NativeAudioCue WeaponEnergyFill
    {
        get; init;
    }
    public NativeAudioCue ExtraLife
    {
        get; init;
    }
    public NativeAudioCue HeartTank
    {
        get; init;
    }
    public NativeAudioCue SubTank
    {
        get; init;
    }

    protected override NativeAudioCue CollectionOverride(CollectionAudioAction action)
    {
        return action switch
        {
            CollectionAudioAction.HealthFill => HealthFill,
            CollectionAudioAction.WeaponEnergyFill => WeaponEnergyFill,
            CollectionAudioAction.ExtraLife => ExtraLife,
            CollectionAudioAction.HeartTank => HeartTank,
            CollectionAudioAction.SubTank => SubTank,
            _ => null
        };
    }
}

/// <summary>Reserve cues are stored in a separate subtype for binary save compatibility.</summary>
[Serializable]
public sealed record CustomReserveAudioProfile : CustomCollectionAudioProfile
{
    public NativeAudioCue SubTankFill
    {
        get; init;
    }
    public NativeAudioCue SubTankFull
    {
        get; init;
    }

    protected override NativeAudioCue CollectionOverride(CollectionAudioAction action)
    {
        return action switch
        {
            CollectionAudioAction.SubTankFill => SubTankFill,
            CollectionAudioAction.SubTankFull => SubTankFull,
            _ => base.CollectionOverride(action)
        };
    }
}
