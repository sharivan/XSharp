using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal enum CrashRoaderPhase
{
    Drive, Jump, Landing, Restart, Destroyed
}

/// <summary>X2 USA $2A:DD32..DE79. Speeds are signed 8.8, with positive up in the source.</summary>
[XSharp.Serialization.Serializable]
internal sealed class CrashRoaderMotion
{
    internal Vector Origin { get; private set; }
    internal Vector Velocity => (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
    internal Direction Facing { get; private set; }
    internal CrashRoaderPhase Phase { get; private set; }
    internal X2AnimationCursor Animation { get; } = new BodyAnimation();
    internal int Age { get; private set; }

    private short horizontal, upward;

    internal CrashRoaderMotion(Vector origin, Direction facing)
    {
        Origin = origin;
        Facing = facing;
        Animation.Set(1);
    }

    internal void Advance(Func<Vector, CollisionData> terrain)
    {
        // Initialization returns without entering the active dispatch or advancing the cursor.
        if (Age++ == 0 || Phase == CrashRoaderPhase.Destroyed)
            return;
        if ((int) terrain(Origin.RoundToFloor()) >= 0x33)
        {
            Phase = CrashRoaderPhase.Destroyed;
            return;
        }

        switch (Phase)
        {
            case CrashRoaderPhase.Drive:
                Drive(terrain);
                break;
            case CrashRoaderPhase.Jump:
                Jump(terrain);
                break;
            case CrashRoaderPhase.Landing:
                if (Animation.EndMarker)
                {
                    Animation.Set(4);
                    Phase = CrashRoaderPhase.Restart;
                }
                break;
            case CrashRoaderPhase.Restart:
                if (Animation.EndMarker)
                {
                    Animation.Set(1);
                    Phase = CrashRoaderPhase.Drive;
                }
                break;
        }
        Animation.Advance();
    }

    private void Drive(Func<Vector, CollisionData> terrain)
    {
        horizontal += (short) (Facing.GetHorizontalSignal() * 16);
        // D919/D93A integrate the accelerated speed before DDC8..DDE4 cap the stored word.
        var contacts = Move(terrain);
        horizontal = (short) System.Math.Clamp((int) horizontal, -640, 640);
        if ((contacts & 3) != 0)
        {
            horizontal = 0;
            upward = 1024;
            Animation.Set(2);
            Phase = CrashRoaderPhase.Jump;
        }
        else if ((contacts & 12) != 0)
            upward = 0;
    }

    private void Jump(Func<Vector, CollisionData> terrain)
    {
        var contacts = Move(terrain);
        if ((contacts & 12) != 0)
            upward = 0;
        if ((contacts & 4) != 0)
        {
            Animation.Set(3);
            Phase = CrashRoaderPhase.Landing;
        }
    }

    private int Move(Func<Vector, CollisionData> terrain)
    {
        var previous = Origin;
        bool wasNegative = upward < 0;
        upward = unchecked((short) (upward - 64));
        Origin += Velocity;
        if (Phase == CrashRoaderPhase.Jump && wasNegative != (upward < 0))
            Facing = Facing.Oposite();

        // $06:DC18, $08:CD5E. Test the leading edge only on integer X movement,
        // then vertical contact. Correction preserves both fractional bytes.
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        int dx = x - previous.X.Floor(), dy = y - previous.Y.Floor();
        int contacts = 0;
        if (dx != 0)
        {
            int edge = x + (dx < 0 ? -14 : 14);
            if (Solid(edge, y) || Solid(edge, y - 5) || Solid(edge, y + 5))
            {
                x = (edge & ~15) + (dx < 0 ? 30 : -15);
                contacts = dx < 0 ? 2 : 1;
            }
        }

        if (dy < 0 || dy == 0 && upward >= 0)
        {
            int head = y - 15;
            if (Solid(x, head) || Solid(x - 14, head) || Solid(x + 14, head))
            {
                y = (head & ~15) + 31;
                contacts |= 8;
            }
        }
        else
        {
            // The center floor probe gets four extra pixels and can follow slopes.
            int foot = y + 15;
            int sample = foot + 4;
            if (Floor(x, sample, true, out int floorY) || Floor(x - 14, sample, false, out floorY) ||
                Floor(x + 14, sample, false, out floorY))
            {
                y = floorY - 16;
                contacts |= 4;
            }
        }
        Origin = new Vector(x, y) + (Origin - Origin.RoundToFloor());
        return contacts;

        bool Solid(int px, int py) => ((int) terrain((px, py)) & 63) >= 51;

        bool Floor(int px, int py, bool center, out int surface)
        {
            var material = terrain((px, py));
            surface = py & ~15;
            // $08:D432 follows the ramp one tile above its base.
            int code = (int) material & 63;
            if (center && code is 0x39 or 0x3A &&
                SnesSlopeSurface.TryGetHeight(terrain((px, py - 16)), px & 15, out int upper))
            {
                surface += upper - 16;
                return true;
            }
            if (code is 19 or >= 51)
            {
                if (code is 0x3E or 0x3F) surface += 2;
                return true;
            }
            if (!center || !SnesSlopeSurface.TryGetHeight(material, px & 15, out int height))
                return false;
            surface += height;
            return py >= surface;
        }
    }

    [XSharp.Serialization.Serializable]
    private sealed class BodyAnimation : X2AnimationCursor
    {
        // Group 9B at $2F:BC1B. The jump loops on frame 2 while in flight.
        private static readonly X2AnimationScript[] Scripts =
        [
            new(0xBC32, [new(5, 0, 0), new(5, 128, 1)], 0),
            new(0xBC3A, [new(8, 0, 0), new(6, 128, 2)], 1),
            new(0xBC42, [new(16, 0, 3), new(6, 128, 0)], 0),
            new(0xBC4A, [new(16, 0, 0), new(5, 0, 4), new(5, 0, 0), new(5, 128, 4)], 0)
        ];

        protected override X2AnimationScript Script(byte id) => Scripts[id - 1];
    }
}
