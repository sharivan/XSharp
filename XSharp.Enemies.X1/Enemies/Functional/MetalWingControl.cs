using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Flight and destruction from X1 USA $83:DB9B..DD66.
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

    internal bool Dying { get; private set; }
    internal short Downward { get; private set; }

    // $84:A1D0 reports two bytes per matching slot, excluding the caller.
    internal static bool CanEnter(int others, bool riding, int playerX, int wingX) =>
        others < 5 && riding && (ushort) playerX < (ushort) wingX;

    // $88:9821..985F supplies the cart-rider flag. Match MineCart.HasRider
    // using the engine's player box and the cart's deck at Y - 11.
    internal static bool RidesCart(Box player, FixedSingle verticalSpeed, Vector cart) =>
        verticalSpeed >= 0 && player.Right > cart.X - 24 && player.Left < cart.X + 24 &&
        (player.Bottom - (cart.Y - 11)).Abs <= 1;

    internal static bool Outside(int x, int y, int left, int top) =>
        (ushort) (x - left + 64) >= 384 || (ushort) (y - top + 64) >= 352;

    internal void Reset()
    {
        Mode = Substate = Timer = 0;
        Dying = false;
        Downward = 0;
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
                // $DC72 falls through to $DC80. Only an update dispatched
                // directly to $DC89 can clamp the speed after movement.
                bool checkLimit = Substate == 4;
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
                if (checkLimit && (ushort) VelocityX > 0x0680)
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
                // The camera/speed tests happen after movement in $DCB5.
                if ((ushort) ((x + FixedSingle.FromSubpixels(VelocityX)).Floor() - 64) < (ushort) cameraLeft || (ushort) VelocityX < 0x0200)
                    Change(2);
                else
                    Animation.Advance(0xAF0000, MetalWingData.Read);
                return displacement;
            default:
                throw new InvalidOperationException("Unknown Metal Wing flight state.");
        }
    }
    internal bool BeginDestruction()
    {
        if (Dying)
            return false;
        Dying = true;
        Mode = 0;
        return true;
    }

    // $83:DCF0 initializes and falls through to $DD0A in the same update.
    // The impact changes the next dispatch, leaving this tick's motion intact.
    internal bool StepFall(ref Vector origin, int phase, Func<int?> reserveSlot, Func<ushort> nextRandom,
        Action<int, Vector> emitSmoke, Func<ushort, ushort, byte> terrain)
    {
        if (Mode == 4)
            return false;
        if (Mode == 0)
        {
            Mode = 2;
            Animation.Set(MetalWingData.AnimationTable, 3, MetalWingData.Read);
        }

        if ((phase & 7) == 0 && reserveSlot() is int slot)
            emitSmoke(slot, origin.RoundToFloor() + (nextRandom() & 15, 0));

        if (terrain((ushort) (origin.X.Floor() + 16), (ushort) (origin.Y.Floor() + 16)) >= 0x34)
            Mode = 4;

        VelocityX -= 0x10;
        Downward += 0x10;
        origin += new Vector(FixedSingle.FromSubpixels(VelocityX), FixedSingle.FromSubpixels(Downward));
        if ((ushort) VelocityX < 0x0200)
            VelocityX = 0x0200;
        Animation.Advance(0xAF0000, MetalWingData.Read);
        return true;
    }

    private void Change(byte mode)
    {
        Mode = mode;
        Substate = 0;
    }
}
