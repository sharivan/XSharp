using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player : IEntitySnapshotListener
{
    [XSharp.Serialization.NamedSnapshotOnly] private bool waterMarker;
    [XSharp.Serialization.NamedSnapshotOnly] private int sprayTicks, breathTicks;
    [XSharp.Serialization.NamedSnapshotOnly] private bool hasWaterSample;
    [XSharp.Serialization.NamedSnapshotOnly] private int lastWaterY;
    [XSharp.Serialization.NamedSnapshotOnly] private bool? x2LineWaterGravity;
    [XSharp.Serialization.NamedSnapshotOnly] internal int WaterReference;
    [XSharp.Serialization.NamedSnapshotOnly] internal bool? X2WaterActive;
    [XSharp.Serialization.NamedSnapshotOnly] internal bool X2WaterFirstFixedVisit;
    [XSharp.Serialization.NamedSnapshotOnly] internal WaterScroll? DisplayedWaterScroll;
    [XSharp.Serialization.NamedSnapshotOnly] internal WaterScroll? SubmittedWaterScroll;
    // X3 HDMA bounds are relative to the camera that built the table.
    [XSharp.Serialization.NamedSnapshotOnly] internal WaterWindow? DisplayedWaterWindow;
    [XSharp.Serialization.NamedSnapshotOnly] internal WaterWindow? SubmittedWaterWindow;
    [XSharp.Serialization.NamedSnapshotOnly] internal int? X3WaterMarker;
    [XSharp.Serialization.NamedSnapshotOnly] internal int X3WaterOffset;
    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference<X1WaterFollower> waterFollower;
    [XSharp.Serialization.NamedSnapshotOnly] internal EntityReference<X2WaterDescent> WaterDescent;
    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference waterFollowerBlocker;

    internal bool X1WaterFollowerBlocked => waterFollowerBlocker?.Target is { Alive: true, MarkedToRemove: false };

    // $82:BD73..BD89 removes only the first $18. The player normally
    // recreates this effect on demand. Defer that repair while its
    // suppressing actor survives, including during a snapshot restore.
    public void SuspendX1WaterFollower(Entity owner)
    {
        if (!Engine.WaterFollowerEnabled || owner is not { Alive: true, MarkedToRemove: false }) return;
        waterFollowerBlocker = Engine.Entities.GetReferenceTo(owner);
        foreach (var entity in Engine.Entities)
            if (entity is X1WaterFollower { MarkedToRemove: false } actor && (actor.Alive || actor.Spawning))
            {
                actor.Kill();
                break;
            }
    }

    void IEntitySnapshotListener.OnSnapshotRestored()
    {
        // Zero is a deliberately dry state. Only a recording without this
        // field needs to recover the old geometric water window.
        if (!X2WaterActive.HasValue && Engine is { CurrentGame: OriginalGame.X2 } && Engine.Player == this)
            Engine.AdvanceX2WaterGate(restoreLegacy: true);
        if (!X3WaterMarker.HasValue && Engine is { UsesX3WaterReference: true } && Engine.Player == this)
            Engine.AdvanceX3WaterGate(restoreLegacy: true);
    }

    // $81:814B, $08:9448 and $04:8020 run before controller dispatch.
    // A marker reached by this update's movement is seen on the next update.
    private void AdvanceWaterMarker()
    {
        if (Engine.Paused) return;
        if (NoClip || Static || !CheckCollisionWithWorld || Dying || Engine.World == null)
        {
            waterMarker = hasWaterSample = false;
            x2LineWaterGravity = null;
            return;
        }
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        // $08:9445 calls $08:C00B before movement. Equality leaves +$1E
        // unchanged, even though contact at the line is already dry.
        if (Physics is MegaManX2PhysicsProfile && Engine.CurrentGame == OriginalGame.X2 &&
            DynamicWater?.GetSurfaceY(Origin) is int line && (ushort)line != 0)
        {
            if ((ushort)y != (ushort)line)
                x2LineWaterGravity = (ushort)y > (ushort)line;
        }
        else
            x2LineWaterGravity = null;

        var layout = Engine.World.ForegroundLayout;
        bool marker = Health > 0 &&
            layout.GetMapAtCell((y + 8) >> 4, x >> 4)?.CollisionData == CollisionData.WATER_SURFACE;
        if (marker && !waterMarker)
        {
            // +$24 is the saved integer Y. A newly placed player may have
            // no previous sample yet, so use the first integer displacement.
            bool exiting = hasWaterSample ? y < lastWaterY : (Origin.Y + Velocity.Y).Floor() < y;
            if (SplashAt(x, (y + 8) & ~15, exiting) && !exiting) sprayTicks = 32;
        }
        lastWaterY = y;
        hasWaterSample = true;
        waterMarker = marker;

        // $81:9B23 / $08:C0DF / $04:B332. Consume both random draws only
        // after reserving the slot, even when the current burst is truncated.
        if (sprayTicks > 0 && (--sprayTicks & 3) == 0)
            for (int i = 0; i < 3; i++)
                if (!EmitWaterEffect((x, y), 2)) break;
    }

    [XSharp.Serialization.NotSerializable] private bool x2WetAtEntry;

    private void AdvanceWaterEffects(Vector before)
    {
        if (Engine.Paused || NoClip || Static || !CheckCollisionWithWorld || Dying) return;
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        // X2 $08:C029 runs after the spray countdown. Compare BOTH player
        // positions to the same current line. Rising water alone makes no splash.
        if (DynamicWater?.GetSurfaceY(Origin) is int line && (y > line) != (before.Y.Floor() > line))
        {
            if (y > line) sprayTicks = 32;
            SplashAt(x, line, y <= line);
        }

        // $08:C12D tests the tile-water flag, independent of the moving line.
        bool x2 = Engine.CurrentGame == OriginalGame.X2;
        if (Health > 0 && (x2 ? x2WetAtEntry : WorldCollider.Underwater) && ++breathTicks >= 60)
        {
            // $81:9BB0, $08:C16C, $04:B3BF clear +$71 on both allocator returns.
            breathTicks = 0;
            // On X2 the position is already integrated at $08:C141,
            // before $08:D261 can correct the feet to the floor.
            if (x2)
            {
                x = RequestedPhysicsOrigin.X.Floor();
                y = RequestedPhysicsOrigin.Y.Floor();
            }
            // ADC of the signed horizontal offset carries into the Y offset.
            int mouth = x + (Direction == Direction.RIGHT ? 7 : -7);
            EmitWaterEffect((mouth, y - (mouth < x && mouth >= 0 ? 5 : 6)), 3);
        }
        if (Engine.WaterFollowerEnabled && !X1WaterFollowerBlocked &&
            waterFollower?.Target is not { MarkedToRemove: false })
            waterFollower = X1WaterFollower.Start(this);
    }

    // $08:C135 checks +$71 only while submerged. A dry interval
    // preserves the partial count until the next qualified visit.
    internal void RestoreX2Breath(byte ticks) => breathTicks = ticks < 60 ? ticks : 0;

    internal bool EmitSurfaceBubble(Vector at) => EmitWaterEffect(at, 0x83);

    private bool SplashAt(int x, int surfaceY, bool exiting)
    {
        if (!EmitWaterEffect((x, surfaceY), exiting ? 1 : 0)) return false;
        var game = Engine.CurrentGame;
        Engine.PlayNativeSound(game, (byte)(game == OriginalGame.X1 ? 0x2E : 0x14), "Water splash", nameof(Player));
        return true;
    }

    // $82:C500. Reserve before drawing the horizontal displacement.
    public bool EmitX1WakeBubble(Vector center) =>
        Engine.CurrentGame == OriginalGame.X1 && EmitWaterEffect(center.RoundToFloor() + (0, 16), 3, wake: true);

    private bool EmitWaterEffect(Vector at, int selector, bool wake = false)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 1) return false;
        var slots = !Engine.UseOriginalObjectSlots ? null : Engine.CurrentGame == OriginalGame.X1
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1928, 32, 31)
            : SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        if (slots is { Pool.HasFree: false }) return false;
        var effect = Engine.Entities.Create<X3WaterSplash>().Target;
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(effect, out var slot))
            {
                effect.Kill();
                return false;
            }
            at = slot.ApplyFractions(at);
        }
        if (wake)
            at += ((Random.NextValue() & 31) - 16, 0);
        else if (selector == 2)
            at += ((Random.NextValue() & 15) - 8, (Random.NextValue() & 7) + 8);
        else if (selector == 0x83)
            at += ((Random.NextValue() & 15) - 8, 0); // $82:F017, after allocation
        effect.Selector = selector;
        effect.Origin = at;
        effect.Layer = Layer;
        effect.Spawn();
        return true;
    }
}
