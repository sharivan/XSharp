using System;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;

namespace XSharp.Engine.Demos;

internal sealed partial class X3StageTaskClock
{
    private sealed partial class Sweep
    {
        private int? coreDelta;

        private bool ArmOrb(ushort page, Actor old, Actor now)
        {
            var entry = old.Orb;
            if (entry is not { Routine: 2, State: 0, Sheet: 0x3A } ||
                now.Orb is not { Routine: 2, State: 0 } || entry.Variant != now.Orb.Variant ||
                entry.DamageFlags != now.Orb.DamageFlags || old.Right != now.Right) return false;
            bool core = entry.Variant == 0;
            if (core)
            {
                // $01:C42F scans all nine slots before the core moves.
                // EligibleAir excludes every potentially fusible shot.
                if (coreDelta.HasValue || entry.AccelerationTimer != 0 || old.Right ||
                    old.Motion.Vx != -1280 || now.Priority != 12) return false;
                int scan = 46 + before.Orbs * 324 + (shots.Length - before.Orbs) * 220 - 30 + 36 + 42;
                // $C1D1 applies acceleration to position before clamping velocity.
                var motion = Move(page, old.Motion, X3MotionKind.SubtractBoth, ax: 64);
                if ((motion with { Vx = -1280 }) != now.Motion) return false;
                coreDelta = (now.X - old.X) << 8;
                bodies += 52 + 76 + 46 + 46 + scan + 22 + 52 + 52 + 46 + 62 + 160 + 22 + 32;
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

            if (!Check(page, now, X3WindowKind.Ordinary)) return false;
            if (!core) Submit(0x3A, 7, now.Y, now.Right, false);
            shots[(page - 0x10D8) / 64] = new(0x1D, now.Orb.DamageFlags,
                Box(now, (byte)(now.Right ? 0x66 : 0x26), (ushort)(core ? 0xBB1A : 0xBB1E)));
            return true;
        }

        private bool Trail(ushort page, Actor now, X3ArmOrbTrail reader)
        {
            // $01:8756 reads the circular history after the camera has moved.
            if (reader.Producer is not { OriginalState: { Routine: 2, State: 0 } } source ||
                now.Age < 3 || reader.Selector is not (2 or 6)) return false;
            var point = now with { Priority = reader.Selector };
            if (Check(page, point, X3WindowKind.Ordinary) != reader.Submitted) return false;
            bodies += 54 + 52 + 468 + 346 + 32;
            if (reader.Submitted) Submit(0x3A, 8, now.Y, source.Direction == Direction.RIGHT, false);
            return true;
        }
    }
}
