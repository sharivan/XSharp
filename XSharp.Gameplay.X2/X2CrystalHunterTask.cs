using XSharp.Engine.Collision;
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
        public X2CrystalContact Probe(Vector origin) => X2CrystalHunterCollision.Terrain(origin, false,
            (x, y) => (CollisionData)readTile((ushort)x, (ushort)y));
    }

    private readonly Floor terrain;
    private SnesObjectSlot slot;
    private readonly X2CrystalHunterControl control = new();
    private readonly X2SpriteGraphicsControl graphics = new();
    private byte flags;
    private Vector contact;
    private Vector? pendingCapture;
    internal int? TargetSlot { get; private set; }
    internal X2ImpactSparkTask? CreatedImpact { get; private set; }
    internal X2ArmFlightActor? Weapon { get; private set; }
    internal X2Cx4SpriteRecord? Sprite => Weapon is { Submitted: true } shot ? shot.Sprite : null;
    internal int HandlerMasterCycles { get; private set; }
    internal byte Total => (byte)(control.Alive ? 1 : 0);
    internal bool Captured => control.Alive && !pendingCapture.HasValue && TargetSlot.HasValue;
    internal ushort WeaponMask => Total;
    internal X2CrystalHunterControl.State State => control.Snapshot;
    internal X2CrystalEmission Emission { get; private set; }
    internal byte? Cue { get; private set; }

    internal X2CrystalHunterTask(SnesObjectSlot slot, Func<ushort, ushort, byte> readTile)
    {
        ArgumentNullException.ThrowIfNull(readTile);
        terrain = new(readTile);
        if (slot.Address != 0x10D8)
            throw new NotSupportedException("Expected the first X2 weapon slot.");
        this.slot = slot;
    }

    internal X2PlayerDispatchState Visit(X2PlayerDispatchWork work, X2CrystalEmission emission,
        ushort cameraX, ushort cameraY, X2GraphicsTransferQueue queue, ReadOnlySpan<byte> bank05)
    {
        var player = work.Player;
        var before = control.Snapshot;
        Weapon = null;
        CreatedImpact = null;
        Cue = null;
        Emission = emission;
        HandlerMasterCycles = 0;
        bool launch = emission.Slot.HasValue;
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
            flags = (byte)((player.Flags11 & 0x70) | 6);
            Cue = 0x42;
            // $01:892B sign-extends negative Y and mirrors a left shot.
            HandlerMasterCycles = 7000 + (origin.Y < owner.Y ? 40 : 0) + (right ? 0 : 64);
        }
        else if (!before.Alive)
            return player;
        else
        {
            if (pendingCapture != null || before.Phase is not (CrystalHunterPhase.Flight or CrystalHunterPhase.Retired))
                throw new NotSupportedException("The captured crystal requires its terrain and contact pass.");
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
        if (launch || before.Remaining == 1)
        {
            var update = graphics.Step((byte)(state.Image | 128), true, 0, 0x9D28, 0, bank05);
            queue.Append(update.Transfers);
            if (!launch)
            {
                // $C673 loads the next record. $C9B8 also visits an
                // empty transfer list when the new frame is resident.
                HandlerMasterCycles += 574 + (before.Script == 0xBA7B ? 108 : 0);
                HandlerMasterCycles += update.Transfers.Count == 0 ? 712 : 704 + 1060 * update.Transfers.Count;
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
