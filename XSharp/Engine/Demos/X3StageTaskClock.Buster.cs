using System;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;

namespace XSharp.Engine.Demos;

internal sealed partial class X3StageTaskClock
{
    // $01:8FF4, group $9E flight cells on the player weapon transfer list.
    internal static ReadOnlySpan<byte> BusterUploads(int pose) => pose switch
    {
        2 or 4 => [5, 5],
        3 => [6, 5],
        _ => []
    };

    private sealed partial class Sweep
    {
        private bool FullShot(ushort page, Actor old, Actor now)
        {
            var shot = old.Buster;
            if (shot is not { Routine: 2, State: 2, Substate: 1, HitboxAddress: 0xB867 } ||
                now.Buster is not { Id: 3, HitboxAddress: 0xB867 } || !old.Right || !now.Right ||
                !old.Visible || old.Priority != 4 || old.Motion.Vx != 2048 ||
                Move(page, old.Motion, X3MotionKind.HorizontalOnly) != now.Motion) return false;
            bool moving = Check(page, now, X3WindowKind.Ordinary);
            if (moving != now.Visible || moving != now.Buster.CanDamage) return false;
            if (moving)
            {
                if (X3BusterTrailControl.ShouldEmit(game.Player.X3TaskCounter))
                {
                    // $01:9105 searches the short pool before any effects
                    // have moved. $02:D85E checks both occupancy bytes.
                    int slot = System.Numerics.BitOperations.TrailingZeroCount(~small);
                    if (slot >= 40 || !after.Actors.TryGetValue((ushort)(0x1818 + 32 * slot), out var created) ||
                        created.Owner is not X3BusterTrailEffect trail || trail.Emitter != now.Owner) return false;
                    small |= 1UL << slot;
                    bodies += 46 + 86 + 62 + 46 + 174 * slot + 68 + 22 + 44 + 638 + 42 + 66 - 6;
                }
                Submit(0x9E, now.Buster.AnimationFrame, now.Y, now.Right, false);
            }
            else if (now.Buster is not { Routine: 8, State: 4 }) return false;

            // $01:905F advances the animation. $8FF4 consumes the new
            // image before the window test. $900E inhibits a retired shot
            // before $90F1 writes its final contact rectangle.
            bool expired = shot.AnimationRemaining == 1;
            display += X3AnimationTick.MinimumCycles(page, expired);
            if (expired && (shot.AnimationFlags & 128) != 0) display += X3AnimationTick.LoopCycles(page);
            display += 232;
            if (expired)
            {
                int packets = BusterUploads(now.Buster.AnimationFrame).Length;
                if (packets == 0) return false;
                display += 712 + 1100 * packets - 18;
            }
            bodies += 30 + 62 + 30 + 62 + 52 + 62 + 62 + 42 + 62 + 62
                + (moving ? 116 + 24 : 52 + 146) + 196 + 42 + 44;
            shots[(page - 0x10D8) / 64] = new(3, (byte)(moving ? 0 : 4), Box(now, 0x66, now.Buster.HitboxAddress));
            return true;
        }

        private bool BusterTrail(ushort page, Actor old, Actor now, bool had)
        {
            if (now.Owner is not X3BusterTrailEffect { Compound: false } || !now.Right) return false;
            if (had)
            {
                // $01:8821. The particle can outlive its parent.
                if (!old.Right || Move(page, old.Motion, X3MotionKind.SubtractSigned, ax: 40) != now.Motion)
                    return false;
                bodies += 52 + 52;
            }
            else
            {
                // $01:87B8 starts the script, reads the emitter three
                // times and advances the RNG even though it discards the
                // result. Acceleration precedes the first displacement.
                if (now.Image != 0 || now.Motion.Vy != 0 ||
                    Move(page, new(0, 0, 1536, 0), X3MotionKind.SubtractSigned, ax: 40).Vx != now.Motion.Vx)
                    return false;
                const int emitter = 62 + 164 + 44;
                bodies += 290 + 62 + 1178 + 16 + 3 * emitter + 60 + 62 + 332 + 44 + 208 + 100 + 464;
            }
            bodies += 166 + 76 + 62 + 62 + 32;
            Tick(page, old, now, !had);
            Draw(page, now, now);
            return true;
        }
    }
}
