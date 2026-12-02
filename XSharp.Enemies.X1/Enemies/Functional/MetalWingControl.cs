using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;

namespace XSharp.Enemies.X1;

/// <summary>Live flight states from X1 USA $83:DC27..DCD2.
/// Velocities are signed 8.8 values; the original never emits a projectile in these states.</summary>
[XSharp.Serialization.Serializable]
internal sealed class MetalWingControl
{
    internal byte Mode
    {
        get; private set;
    }
    internal byte Substate
    {
        get; private set;
    }
    internal byte Timer
    {
        get; private set;
    }
    internal short VelocityX
    {
        get; private set;
    }
    internal NativeSpriteAnimation Animation { get; private set; } = new();

    internal void Reset()
    {
        Mode = Substate = Timer = 0;
        VelocityX = 0x0480;
        Animation = new();
        Animation.Set(MetalWingData.AnimationTable, 2, MetalWingData.Read);
    }
    internal short Step(bool immediate, FixedSingle x, int cameraLeft, Func<ushort> nextRandom)
    {
        switch (Mode)
        {
            case 0:
                if (Substate == 0)
                {
                    Substate = 1;
                    Timer = immediate ? (byte) 1 : (byte) ((nextRandom() & 0x7E) + 60);
                    Animation.Set(MetalWingData.AnimationTable, 0, MetalWingData.Read);
                }
                Timer--;
                if (Timer == 0)
                {
                    Change(4);
                    return 0;
                }
                Animation.Advance(0xAF0000, MetalWingData.Read);
                return VelocityX;
            case 2:
                if (Substate == 0)
                {
                    Substate = 2;
                    Animation.Set(MetalWingData.AnimationTable, 2, MetalWingData.Read);
                }
                if (Substate == 2 && (Animation.Flags & 128) != 0)
                {
                    Substate = 4;
                    Animation.Set(MetalWingData.AnimationTable, 0, MetalWingData.Read);
                }
                VelocityX = (short) (VelocityX + 0x40);
                short motion = VelocityX;
                if (Substate == 4 && (ushort) VelocityX > 0x0680)
                {
                    VelocityX = 0x0680;
                    Mode = 0;
                    // STZ $02 retains $03 and the exhausted byte timer. The next cruise lasts 256 ticks.
                }
                Animation.Advance(0xAF0000, MetalWingData.Read);
                return motion;
            case 4:
                if (Substate == 0)
                {
                    Substate = 1;
                    Animation.Set(MetalWingData.AnimationTable, 1, MetalWingData.Read);
                }
                VelocityX = (short) (VelocityX - 4);
                short displacement = VelocityX;
                // The camera/speed tests happen after movement in $DC9E.
                if ((ushort) ((x + FixedSingle.FromSubpixels(VelocityX)).Floor() - 64) < (ushort) cameraLeft || (ushort) VelocityX < 0x0200)
                    Change(2);
                else
                    Animation.Advance(0xAF0000, MetalWingData.Read);
                return displacement;
            default:
                throw new InvalidOperationException("Unknown Metal Wing flight state.");
        }
    }
    private void Change(byte mode)
    {
        Mode = mode;
        Substate = 0;
    }
}
