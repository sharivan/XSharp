using System.Text.Json;
using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>
/// X1 USA small-pool1928/type0C/sub1 at $81:F11D. This stationary water-entry
/// effect advances on initialization, follows waterOffset through draw offset
/// $19, and clears that offset on animation-end removal. It emits no source cue.
/// The moving subtype2+ effects are separate and are not covered here.
/// </summary>
[XSharp.Serialization.Serializable]
internal sealed class AmenhopperSplashMotion
{
    internal static OriginalAnimationMetadata Data { get; } = ReadData();
    internal Vector Origin { get; }
    internal byte Mode { get; private set; }
    internal byte Offset { get; private set; }
    internal bool RequestsDraw { get; private set; }
    internal bool Finished { get; private set; }
    internal NativeSpriteAnimation Animation { get; } = new();

    internal AmenhopperSplashMotion(Vector origin) => Origin = origin;

    internal void Advance(byte waterOffset, Func<bool> drawWindow)
    {
        RequestsDraw = false;
        if (Finished) return;
        if (Mode == 0)
        {
            Mode = 1;
            Animation.Set(Data.Table, 1, Data.Read);
        }
        // The native initializer falls through to F165 on this same update.
        Animation.Advance(Data.Table & 0xFF0000, Data.Read);
        Offset = waterOffset;
        if ((Animation.Flags & 128) != 0)
        {
            Offset = 0;
            Finished = true;
            return;
        }
        RequestsDraw = drawWindow();
        if (!RequestsDraw) Finished = true;
    }

    private static OriginalAnimationMetadata ReadData()
    {
        using var stream = typeof(AmenhopperSplashMotion).Assembly.GetManifestResourceStream(
            "XSharp.Enemies.X1.Assets.Enemies.Amenhopper.splash.animations.json")
            ?? throw new InvalidDataException("Missing Amenhopper splash source animation.");
        return JsonSerializer.Deserialize<OriginalAnimationMetadata>(stream)
            ?? throw new InvalidDataException("Invalid Amenhopper splash source animation.");
    }
}
