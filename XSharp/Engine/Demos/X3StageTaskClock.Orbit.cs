using System;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;

namespace XSharp.Engine.Demos;

internal sealed partial class X3StageTaskClock
{
    // $05:DCF0, the shared cell for all three orbiters.
    internal static ReadOnlySpan<byte> OrbUploads(int pose) => pose == 7 ? [8, 8] : [];

    private sealed partial class Sweep
    {
        private int? coreDelta;

        // $01:C42F. Neither supported path admits a fusible full shot.
        private int OrbScan() => 46 + before.Orbs * 324 + (shots.Length - before.Orbs) * 220 - 30 + 36 + 42;

        private bool LaunchOrb(ushort page, Actor now)
        {
            if (!before.StartsOrbit(after) || page > 0x1198 || now.Orb is not { Sheet: 0x3A, Routine: 2, State: 0 } ||
                now.Right != after.Actors[PlayerPage].Right) return false;

            // $01:C100 starts the carrier and reserves variants 3, 2, 1 in that order.
            int slot = (page - 0x10D8) / 64;
            bool core = slot == 0;
            if (now.Orb.Variant != (core ? 0 : 4 - slot)) return false;
            if (core)
            {
                if (now.Priority != 12 || now.Orb.AccelerationTimer != 16) return false;
                // Each $02:D8C4 call walks one more occupied weapon slot.
                bodies += 3044 + (now.Right ? 712 : 698);
                for (int i = 1; i <= 3; i++) bodies += 180 + 174 * i;
                bodies += 2 * 680; // $01:C152 repeats the child setup twice.
            }
            else
            {
                if (now.Orb is not { PatternTimer: 1, AnimationFrame: 7 }) return false;
                // $01:C528 fills the history page. Each $C4F2 search starts
                // at $1818 and can step over a newly allocated reader.
                bodies += 1568 + 13704 + 1782; // Setup, history fill and two successful reservations.
                bodies += 568 + 124 + X3AnimationStart.BaseCycles + 100; // Pattern and first cell.
                for (int subtype = 1; subtype >= 0; subtype--)
                {
                    int index = System.Numerics.BitOperations.TrailingZeroCount(~small);
                    if (index >= 40 || !after.Actors.TryGetValue((ushort)(0x1818 + 32 * index), out var reader) ||
                        reader.Owner is not X3ArmOrbTrail trail || trail.Producer != now.Owner ||
                        trail.Subtype != subtype) return false;
                    bodies += 174 * index;
                    small |= 1UL << index;
                }
                // $01:C2ED requests the shared graphics only for variant one.
                if (now.Orb.Variant == 1) bodies += 18 + 3182;
            }

            return DisplayOrb(page, now, core);
        }

