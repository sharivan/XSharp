using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

internal readonly record struct CompressorTerrainQuery(Vector Previous, Vector Moved, short Upward);

/// <summary>X1 $83:E20F..E403. Native clocks and movement; collision/contact and
/// the object2A pressure trigger are explicit host services.</summary>
[XSharp.Serialization.Serializable]
internal sealed class CompressorMotion
{
    internal Vector Origin
    {
        get; private set;
    }
    internal FixedSingle HomeX
    {
        get;
    }
    internal ushort HomeY
    {
        get;
    }
    internal byte Mode { get; private set; } = 2;
    internal byte ShakeClock { get; private set; } = 20;
    internal byte MoveClock { get; private set; } = 1;
    internal short Upward { get; private set; } = -512;
    internal bool RequestsImpact
    {
        get; private set;
    }
    internal NativeSpriteAnimation Animation { get; } = new();
    internal CompressorMotion(Vector placement)
    {
        Origin = placement - (0, 17);
        HomeX = Origin.X;
        HomeY = unchecked((ushort) Origin.Y.Floor());
        Set(0);
    }

    internal void Advance(ushort playerX, ushort playerY, bool pressureActor,
        Func<CompressorTerrainQuery, X1TerrainResult> resolve, Action contacts, Func<Vector, bool>? restsOnChute = null)
    {
        RequestsImpact = false;
        switch (Mode)
        {
            case 2:
                // $83:E2A4 tests subtraction carry before negating the difference.
                int dx = System.Math.Abs(playerX - unchecked((ushort) Origin.X.Floor()));
                if (pressureActor || dx < 32 && playerY >= unchecked((ushort) Origin.Y.Floor()))
                    Mode = 4;
                contacts();
                break;
            case 4:
                if (--ShakeClock == 0)
                {
                    Mode = 6;
                    ShakeClock = 20;
                }
                else
                {
                    // Native M8 changes only integer X's low byte; page crossing
                    // must not carry into the retained high byte or fraction.
                    int x = Origin.X.Floor();
                    int low = unchecked((byte) (x - ((ShakeClock & 1) != 0 ? 2 : -2)));
                    Origin = (HomeX - (HomeX.Floor()) + (FixedSingle) ((x & 0xFF00) | low), Origin.Y);
                }
                contacts();
                break;
            case 6:
                contacts();
                if (--MoveClock == 0)
                {
                    MoveClock = 1;
                    var previous = Origin;
                    Upward = unchecked((short) (Upward - 80));
                    MoveY();
                    var result = resolve(new(previous, Origin, Upward));
                    Origin = result.Origin;
                    if (result.Below != 0)
                    {
                        if (restsOnChute?.Invoke(Origin) == true)
                            Origin -= (0, 6);
                        RequestsImpact = true;
                        Mode = 8;
                        MoveClock = 44;
                        Set(1);
                        Upward = 384;
                    }
                }
                Origin = (HomeX, Origin.Y);
                Animate();
                break;
            case 8:
                contacts();
                if (--MoveClock == 0)
                {
                    MoveClock = 1;
                    Set(0);
                    MoveY();
                    if (unchecked((short) (Origin.Y.Floor() - HomeY)) < 0)
                    {
                        Upward = -512;
                        Mode = 2;
                        MoveClock = 32;
                    }
                }
                Origin = (HomeX, Origin.Y);
                Animate();
                break;
            default:
                throw new InvalidOperationException("Invalid Compressor native state.");
        }
    }
    private void MoveY()
    {
        Origin = (Origin.X, FixedSingle.FromRawValue(unchecked(((Origin.Y.RawValue >> 8) - Upward) << 8)));
    }

    private void Set(int selector)
    {
        var d = Compressor.Data.Art.OriginalAnimation;
        Animation.Set(d.Table, selector, d.Read);
    }
    private void Animate()
    {
        var d = Compressor.Data.Art.OriginalAnimation;
        Animation.Advance(d.Table & 0xFF0000, d.Read);
    }
}
