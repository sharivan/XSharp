using System;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Gameplay;

namespace XSharp.Engine.Demos;

internal sealed partial class X3StageTaskClock
{
    // Only geometry consulted by the two collision services. Their
    // descriptors use different offsets for actor and terrain contacts.
    private static readonly byte[] Boxes = ContactShapes();
    private static byte[] ContactShapes()
    {
        var result = new byte[0x8000];
        void Box(int address, int dx, int dy, int halfX, int halfY, int inset = 0)
        {
            int at = address - 0x8000;
            result[at] = (byte)dx;
            result[at + 1] = (byte)dy;
            result[at + 2] = (byte)halfX;
            result[at + 3] = (byte)halfY;
            result[at + 4] = (byte)inset;
        }
        Box(0xB404, 0, -1, 6, 14);
        Box(0xB418, 0, 5, 6, 8);
        foreach (int address in new[] { 0xB404, 0xB418 })
            Box(address + 5, 0, -1, 6, 17, 8);
        foreach (int address in new[] { 0xD4CB, 0xD4D5 })
        {
            int radius = address == 0xD4CB ? 4 : 6;
            Box(address, 0, 0, radius, radius);
            Box(address + 5, 0, 0, radius, radius, 1);
        }
        X3BusterAnimationData.ArmOrbHitboxes.AsSpan().CopyTo(result.AsSpan(0xBB1A - 0x8000));
        Box(0xB867, 5, 0, 20, 16);
        Box(0xBD1B, 0, 0, 12, 18);
        Box(0xC079, 0, 2, 12, 9);
        Box(0xD211, 1, 1, 8, 8);
        Box(0xD216, 1, 1, 6, 6, 4);
        Box(0xBCD3, 0, 0, 8, 8);
        Box(0xBCD3 + 5, 0, 0, 8, 8, 4);
        Box(0xBDC3, 0, 2, 23, 14);
        Box(0xC095, -3, -6, 12, 8);
        Box(0xC09F, 0, -10, 16, 11);
        Box(0xC0A9, -4, 12, 19, 12);
        Box(0xC1C8, 0, 0, 32, 8);
        Box(0xD1F9, 0, 0, 8, 8);
        Box(0xD203, 0, 0, 33, 17);
        Box(0xD231, 0, 0, 8, 4);
        Box(0xD236, 0, 0, 8, 4);
        Box(0xC5D4, 0, 0, 32, 16);
        Box(0xD14D, 0, -12, 12, 4);
        Box(0xD15F, 16, 0, 16, 6);
        Box(0xD173, 12, 12, 12, 12);
        Box(0xD17D, 12, 0, 12, 6);
        X3FrostShieldData.CollisionAndMotion.AsSpan(0, 50).CopyTo(result.AsSpan(0xB9EA - 0x8000));
        X3FrostShieldData.Charged.AsSpan(0, 5).CopyTo(result.AsSpan(0xBACA - 0x8000));
        X3FrostShieldData.Charged.AsSpan(14, 10).CopyTo(result.AsSpan(0xBAD8 - 0x8000));
        return result;
    }

    private sealed partial class Sweep
    {
        private readonly X3ReceiverWeapon?[] shots = new X3ReceiverWeapon?[9];
        private X3ActorCollider target;
        private static X3ActorCollider Box(Actor actor, byte flags, ushort descriptor) => new(actor.X, actor.Y, flags, descriptor);

        private bool protectedContact, recoilRequested;

        private bool TouchesPlayer(ushort page, X3ActorCollider first)
        {
            // $04:CB46 sees the gate sampled before the decrement,
            // even when the last tick cleared +$30. The hostile actor
            // costs include 454 outside the pair. $CB59 takes 358.
            // Pickups and the gravity platform call Pair directly.
            if (!protectedContact)
            {
                if (!Pair(page, first).Hit) return false;
                // $04:CD74 sets +30 immediately, after the player's own
                // dispatch. Only the next visit consumes the $8E request.
                int damage = before.Actors[PlayerPage].Health - after.Actors[PlayerPage].Health;
                if (!after.PendingRecoil || !before.Actors.TryGetValue(page, out var source) ||
                    (source.Enemy.Family, first.Descriptor, damage) is not
                        ((6, 0xBCD3, 2) or (9, 0xD1F9, 3))) return true;
                // $CB46 through the return at $CE3B, excluding $CC5C.
                bodies += 2130 - 254;
                protectedContact = recoilRequested = true;
                return false;
            }
            bodies -= 454 - 358;
            return false;
        }

        private X3PairResult Pair(ushort page, X3ActorCollider first)
        {
            var hit = new X3ActorPairClock(page, first, target).Advance(Boxes, out int cost);
            collisions += cost;
            return hit;
        }

        private bool Scan(ushort page, Actor old, X3ActorCollider first) => Winner(page, old, first) == 0;

        private ushort Winner(ushort page, Actor old, X3ActorCollider first)
        {
            var receiver = new X3ReceiverScanClock(page, old.Health, 0, (byte)(old.Visible ? 1 : 0), 1, first);
            var hit = receiver.Advance(Boxes, shots, out int cost);
            collisions += cost;
            return hit.Slot;
        }

        private byte Material(int x, int y)
        {
            var cell = game.World.ForegroundLayout.GetMapAtCell(y >> 4, x >> 4);
            if (cell == null) return 0;
            return (byte)((int)cell.CollisionData & 127);
        }

        private void Direct(sbyte x, sbyte y, bool wide = false) =>
            terrain += new X3TerrainLookupClock(true, wide, x, y).CpuMasterCycles;

        private byte Terrain(ushort page, Actor old, Actor now, ushort descriptor, byte reach = 0, bool moving = false)
        {
            var resolved = TerrainContact(page, old, now, descriptor, reach, moving);
            if (resolved.X != now.X || resolved.Y != now.Y)
                throw new NotSupportedException("Different terrain response.");
            return resolved.Flags;
        }

        private X3TerrainContact TerrainContact(ushort page, Actor old, Actor now, ushort descriptor,
            byte reach = 0, bool moving = false)
        {
            Span<byte> contact = stackalloc byte[48];
            contact.Clear();
            Set(contact, 5, now.X);
            Set(contact, 8, moving ? (old.Motion.Y - now.Motion.Vy) >> 8 : now.Y);
            if (now.Right && now.Owner is not Item) contact[17] = 64;
            Set(contact, 28, now.Motion.Vy);
            Set(contact, 32, descriptor);
            Set(contact, 34, old.X);
            Set(contact, 36, old.Y);
            contact[47] = reach;
            var resolved = X3TerrainContactClock.Advance(page, contact, (byte)(page == PlayerPage ? 128 : 0),
                Boxes, Material);
            terrain += resolved.CpuMasterCycles;
            return resolved;
        }

        private X3ActorMotion Move(ushort page, X3ActorMotion start, X3MotionKind kind, byte ax = 0, byte ay = 0)
        {
            var end = new X3ActorMotionClock(page, kind, ax, ay).Advance(start, out int cost);
            motion += cost;
            return end;
        }
    }
}