        private bool ArmOrb(ushort page, Actor old, Actor now, bool had)
        {
            bool core = now.Orb.Variant == 0;
            // The receiver checks occupancy and +$30 even on the
            // offscreen dispatch and throughout the history drain.
            shots[(page - 0x10D8) / 64] = new(0x1D, now.Orb.DamageFlags,
                Box(now, (byte)(now.Right ? 0x66 : 0x26), (ushort)(core ? 0xBB1A : 0xBB1E)));
            if (!had) return LaunchOrb(page, now);

            var entry = old.Orb;
            if (entry.Sheet != 0x3A || entry.Variant != now.Orb.Variant ||
                entry.DamageFlags != now.Orb.DamageFlags || old.Right != now.Right) return false;
            if (entry.Routine == 10 && !core)
            {
                // $01:C38E writes the end marker before the first decrement.
                if (now.Orb is not { Routine: 10, State: 1 } || old.Motion != now.Motion) return false;
                if (entry.State == 0)
                {
                    if (now.Orb.PatternTimer != 30) return false;
                    bodies += 580;
                }
                else
                {
                    if (entry.State != 1 || now.Orb.PatternTimer != entry.PatternTimer - 1) return false;
                    bodies += 398;
                }
                return true;
            }
            if (entry is not { Routine: 2, State: 0 }) return false;
            if (!old.Visible)
            {
                // Both paths consume the previous window result. The
                // core still scans all nine weapon slots before returning.
                if (now.Orb is not { Routine: 10, State: 0 } || old.Motion != now.Motion) return false;
                bodies += core ? 220 + OrbScan() + 22 + 46 + 90 : 312;
                return true;
            }
            if (now.Orb is not { Routine: 2, State: 0 }) return false;
            if (core)
            {
                if (coreDelta.HasValue || now.Priority != 12 || before.FullShots != 0) return false;
                int timer = System.Math.Max(0, entry.AccelerationTimer - 1);
                if (now.Orb.AccelerationTimer != timer) return false;
                // $01:C1CD changes acceleration on the final decrement.
                // The unclamped velocity moves X before $C1E2/$C1F3.
                var step = Move(page, old.Motion, old.Right ? X3MotionKind.AddXSubtractY : X3MotionKind.SubtractBoth,
                    ax: (byte)(timer == 0 ? 64 : 8));
                bool clamp = old.Right ? step.Vx > 1280 : step.Vx <= -1280;
                short vx = clamp ? (short)(old.Right ? 1280 : -1280) : step.Vx;
                if ((step with { Vx = vx }) != now.Motion) return false;
                coreDelta = (now.X - old.X) << 8;
                bodies += 220 + OrbScan() + 22 + (entry.AccelerationTimer switch { 0 => 104, 1 => 204, _ => 164 });
                bodies += old.Right ? 114 + (clamp ? 192 : 160) : 108 + (clamp ? 214 : 160);
            }
            else
            {
                // $01:C3BE consumes the next six-byte pattern entry.
                // $C3EA adds the core's integer displacement separately.
                if (!coreDelta.HasValue || entry.PatternTimer != 1 || now.Orb.AnimationFrame != 7) return false;
                var pattern = X3BusterAnimationData.ArmOrbPattern;
                if (entry.PatternIndex >= pattern.Length) return false;
                bool wrap = pattern[entry.PatternIndex] == 0;
                int index = wrap ? 0 : entry.PatternIndex;
                if (now.Orb.PatternIndex != index + 6 || now.Priority != pattern[index + 1]) return false;
                var motion = Move(page, old.Motion with { Vx = now.Motion.Vx, Vy = now.Motion.Vy },
                    X3MotionKind.VelocityOnly);
                if ((motion with { X = (motion.X + coreDelta.Value) & 0xFFFFFF }) != now.Motion) return false;
                int patternRead = 144 + 382 + 42 + (wrap ? 30 + 22 + 30 + 32 + 16 : 0);
                bodies += 70 + 76 + 52 + 30 + 62 + 46 + 406 + 42 + 22 + 46 + patternRead
                    + 62 + 24 + 278 + 42 + 46 + 578 + 42 + 32;
            }

            return DisplayOrb(page, now, core);
        }

        private bool DisplayOrb(ushort page, Actor now, bool core)
        {
            if (Check(page, now, X3WindowKind.Ordinary) != now.Visible) return false;
            if (!core && now.Visible) Submit(0x3A, 7, now.Y, now.Right, false);
            return true;
        }

        private bool Trail(ushort page, Actor now, X3ArmOrbTrail reader, bool had)
        {
            // $01:8756 reads the circular history after the camera has moved.
            if (reader.Producer is not { OriginalState: { Routine: 2, State: 0 } or { Routine: 10 } } source ||
                (had ? now.Age < 1 : now.Age != 0 || !before.StartsOrbit(after) || reader.Selector != 0) ||
                reader.Selector is not (2 or 6) &&
                    (reader.Selector != 0 || now.X != 0x7F00 || now.Y != 0x7F00 || reader.Submitted)) return false;
            var point = now with { Priority = reader.Selector };
            if (Check(page, point, X3WindowKind.Ordinary) != reader.Submitted) return false;
            // $01:8756 binds the reader script before the first empty sample.
            bodies += had ? 54 + 52 : 360 + X3AnimationStart.BaseCycles;
            bodies += 468 + 346 + 32;
            if (reader.Submitted) Submit(0x3A, 8, now.Y, source.Direction == Direction.RIGHT, false);
            return true;
        }
    }
}
