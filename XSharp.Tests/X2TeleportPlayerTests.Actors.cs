using System.Security.Cryptography;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2TeleportPlayerTests
{
    // Independent actor observations at the end of the pool pass. The
    // camera scan that places a new actor runs after the current visit.
    private sealed class Entrants(Func<ushort, ushort, byte> terrain) : IDisposable
    {
        private readonly MemoryStream visits = new();
        private readonly Dictionary<int, HangedReploidMotion> bodies = [];
        private readonly List<X2PendingEnemy> queued = [];
        private readonly Dictionary<int, ushort> links = [];
        private readonly List<int> retiring = [];
        private readonly HashSet<int> exploding = [];
        public int SupportsReleased { get; private set; }
        public int BodiesDepleted { get; private set; }
        private DiskBoyMotion? disk;
        private DiskBoyShieldMotion? shield;
        private int diskSlot, shieldSlot;
        public ushort Occupied { get; private set; }
        public ushort[] Links => links.Values.ToArray();

        public void Place(X2PendingEnemy placement)
        {
            links.Add(placement.Slot, placement.PlacementAddress);
            queued.Add(placement);
            Occupied |= (ushort)(1 << placement.Slot);
        }

        private CollisionData Material(Vector at) =>
            (CollisionData)terrain((ushort)at.X.Floor(), (ushort)at.Y.Floor());

        public void Visit(X2NormalGameplayClock run, byte floor, X2AirborneBusterTask? shot = null,
            Box? box = null)
        {
            int x = run.Player.Motion.XRaw >> 8;
            foreach (int slot in retiring)
            {
                bodies.Remove(slot);
                links.Remove(slot);
                Occupied &= (ushort)~(1 << slot);
            }
            retiring.Clear();
            bool entering = false;
            foreach (var placement in queued)
            {
                var origin = new Vector(placement.X, placement.Y);
                if (placement.Id == 0x11)
                    bodies.Add(placement.Slot, new(origin));
                else
                {
                    Assert.Equal(0x49, placement.Id);
                    Assert.Null(disk);
                    entering = true;
                    diskSlot = placement.Slot;
                    disk = new(origin, x);
                    shieldSlot = Enumerable.Range(0, 15).First(i => (Occupied & (1 << i)) == 0);
                    Occupied |= (ushort)(1 << shieldSlot);
                    shield = new(default, disk.Facing);
                }
            }

            for (int i = 0; i < 15; i++)
            {
                if (bodies.TryGetValue(i, out var body))
                    VisitBody(run, i, body, shot, box);
                else if (disk != null && i == diskSlot)
                {
                    if (!entering)
                        disk.Advance(x, 0, floor, run.NextRandom, Material);
                    Assert.False(disk.RequestsDisk);
                    Record(i, 0x49, disk.State, disk.Step, disk.Origin, disk.Animation);
                }
                else if (disk != null && shield != null && i == shieldSlot)
                {
                    if (!entering)
                        shield.Advance(new(disk.Origin, disk.Facing, disk.Animation.Flags,
                            disk.ShieldCondition, disk.ShieldVisible, true));
                    Record(i, 0x4A, shield.State, shield.Step, shield.Origin, shield.Animation);
                }
            }
            visits.WriteByte(0xFF);
            queued.Clear();
        }

        private void VisitBody(X2NormalGameplayClock run, int slot, HangedReploidMotion body,
            X2AirborneBusterTask? shot, Box? box)
        {
            // $01:C27B and $01:C291 keep the last pose and location.
            // This digest observes the original body slot, excluding the
            // separately allocated explosion, pickup and fragment slots.
            if (exploding.Remove(slot))
            {
                Record(slot, 0x11, 2, body.Step, body.Origin, body.Animation);
                retiring.Add(slot);
                return;
            }

            int playerX = run.Player.Motion.XRaw >> 8;
            if (!queued.Any(placement => placement.Slot == slot))
                body.Advance(playerX, Material, checkHangingShots: position =>
                {
                    if (box is not Box weapon) return;
                    var zone = HangedReploid.SelectHitZone(weapon, position, body.State, body.Step);
                    if (zone == HangedReploidHitZone.None) return;
                    Assert.Equal(HangedReploidHitZone.Support, zone);
                    body.QueueHit(zone);
                    Assert.True(shot!.ConfirmPrimaryDepletion(position + HangedReploid.SupportBox));
                    SupportsReleased++;
                });

            if (body.Released && body.Step != 0 && box is Box active)
            {
                var receiver = body.Origin + new Box(-5, -16, 10, 32);
                if (X2BusterControl.Intersects(active, receiver))
                {
                    // The ordinary $11 row accepts one full arm shot.
                    Assert.Equal(8, body.Health);
                    Assert.True(BusterProfile.X2.GetDamage(PlayerWeaponKind.Charged) >= body.Health);
                    Assert.True(shot!.ConfirmPrimaryDepletion(receiver));
                    exploding.Add(slot);
                    BodiesDepleted++;
                }
            }

            if (X2ActorCulling.IsOutsideCamera(body.Origin.X.Floor(), body.Origin.Y.Floor(),
                    run.CameraX, run.CameraY))
                retiring.Add(slot);
            Record(slot, 0x11, exploding.Contains(slot) ? (byte)0 : body.State, body.Step, body.Origin, body.Animation);
        }

        public void RestartDigest() => visits.SetLength(0);

        private void Record(int slot, byte id, byte action, byte step, Vector at, NativeSpriteAnimation animation)
        {
            visits.WriteByte((byte)slot);
            visits.WriteByte(id);
            visits.WriteByte(action);
            visits.WriteByte(step);
            foreach (int raw in new[] { at.X.RawValue, at.Y.RawValue })
            {
                visits.WriteByte((byte)(raw >> 8));
                visits.WriteByte((byte)(raw >> 16));
                visits.WriteByte((byte)(raw >> 24));
            }
            visits.WriteByte(animation.Frame);
            visits.WriteByte(animation.Remaining);
            visits.WriteByte(animation.Flags);
        }

        public string Digest() => Convert.ToHexString(SHA256.HashData(visits.ToArray()));

        public void Dispose() => visits.Dispose();
    }
}
