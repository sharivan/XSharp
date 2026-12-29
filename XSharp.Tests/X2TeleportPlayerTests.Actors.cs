using System.Security.Cryptography;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X2;
using XSharp.Engine.Collision;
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

        public void Visit(X2NormalGameplayClock run, byte floor)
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
                {
                    if (!queued.Any(placement => placement.Slot == i))
                        body.Advance(x, Material);
                    if (X2ActorCulling.IsOutsideCamera(body.Origin.X.Floor(), body.Origin.Y.Floor(),
                            run.CameraX, run.CameraY))
                        retiring.Add(i);
                    Record(i, 0x11, body.State, body.Step, body.Origin, body.Animation);
                }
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
