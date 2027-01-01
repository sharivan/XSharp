using XSharp.Engine;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Ordinary X2 actor $07. The player issues a request, the weapon slot
/// performs the move, then each enemy runs its own receiver scan.
/// </summary>
internal sealed class X2CrystalHunterTask
{
    private sealed class Floor(Func<ushort, ushort, byte> readTile) : IX2CrystalHunterTerrain
    {
        internal bool Right { get; set; }
        internal int MasterCycles { get; private set; }

        public X2CrystalContact Probe(Vector origin)
        {
            ushort y = (ushort)origin.Y.Floor();
            var floor = X2LatePlayerWorkPlanner.CrystalFloor((ushort)origin.X.Floor(), y, Right, readTile);
            MasterCycles = floor.IntrinsicMasterCycles;
            return new(origin + new Vector(0, floor.Y - y), floor.Contacts2B!.Value);
        }
    }

    private readonly Floor terrain;
    private SnesObjectSlot slot;
    private readonly X2CrystalHunterControl control = new();
    private readonly X2SpriteGraphicsControl graphics = new();
    private byte flags;
    private Vector contact;
    private Vector? pendingCapture;
    internal int? TargetSlot { get; private set; }
    internal int? ReleasedBodySlot { get; private set; }
    internal X2ImpactSparkTask? CreatedImpact { get; private set; }
    internal X2ArmFlightActor? Weapon { get; private set; }
    internal X2Cx4SpriteRecord? Sprite => Weapon is { Submitted: true } shot ? shot.Sprite : null;
    internal int HandlerMasterCycles { get; private set; }
    internal byte Total => (byte)(control.Alive ? 1 : 0);
    internal bool Captured => control.Alive && !pendingCapture.HasValue && TargetSlot.HasValue;
    internal ushort WeaponMask => Total;
    internal SnesObjectSlot ReleasedSlot => !control.Alive ? slot :
        throw new InvalidOperationException("The crystal still holds its weapon slot.");
    internal X2CrystalHunterControl.State State => control.Snapshot;
    internal X2CrystalEmission Emission { get; private set; }
    internal byte? Cue { get; private set; }
    internal byte ActorContact { get; private set; }

    internal X2CrystalHunterTask(SnesObjectSlot slot, Func<ushort, ushort, byte> readTile)
    {
        ArgumentNullException.ThrowIfNull(readTile);
        terrain = new(readTile);
        if (slot.Address != 0x10D8)
            throw new NotSupportedException("Expected the first X2 weapon slot.");
        this.slot = slot;
    }

    // $05:9D28. Formation requests new tiles, the settled poses are resident.
    internal static IReadOnlyList<X2SpriteTileTransfer> EntryTransfers(byte image) => image switch
    {
        3 => [new(128, 0x62A0, 0x2CC320, 160), new(128, 0x63A0, 0x2CC3C0, 32)],
        6 => [new(128, 0x62A0, 0x2CC3E0, 32)],
        7 => [new(128, 0x62A0, 0x2CC400, 128)],
        8 => [new(128, 0x62A0, 0x2CC480, 160), new(128, 0x63A0, 0x2CC520, 64)],
        9 => [new(128, 0x62A0, 0x2CC560, 64), new(128, 0x63A0, 0x2CC5A0, 64)],
        >= 10 and <= 13 => [],
        _ => throw new NotSupportedException("Unknown Crystal Hunter transfer.")
    };

