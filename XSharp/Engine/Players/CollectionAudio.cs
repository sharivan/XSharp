using System;
using XSharp.Engine.Content;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

public enum CollectionAudioAction
{
    HealthFill, WeaponEnergyFill, ExtraLife, HeartTank, SubTank
}

public abstract partial record CommonAudioProfile
{
    protected virtual NativeAudioCue CollectionOverride(CollectionAudioAction action) => null;

    public NativeAudioCue ResolveCollection(CollectionAudioAction action, OriginalGame stageGame)
    {
        OriginalGame game = SourceGame ?? stageGame;
        bool firstGame = game == OriginalGame.X1;
        byte command = action switch
        {
            CollectionAudioAction.HealthFill or CollectionAudioAction.WeaponEnergyFill => firstGame ? (byte)0x0C : (byte)0x15,
            CollectionAudioAction.ExtraLife => firstGame ? (byte)0x28 : (byte)0x1A,
            CollectionAudioAction.HeartTank or CollectionAudioAction.SubTank => firstGame ? (byte)0x29 : (byte)0x19,
            _ => throw new ArgumentOutOfRangeException(nameof(action))
        };
        return CollectionOverride(action) ?? new NativeAudioCue(game, command);
    }
}

/// <summary>Optional pickup overrides. Separate subtype preserves the serialized layout
/// of profiles stored in existing save states.</summary>
[Serializable]
public sealed record CustomCollectionAudioProfile : CustomCommonAudioProfile
{
    public NativeAudioCue HealthFill { get; init; }
    public NativeAudioCue WeaponEnergyFill { get; init; }
    public NativeAudioCue ExtraLife { get; init; }
    public NativeAudioCue HeartTank { get; init; }
    public NativeAudioCue SubTank { get; init; }

    protected override NativeAudioCue CollectionOverride(CollectionAudioAction action) => action switch
    {
        CollectionAudioAction.HealthFill => HealthFill,
        CollectionAudioAction.WeaponEnergyFill => WeaponEnergyFill,
        CollectionAudioAction.ExtraLife => ExtraLife,
        CollectionAudioAction.HeartTank => HeartTank,
        CollectionAudioAction.SubTank => SubTank,
        _ => null
    };
}
