using XSharp.Enemies.X3;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Gameplay;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed partial class FrostActorWalk
    {
        private readonly record struct Slot(byte Family, Entity? Owner = null, X3ActorMotion Motion = default,
            byte Phase = 0, long Age = 0, bool Visible = false, byte Priority = 0, int Health = 0, byte Timer = 0,
            ushort Limit = 0, byte[]? Equipment = null);

        public int Moves { get; private set; }
        public int Steering { get; private set; }

        private static Slot Capture(byte family, Entity entity)
        {
            var position = entity.Origin;
            var velocity = entity is Sprite sprite ? sprite.Velocity : default;
            var motion = new X3ActorMotion((position.X.RawValue >> 8) & 0xFFFFFF,
                (position.Y.RawValue >> 8) & 0xFFFFFF, (short)(velocity.X.RawValue >> 8),
                (short)-(velocity.Y.RawValue >> 8));
            var flight = (entity as X3FrostShieldWeapon)?.TraceController;
            byte priority = entity is Sprite actor ? actor.ReleasedQueue ?? (byte)0 : (byte)0;
            return new(family, entity, motion, flight?.Phase ?? 0, entity.FrameCounter, entity is Sprite { Visible: true },
                priority, entity is Sprite body ? body.Health.Floor() : 0, (byte)(flight?.Timer ?? 0));
        }

        private SweepInput ProjectMotion(SweepInput sweep, Dictionary<ushort, Slot> before,
            Dictionary<ushort, Slot> after, byte pad)
        {
            var moves = new List<MotionCall>();
            var steering = new List<SteeringCall>();
            void Visit(ushort page)
            {
                if (!before.TryGetValue(page, out var old) || !after.TryGetValue(page, out var now)) return;
                var start = old.Motion;
                var finish = now.Motion;
                // In the dry prefix every call moves at least one subpixel.
                // The rotor, its arcs and the charge companion move through
                // their own routines rather than $02:D6F8..D831.
                if (start.X == finish.X && start.Y == finish.Y) return;
                X3ActorMotionClock entry;
                switch (old.Owner)
                {
                    case Player:
                        // The player dispatch chooses horizontal speed first.
                        // Releasing jump and the first fall after a ceiling
                        // hit clear upward velocity before gravity.
                        bool air = finish.Vy != 0;
                        start = start with
                        {
                            Vx = finish.Vx,
                            Vy = !air || start.Vy > 0 && finish.Vy < 0 ? (short)0 : start.Vy
                        };
                        entry = air ? new(page, X3MotionKind.SubtractBoth, 0, 64)
                            : new(page, X3MotionKind.HorizontalOnly, 0, 0);
                        break;
                    case X3FrostShieldWeapon:
                        if (old.Phase == 2)
                        {
                            // $01:A7BF adjusts vertical speed after the
                            // signed horizontal integration in this pass.
                            var flight = new X3FrostFlightClock(page, old.Timer, start.Vy, pad);
                            var (timer, speed) = flight.Advance(out _);
                            steering.Add(new(flight, timer, speed));
                        }
                        entry = old.Phase switch
                        {
                            0 => new(page, X3MotionKind.HorizontalOnly, 16, 0),
                            2 => new(page, X3MotionKind.SubtractSigned, start.Vx > 0 ? (byte)240 : (byte)16, 0),
                            4 => new(page, X3MotionKind.SubtractBoth, 0, 32),
                            _ => throw new InvalidDataException($"Unreviewed Frost phase {old.Phase}.")
                        };
                        break;
                    case X3DashDust:
                        entry = new(page, X3MotionKind.SubtractXAddY, 0, 16);
                        break;
                    case X3FrostFragment or CrablasterShellPiece:
                        entry = new(page, X3MotionKind.SubtractBoth, 0, 48);
                        break;
                    case CrablasterShot:
                        entry = new(page, X3MotionKind.SubtractBoth, 0, 0);
                        break;
                    case EarthCommander:
                        entry = new(page, X3MotionKind.VelocityOnly, 0, 0);
                        break;
                    case SmallHealthRecover or BigHealthRecover:
                        entry = new(page, X3MotionKind.SubtractBoth, 0, 55);
                        break;
                    default:
                        return;
                }
                Assert.Same(old.Owner, now.Owner);
                var step = entry.Advance(start, out _);
                Assert.Equal(finish.X, step.X);
                // Terrain adjusts the integer coordinate after integration.
                // The arrival fraction survives the correction.
                var contact = sweep.Terrain?.Contacts?.SingleOrDefault(c => c.Page == page);
                if (contact != null)
                {
                    Assert.Equal(step.Y >> 8, contact.Actor[8] | contact.Actor[9] << 8);
                    Assert.Equal(finish.Y, contact.Y << 8 | (step.Y & 255));
                }
                else Assert.Equal(finish.Y, step.Y);
                moves.Add(new(entry, start, step));
            }

            Visit(0x09D8);
            foreach (var (first, stride, count) in Pools)
                for (int i = 0; i < count; ++i)
                    Visit((ushort)(first + i * stride));
            Assert.NotNull(sweep.Display);
            Assert.Equal(sweep.Display.Steering, steering);
            sweep = sweep with { Display = sweep.Display with { Steering = steering.ToArray() } };
            Steering += steering.Count;
            if (moves.Count == 0)
            {
                Assert.Null(sweep.Motion);
                return sweep;
            }
            Assert.NotNull(sweep.Motion);
            Assert.Equal(sweep.Motion.Moves, moves);
            Moves += moves.Count;
            return sweep with { Motion = sweep.Motion with { Moves = moves.ToArray() } };
        }
    }
}
