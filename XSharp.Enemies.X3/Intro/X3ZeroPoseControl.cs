using XSharp.Engine.Entities;
using XSharp.Enemies.Common.Native;

namespace XSharp.Enemies.X3;

/// <summary>Zero's group $4A has its own air and dash tails. An input
/// change can select another row with the current phase in its low bits.
/// These cells advance in simulation, independently of render calls.</summary>
[XSharp.Serialization.Serializable]
internal sealed class X3ZeroPoseControl
{
    internal const int Scripts = 0x3FCC74;
    private NativeSpriteAnimation animation = new();
    private byte? selector;
    internal int Pose { get; private set; }
    internal byte Remaining => selector.HasValue ? animation.Remaining : (byte)0;

    internal void Advance(Player player, Func<int, bool, int> read)
    {
        var (image, action) = player.X3ZeroPose;
        if (player.OnLadder && action == null || player.PostDashing && action is 0x66 or 0x16)
            return; // entry request keeps the outgoing frame and timer
        if (selector is 0x29 or >= 0x76 and <= 0x79 && (player.Standing || player.Falling))
        {
            // $04:9F0F, $9FE5 and $9FF5 leave the last rung on screen.
            selector = null;
            return;
        }
        if (action is 0x53 or 0x03)
        {
            // $04:8926 binds the third cell without spending the timer.
            animation.Set(Scripts, action.Value, read);
            selector = (byte)(action.Value - 2);
            Pose = animation.Frame;
            return;
        }
        if (player.WallSliding && image is >= 25 and <= 27 or >= 34 and <= 36)
        {
            // Fall advances before requesting slide, including the extra
            // hair cell that does not occur on X's shorter row.
            action = (byte)(player.Shooting ? 0x05 : 0x55);
        }
        bool tick = action switch
        {
            0x76 => player.PreLadderClimbing && selector == action,
            0x77 or 0x78 => player.CurrentAnimation.CurrentFrame > 0,
            0x79 => player.LadderMoving,
            0x5A => selector == action && player.PostDashing,
            _ => true
        };
        Advance(image, action, read, tick);
    }

    internal void Advance(byte image, byte? action, Func<int, bool, int> read, bool tick = true)
    {
        if (action is not byte next)
        {
            selector = null;
            Pose = image;
            return;
        }
        if (selector != next)
        {
            // $04:A3DC and $04:A5E8 save +$13 across the row change.
            // $04:9F7C and $04:A003 restart ladder fire and motion.
            if (selector is byte old && next is 1 or 5 or 0x16 or 0x51 or 0x55 or 0x66 &&
                System.Math.Abs(old - next) == 0x50)
                animation.Rebind(Scripts, next + (animation.Flags & 15), read);
            else
                animation.Set(Scripts, next, read);
            selector = next;
        }
        if (tick)
            animation.Advance(0x3F0000, read);
        Pose = animation.Frame;
    }
}
