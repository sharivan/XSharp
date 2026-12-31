using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Gameplay;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed partial class FrostActorWalk
    {
        public int Pairs { get; private set; }
        public int Scans { get; private set; }
        public int WeaponChecks { get; private set; }

        // Read the disabled counter at +30 without widening the engine's
        // movie format. The visible timer at +3A serves a different purpose.
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "normal")]
        private static extern ref X3FrostShieldControl NormalControl(X3FrostShieldWeapon shot);

        private static X3ActorCollider Box(X3ActorMotion position, byte flags, ushort descriptor) =>
            new((ushort)(position.X >> 8), (ushort)(position.Y >> 8), flags, descriptor);

        private static X3ReceiverWeapon?[] ReceiverShots(Dictionary<ushort, Slot> after)
        {
            var shots = new X3ReceiverWeapon?[9];
            for (int i = 0; i < shots.Length; ++i)
            {
                if (!after.TryGetValue((ushort)(0x10D8 + 64 * i), out var slot)) continue;
                var shot = Assert.IsType<X3FrostShieldWeapon>(slot.Owner);
                Assert.False(shot.Charged);
                var control = NormalControl(shot);
                var state = control.Snapshot;
                shots[i] = new(slot.Family, state.Disabled,
                    Box(slot.Motion, state.Right ? (byte)0x66 : (byte)0x26, control.HitboxAddress));
            }
            return shots;
        }

        private SweepInput ProjectCollisions(SweepInput sweep, Dictionary<ushort, Slot> before,
            Dictionary<ushort, Slot> after)
        {
            var pairs = new List<PairCall>();
            var scans = new List<ScanCall>();
            X3ReceiverWeapon?[]? shots = null;
            var player = game.Player;
            var probe = sweep.Terrain?.Contacts?.SingleOrDefault(c => c.Page == 0x09D8);
            ushort descriptor = probe == null
                ? player.Dashing ? (ushort)0xB418 : (ushort)0xB404
                : BinaryPrimitives.ReadUInt16LittleEndian(probe.Actor.AsSpan(32));
            var provisional = sweep.Motion?.Moves.SingleOrDefault(m => m.Entry.Page == 0x09D8);
            var target = Box(provisional?.After ?? after[0x09D8].Motion,
                player.Direction == Direction.RIGHT ? (byte)0x62 : (byte)0x22,
                descriptor);

            // Only ordinary draws enter these branches here. The receiver
            // runs before $02:D636 updates +0E, including on a rejected draw.
            foreach (var window in sweep.Visibility!.Checks)
            {
                if (window.Entry.Kind != X3WindowKind.Ordinary) continue;
                ushort page = window.Entry.Page;
                var now = after[page];
                before.TryGetValue(page, out var old);
                void Pair(X3ActorCollider first, X3ActorCollider second)
                {
                    var pair = new X3ActorPairClock(page, first, second);
                    var hit = pair.Advance(image.AsSpan(6 * 0x8000, 0x8000), out _);
                    pairs.Add(new(pair, hit));
                }
                X3ActorCollider? Scan(X3ActorCollider first, bool crab = false)
                {
                    shots ??= ReceiverShots(after);
                    var receiver = new X3ReceiverScanClock(page, (byte)old.Health, 0,
                        crab ? (byte)0x81 : old.Visible ? (byte)1 : (byte)0, crab ? (byte)0 : (byte)1, first);
                    var checks = new List<SlotPair>();
                    var (health, slot) = receiver.Advance(image.AsSpan(6 * 0x8000, 0x8000), shots,
                        out _, (weapon, hit) => checks.Add(new(weapon, hit)));
                    WeaponChecks += checks.Count;
                    scans.Add(new(receiver, shots, checks.ToArray(), slot, health));
                    return slot == 0 ? null : shots[(slot - 0x10D8) / 64]!.Value.Collider;
                }
                byte Facing(Sprite actor) => actor.Direction == Direction.RIGHT ? (byte)0x6B : (byte)0x2B;
                switch (now.Owner)
                {
                    case X3GravityWellPlatform:
                        Pair(Box(old.Motion, 0x2B, 0xC5D4), target);
                        break;
                    case Crablaster:
                        // Both destroying hits repeat $04:CC5C against
                        // the winning weapon to obtain the impact point.
                        var crab = Box(now.Motion, 0x2D, 0xBDC3);
                        Pair(crab, Scan(crab, true) ?? target);
                        break;
                    case EarthCommander body:
                        var box = Box(now.Motion, Facing(body), 0xBCD3);
                        Scan(box);
                        if (old.Visible) Pair(box, target);
                        break;
                    case EarthCommanderRotor when !held:
                        Scan(Box(old.Motion, 0x2B, 0xD14D));
                        break;
                    case CrablasterShot when !held && old.Visible:
                        Pair(Box(now.Motion, 0x2D, 0xD1F9), target);
                        break;
                    case EarthCommanderArc arc when !held && old.Visible:
                        Pair(Box(now.Motion, Facing(arc), 0xD17D), target);
                        break;
                    case SmallHealthRecover or BigHealthRecover:
                        if (now.Age <= 2 || old.Motion.Vy > 0 && now.Motion.Vy == 0) break;
                        Pair(Box(now.Motion, 0x24, now.Owner is SmallHealthRecover ? (ushort)0xD4CB : (ushort)0xD4D5), target);
                        break;
                }
            }

            if (pairs.Count == 0 && scans.Count == 0)
            {
                Assert.Null(sweep.Collisions);
                return sweep;
            }
            Assert.NotNull(sweep.Collisions);
            Assert.Equal(sweep.Collisions.Pairs, pairs);
            Assert.Equal(sweep.Collisions.Scans.Length, scans.Count);
            for (int i = 0; i < scans.Count; ++i)
            {
                var observed = sweep.Collisions.Scans[i];
                var scan = scans[i];
                Assert.Equal((observed.Before, observed.Slot, observed.Health), (scan.Before, scan.Slot, scan.Health));
                Assert.Equal(observed.Shots, scan.Shots);
                Assert.Equal(observed.Checks, scan.Checks);
            }
            Pairs += pairs.Count;
            Scans += scans.Count;
            return sweep with { Collisions = sweep.Collisions with { Pairs = pairs.ToArray(), Scans = scans.ToArray() } };
        }
    }
}
