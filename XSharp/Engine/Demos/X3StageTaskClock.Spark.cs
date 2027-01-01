using XSharp.Engine.Parity;

namespace XSharp.Engine.Demos;

internal sealed partial class X3StageTaskClock
{
    private sealed partial class Sweep
    {
        private ushort reflectedSpark;

        private bool SparkOnFloor(ushort page, Actor old, Actor now, ushort shape, out int flight)
        {
            flight = 0;
            if (now.Enemy.Volley is < 16 or >= 32 || now.Motion.Vx != -170) return false;
            if (old.Enemy is { Phase: 2, Stage: 4 })
            {
                // $04:F308 uses X alone. $C126 still uses the sign of
                // the retained vertical word when integer Y is unchanged.
                var tangent = Move(page, old.Motion, X3MotionKind.HorizontalOnly);
                if (tangent != now.Motion || Terrain(page, old, now, shape) != 4) return false;
                flight = 46 + 62 + 62 + 108 + 42;
                return true;
            }
            if (old.Enemy.Phase != 0 || old.Motion.Vx >= 0 || now.Motion.Vy != 170) return false;
            var moved = Move(page, old.Motion, X3MotionKind.VelocityOnly);
            var floor = TerrainContact(page, old, now with { Motion = moved }, shape);
            if (floor.Flags != 4 || now.X != floor.X || now.Y != floor.Y ||
                (moved.X & 255) != (now.Motion.X & 255) || (moved.Y & 255) != (now.Motion.Y & 255)) return false;

            // $04:F50E saves the corrected integer Y and probes one
            // pixel lower. The previous X remains the pre-movement X.
            var previous = old with { Motion = old.Motion with { Y = now.Motion.Y } };
            var settle = now with { Motion = moved with { Y = now.Motion.Y + 256 } };
            var support = TerrainContact(page, previous, settle, shape);
            if (support.Flags != 4 || support.X != now.X || support.Y != now.Y ||
                !SplitSpark(page, now, out int split)) return false;
            flight = 62 + 62 + 46 + 46 + 120 + 324 + 62 + 82 + 168 + 42 + 46 + 46 + split + 44 + 42;
            return true;
        }

        private bool SplitSpark(ushort page, Actor parent, out int cost)
        {
            // $04:F44E posts the opposite tangent before the parent's
            // blink debit. The copy inherits its own fraction bytes.
            cost = 22 + 62 + 46;
            if (reflectedSpark != 0) return false;
            for (ushort slot = 0x1318; slot < 0x1518; slot += 64)
            {
                if (before.Actors.ContainsKey(slot))
                {
                    cost += 174;
                    continue;
                }
                if (slot < page || !after.Actors.TryGetValue(slot, out var child) ||
                    child.Enemy is not { Family: 0x0A, Phase: 2, Stage: 4 } || child.Enemy.Volley != parent.Enemy.Volley + 1 ||
                    child.Motion.Vx != 512 || child.Motion.Vy != 0 || child.X != parent.X || child.Y != parent.Y ||
                    Check(slot, child, X3WindowKind.Ordinary) != child.Visible || child.Visible) return false;
                reflectedSpark = slot;
                cost += 68 + 98 + 44 + 1244 + 62 + 1178 + 62 + 58 + 42;
                return true;
            }
            return false;
        }

        private bool ReflectedSpark(ushort page, Actor now)
        {
            // $04:F254 rebinds selector seven and returns without a
            // second motion step, contact check or window call.
            if (page != reflectedSpark || now.Image != 20 || now.Age != 0) return false;
            bodies += 30 + 62 + 166 + 62 + 266 + 122 + 62 + 1178 + 42 + 42 + 44;
            return true;
        }
    }
}
