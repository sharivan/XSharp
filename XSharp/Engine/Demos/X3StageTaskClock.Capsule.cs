using XSharp.Engine.Entities;
using XSharp.Engine.Parity;

namespace XSharp.Engine.Demos;

internal sealed partial class X3StageTaskClock
{
    private sealed partial class Sweep
    {
        private bool Capsule(ushort page, Actor old, Actor now)
        {
            // $07:C1D6 advances the extension or reselects the final
            // open cell while the cooldown is still active.
            if (old.Motion != now.Motion || old.Health != now.Health || !old.Visible ||
                !now.Visible || !Check(page, now, X3WindowKind.Ordinary)) return false;
            int action;
            if (old.Enemy.Phase == 4 && now.Enemy.Phase == 4 && now.Enemy.Volley == old.Enemy.Volley - 1)
                action = 162 + 16 + 62 + 1178 + 66;
            else if (old.Enemy.Phase == 2 && now.Enemy.Phase == 2 && now.Enemy.Volley == old.Enemy.Volley + 1)
                action = 52;
            else if (old.Enemy is { Phase: 2, Volley: 14 } && now.Enemy is { Phase: 3, Volley: 1 } &&
                     CapsuleRelease(page, now, out int launch))
                action = 130 + 16 + 62 + 1178 + 46 + launch + 68 + 44;
            else return false;
            var box = Box(now, Facing(now), 0xC079);
            if (!Scan(page, old, box) || Pair(page, box).Hit) return false;
            Tick(page, old, now);
            bodies += 30 + 62 + 74 + 62 + 76 + 62 + action + 42 + 98 + 60 + 62 + 22 + 62 + 62 + 454 + 42 + 44;
            Submit(0x2B, now.Image, now.Y, now.Right, now.Owner is Sprite { UpsideDown: true });
            return true;
        }

        private bool CapsuleRelease(ushort page, Actor now, out int cost)
        {
            // $07:C24E allocates after the projectile pass. $02:D8DE
            // charges one search step for each occupied slot.
            cost = 22 + 62 + 46;
            for (ushort slot = 0x1318; slot < 0x1518; slot += 64)
            {
                if (before.Actors.ContainsKey(slot))
                {
                    cost += 174;
                    continue;
                }
                cost += 68 + 98 + 44 + 562 + 378 + 62 + 422 + 44 + 22 + 42;
                return after.Actors.TryGetValue(slot, out var shot) &&
                    shot.Enemy is { Family: 0x0A, Phase: 255 } && shot.Enemy.Parent == page &&
                    shot.X == now.X && shot.Y == now.Y + (now.Owner is Sprite { UpsideDown: true } ? 8 : -8);
            }
            return false;
        }

        private bool CapsuleShot(ushort page, Actor old, Actor now)
        {
            // $04:F2B4 runs the active motion branch. A blinking spark
            // still runs the player check, but can skip the submission.
            const ushort shape = 0xD211;
            if (old.Enemy.Volley != now.Enemy.Volley + 1) return false;
            bool waiting = old.Enemy.Phase == 6;
            int flight = 62 + 62 + 52 + 42;
            if (waiting)
            {
                if (now.Enemy.Phase != 6) return false;
                flight = 272 + 42;
                // $04:F40F checks the launching owner during suspension.
                if (old.Motion != now.Motion || !before.Actors.TryGetValue(old.Enemy.Parent, out var parent) ||
                    parent.Enemy.Family != 0x16 || !old.Visible) return false;
            }
            else if (now.Enemy is { Phase: 2, Stage: 4 })
            {
                if (!SparkOnFloor(page, old, now, shape, out flight)) return false;
            }
            else if (old.Enemy.Phase != 0 || now.Enemy.Phase != 0 || now.Enemy.Volley < 16 ||
                Move(page, old.Motion, X3MotionKind.VelocityOnly) != now.Motion ||
                Terrain(page, old, now, shape) != 0) return false;
            int submit = 62;
            int request = waiting ? 90 : 196;
            if (!waiting && now.Enemy.Volley < 48)
            {
                bool slow = now.Enemy.Volley < 32;
                bool draw = (now.Enemy.Volley & (slow ? 3 : 1)) == 0;
                // $04:F5AE selects the blink mask before $F606.
                // The two signed speed lookups in the surface path
                // each take a BRA for a nonnegative component.
                int speed = now.Enemy.Phase == 0 ? 52 + 42 :
                    408 + (now.Motion.Vx < 0 ? 0 : 16) + (now.Motion.Vy < 0 ? 0 : 16);
                request = (slow ? 260 : 228) + 38 + 46 + speed + (draw ? (slow ? 60 : 82) : 66);
                submit = draw ? 62 : 0;
            }
            if (Pair(page, Box(now, Facing(now), shape)).Hit ||
                (submit != 0 && Check(page, now, X3WindowKind.Ordinary)) != now.Visible) return false;
            Tick(page, old, now);
            if (old.Image == 22 && now.Image == 20) display += X3AnimationTick.LoopCycles(page);
            bodies += 30 + 62 + 30 + 62 + flight + 62 + 62 + 454
                + 46 + request + submit + 42 + 46 + 46 + 182 + 42 + 42 + 44;
            if (now.Visible) Submit(0x2B, now.Image, now.Y, now.Right, now.Owner is Sprite { UpsideDown: true });
            return true;
        }

        private bool Caterpillar(ushort page, Actor old, Actor now)
        {
            // $07:A35A waits with the tread stopped before descending.
            if (old.Enemy.Phase != 0 || now.Enemy.Phase != 0 || old.Enemy.Volley != now.Enemy.Volley + 1 ||
                old.Motion != now.Motion || old.Health != now.Health || !old.Visible || !now.Visible) return false;
            var box = Box(now, (byte)(now.Right ? 0x6F : 0x2F), 0xBD1B);
            if (!Scan(page, old, box) || Pair(page, box).Hit || !Check(page, now, X3WindowKind.Ordinary)) return false;
            Tick(page, old, now);
            bodies += 52 + 62 + 104 + 62 + 158 + 42 + 62 + 22 + 62 + 62 + 454 + 62 + 52 + 42 + 44;
            Submit(0x1F, now.Image, now.Y, now.Right, false);
            return true;
        }

        private bool Tread(ushort page, Actor now)
        {
            // $02:F9B4 copies the body coordinates in the short-slot pass.
            if (now.Enemy is not { Phase: 4, Volley: 5, Stage: 1 } ||
                !after.Actors.TryGetValue(now.Enemy.Parent, out var parent) ||
                parent.Enemy is not { Family: 0x0B, Phase: 0 } || parent.X != now.X || parent.Y != now.Y ||
                !Check(page, now with { Priority = 6 }, X3WindowKind.Ordinary)) return false;
            bodies += 98 + 30 + 62 + 168 + 42 + 380 + 90 + 32;
            Submit(0x1F, now.Enemy.Volley, now.Y, parent.Right, false);
            return true;
        }
    }
}