    internal X2PlayerDispatchState Visit(X2PlayerDispatchWork work, X2CrystalEmission emission,
        ushort cameraX, ushort cameraY, X2GraphicsTransferQueue queue, ReadOnlySpan<byte> bank05)
    {
        var player = work.Player;
        var before = control.Snapshot;
        Weapon = null;
        ReleasedBodySlot = null;
        CreatedImpact = null;
        Cue = null;
        ActorContact = 0;
        Emission = emission;
        HandlerMasterCycles = 0;
        bool launch = emission.Slot.HasValue;
        bool attach = pendingCapture.HasValue;
        bool formed = false;
        if (launch)
        {
            if (before.Alive || emission.Slot != 0 || emission.Posted != 8 ||
                work.FiredPose is not (0x26 or 0x28 or 0x2A or 0x2C))
                throw new NotSupportedException("Expected an ordinary X2 dash launch.");
            bool right = (player.Flags11 & 0x40) != 0;
            var owner = new Vector(player.Motion.XRaw >> 8, player.Motion.YRaw >> 8);
            var origin = X2ArmBusterControl.GunOrigin(owner, work.FiredPose.Value, right);
            control.Begin(slot.ApplyFractions(origin), right);
            graphics.Reset(0xFF);
            terrain.Right = right;
            flags = (byte)((player.Flags11 & 0x70) | 6);
            Cue = 0x42;
            // $01:892B sign-extends negative Y and mirrors a left shot.
            HandlerMasterCycles = 7000 + (origin.Y < owner.Y ? 40 : 0) + (right ? 0 : 64);
        }
        else if (!before.Alive)
            return player;
        else if (pendingCapture is Vector at)
        {
            // $01:8E1E attaches to the target without probing terrain.
            control.Capture(at);
            pendingCapture = null;
            control.Step(terrain, cameraX, cameraY);
            HandlerMasterCycles = 3496;
        }
        else if (before.Phase == CrystalHunterPhase.Capture)
        {
            control.Step(terrain, cameraX, cameraY);
            if (control.Phase is not (CrystalHunterPhase.Capture or CrystalHunterPhase.Settled))
                throw new NotSupportedException("Expected an X2 crystal forming over a flat floor.");
            HandlerMasterCycles = 1894 + terrain.MasterCycles;
            if (control.Solid)
            {
                // $8E77 posts $43 only after the old marker is observed.
                // The outgoing count clears now. The total remains live.
                formed = true;
                Cue = control.SoundRequested;
                HandlerMasterCycles += 1654 + X2MainActorWorkPlanner.PositionedCue(
                    (ushort)(before.X >> 8), (ushort)(player.Motion.XRaw >> 8));
                player = player with { Shot = player.Shot with { Active35 = 0 } };
            }
        }
        else if (before.Phase == CrystalHunterPhase.Settled)
        {
            control.Step(terrain, cameraX, cameraY);
            HandlerMasterCycles = Support((ushort)(before.X >> 8), (ushort)(before.Y >> 8),
                terrain.Right, ref player, out byte hit);
            if (!control.Alive)
            {
                // $01:8DE3 clears the linked enemy and its placement before
                // $DB67 returns the weapon slot. No graphics visit follows.
                ReleasedBodySlot = TargetSlot ?? throw new InvalidOperationException(
                    "Expected a placed captive in the X2 crystal.");
                TargetSlot = null;
                HandlerMasterCycles -= 316;
                if (before.Remaining == 1)
                    HandlerMasterCycles += 574 + (before.Script == 0xBA9D ? 108 : 0);
                return player;
            }
            ActorContact = hit;
        }
        else
        {
            if (before.Phase is not (CrystalHunterPhase.Flight or CrystalHunterPhase.Retired))
                throw new NotSupportedException("Expected an ordinary X2 crystal.");
            control.Step(terrain, cameraX, cameraY);
            if (!control.Alive)
            {
                if (before.Phase == CrystalHunterPhase.Retired)
                {
                    CreatedImpact = X2ImpactSparkTask.Allocate(work.SmallSlots, (ushort)contact.X.Floor(),
                        (ushort)contact.Y.Floor(), out int release);
                    HandlerMasterCycles = release;
                }
                else
                    HandlerMasterCycles = 648;
                return player with { Shot = player.Shot with { Active35 = 0 } };
            }
            HandlerMasterCycles = 3020 + (before.Vx < 0 ? 8 : 0);
        }
        var state = control.Snapshot;
        slot = new(slot.Address, (byte)state.X, (byte)state.Y);
        if (launch || attach || formed || before.Remaining == 1)
        {
            var transfers = bank05.IsEmpty ? EntryTransfers(state.Image) :
                graphics.Step((byte)(state.Image | 128), true, 0, 0x9D28, 0, bank05).Transfers;
            queue.Append(transfers);
            if (!launch)
            {
                // $C673 loads the next record. $C9B8 also visits an
                // empty transfer list when the new frame is resident.
                if (!attach && !formed)
                    HandlerMasterCycles += 574 + (before.Script is 0xBA7B or 0xBA9D ? 108 : 0);
                HandlerMasterCycles += transfers.Count == 0 ? 712 : 694 + 1060 * transfers.Count;
            }
        }
        ushort x = (ushort)(state.X >> 8), y = (ushort)(state.Y >> 8);
        bool outsideX = unchecked((ushort)(x - cameraX + 32)) >= 320;
        bool visible = !outsideX && unchecked((ushort)(y - cameraY + 16)) < 256;
        if (!visible) HandlerMasterCycles -= outsideX ? 548 : 384;
        Weapon = new X2ArmFlightActor(slot.Address, 0, 0, state.X, state.Y,
            state.Vx, state.NativeVy, 0, state.Remaining, state.Image, flags, HandlerMasterCycles, visible)
        {
            Group = 0x10, InhibitContact = !control.CanDamage
        };
        return player;
    }

