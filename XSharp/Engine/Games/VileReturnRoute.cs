using System.Text.Json.Serialization;
using XSharp.Engine.Levels;

namespace XSharp.Engine.Games;

public sealed record VileReturnRoute(ushort Stage, StageVariant Variant)
{
    [JsonIgnore]
    internal bool IsValid => Stage switch
    {
        2 => Variant is StageVariant.Automatic or StageVariant.Original or StageVariant.CatfishDefeated,
        5 or 6 => Variant is StageVariant.Automatic or StageVariant.Original or StageVariant.VileAccessible,
        _ => false
    };

    // X3 $01:ED00. An explicit entrance override is consumed by the trip.
    internal ushort Checkpoint => (ushort)(Stage == 5 ? 0 : 1);
    internal StageVariant ReturnVariant => Variant == StageVariant.VileAccessible ? StageVariant.Original : Variant;
}
