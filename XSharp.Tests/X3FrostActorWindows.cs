using XSharp.Enemies.X3;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Gameplay;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed partial class FrostActorWalk
    {
        private int cameraLeft = game.Camera.Left.Floor();
        private int cameraTop = game.Camera.Top.Floor();
        private readonly byte[] lists = new byte[8192];
        public int Checks { get; private set; }
        public int Flicker { get; private set; }

        private SweepInput ProjectWindows(SweepInput sweep, Dictionary<ushort, Slot> before,
            Dictionary<ushort, Slot> after)
        {
            var checks = new List<WindowCall>();
            var flicker = new List<FlickerCall>();
            lists.AsSpan(0xE8, 6).Clear();
            var (left, top) = (cameraLeft, cameraTop);
            cameraLeft = game.Camera.Left.Floor();
            cameraTop = game.Camera.Top.Floor();

            void Visit(ushort page)
            {
                bool had = before.TryGetValue(page, out var old);
                bool has = after.TryGetValue(page, out var now);
                if (!had && !has) return;
                var actor = has ? now : old;
                bool Check(X3WindowKind kind, X3ActorMotion motion)
                {
                    var entry = new X3ActorWindowClock(kind, page, (ushort)(motion.X >> 8), (ushort)(motion.Y >> 8),
                        (ushort)left, (ushort)top, 0, actor.Priority);
                    bool result = entry.Advance(lists, out _);
                    checks.Add(new(entry, result));
                    return result;
                }
                void Draw(X3ActorMotion motion, X3WindowKind kind = X3WindowKind.Ordinary)
                    => Assert.Equal(now.Visible, Check(kind, motion));

                if (page >= 0x1D18)
                {
                    if (had && !game.Freezing) Check(X3WindowKind.Lifetime, old.Motion);
                    return;
                }
                if (actor.Owner is X3FrostFragment or CrablasterShellPiece)
                {
                    if (!had) return;
                    // During recovery $2B replays its previous submission.
                    // $37 still executes the lifetime and flicker routines.
                    if (game.Freezing && actor.Owner is CrablasterShellPiece)
                    {
                        if (old.Visible) Draw(old.Motion);
                        return;
                    }
                    Assert.Equal(has, Check(X3WindowKind.Lifetime, old.Motion));
                    if (!has) return;
                    byte alternate = (byte)((page - 0x1818) & 32);
                    var gate = new X3EffectDisplayGate(page, alternate, (byte)now.Age);
                    flicker.Add(new(gate, gate.Submitted));
                    if (gate.Submitted) Draw(now.Motion);
                    return;
                }
                if (!has) return;
                switch (now.Owner)
                {
                    case X3GravityWellPlatform:
                        if (!game.Freezing) Draw(now.Motion);
                        break;
                    case X3DashDust or X3GroundDashSpark:
                        if (had) Draw(now.Motion);
                        break;
                    case X3SmallExplosionEffect or X3FrostShieldWeapon or ChargingEffect:
                        Draw(now.Motion);
                        break;
                    case Crablaster or EarthCommander:
                        if (now.Age >= 2)
                            Draw(now.Motion, game.Freezing ? X3WindowKind.Large : X3WindowKind.Ordinary);
                        break;
                    case EarthCommanderRotor or EarthCommanderArc:
                        // The body follows the projectile sweep. It writes
                        // the position used on the rotor's next visit.
                        bool rotor = now.Owner is EarthCommanderRotor;
                        if (now.Age < (rotor ? 3 : 2)) break;
                        if (!rotor && !before.Values.Any(s => s.Owner is EarthCommander && s.Visible)) break;
                        var position = rotor ? old.Motion : now.Motion;
                        if (!held && !Check(X3WindowKind.Lifetime, position)) break;
                        Draw(position);
                        break;
                    case CrablasterShot:
                        // Both sparks hit terrain before their flashing
                        // phase. An impact returns before $02:D636.
                        if (now.Age >= 2 && (Material.Value(now.Motion.X >> 8, now.Motion.Y >> 8) & 15) == 0)
                            Draw(now.Motion);
                        break;
                    case SmallHealthRecover or BigHealthRecover:
                        if (!had) break;
                        if (now.Age > 1) Check(X3WindowKind.Lifetime, old.Motion);
                        if (now.Age == 2 || held) break;
                        // $01:D75A submits before correcting support.
                        var move = sweep.Motion?.Moves.SingleOrDefault(m => m.Entry.Page == page);
                        Draw(move?.After ?? now.Motion);
                        break;
                }
            }

            foreach (var (first, stride, count) in Pools)
            {
                // Effects and event markers use the camera after its
                // update. Earlier actors read the previous origin.
                if (first == 0x1818) (left, top) = (cameraLeft, cameraTop);
                for (int i = 0; i < count; ++i)
                    Visit((ushort)(first + i * stride));
            }
            Assert.NotNull(sweep.Visibility);
            Assert.Equal(sweep.Visibility.Checks, checks);
            Checks += checks.Count;
            Assert.NotNull(sweep.Display);
            Assert.Equal(sweep.Display.Flicker, flicker);
            Flicker += flicker.Count;
            return sweep with
            {
                Visibility = sweep.Visibility with { Checks = checks.ToArray() },
                Display = sweep.Display with { Flicker = flicker.ToArray() }
            };
        }
    }
}