    // $01:8FB1, $08:CC7F and $08:D651 each test the crystal.
    // The third call sees the integer correction from the second.
    internal static int Support(ushort x, ushort y, bool right, ref X2PlayerDispatchState player, out byte flags)
    {
        var crystal = new X2ContactBox(x, y, 0, 0, 16, 21, right);
        var box = X2ContactBox.Player((ushort)(player.Motion.XRaw >> 8), (ushort)(player.Motion.YRaw >> 8),
            player.Descriptor20, player.Flags11);
        flags = 0x80;
        int probe = crystal.Probe(box, false, out bool overlap);
        int clocks = 3286 + 3 * probe;
        if (!overlap) return clocks;
        int dx = unchecked((short)(box.X - x));
        int dy = unchecked((short)(box.Y - y));
        var push = X2CrystalHunterCollision.PlayerContact(dx, dy, player.Descriptor20 == 0xB045, out var wall);
        if (push.Side != Direction.DOWN)
            throw new NotSupportedException("Expected a top contact with the X2 crystal.");
        if (wall != Direction.NONE)
            flags |= 1;
        player = player with
        {
            Contact2C = (byte)(4 | (wall == Direction.NONE ? 0 : wall == Direction.LEFT ? 0xC0 : 0x80)),
            Motion = player.Motion with { YRaw = (player.Motion.YRaw + (push.Y << 8)) & 0xFFFFFF }
        };
        int penetration = dy + box.OffsetY + 21 + box.HalfHeight;
        return clocks + (dx > 0 ? 1508 : 1564) + (penetration > 2 ? 18 : 0);
    }

    // $08:DAAF stores the target in the weapon. The position changes on
    // the following weapon pass. Later receivers already see +30 set.
    internal void CaptureBody(int index, Vector origin)
    {
        if ((uint)index >= 15 || !control.CanDamage || Weapon is not { InhibitContact: false } current)
            throw new InvalidOperationException("Expected a live X2 Crystal Hunter receiver.");
        TargetSlot = index;
        pendingCapture = origin;
        Weapon = current with { InhibitContact = true };
    }

    internal void DepleteShield(ushort x, ushort y, bool right)
    {
        if (!control.CanDamage)
            throw new InvalidOperationException("Expected an active X2 Crystal Hunter shot.");
        var state = control.Snapshot;
        var at = new Vector(state.X >> 8, state.Y >> 8);
        var shield = new Box(x + (right ? 15 : -15) - 5, y + 1 - 13, 10, 26);
        contact = X2BusterControl.ContactPoint(shield, at + new Box(-8, -8, 16, 16), at);
        control.ScheduleImpact();
    }
}
