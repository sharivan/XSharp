using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

public readonly record struct X2ArmFlightActor(ushort Address, byte Variant, ushort Link,
    int XRaw, int YRaw, short VelocityX, short VelocityY, byte Selector, byte Remaining, byte Image,
    byte Flags, int HandlerMasterCycles, bool Submitted)
{
    public int Priority => Submitted ? (Selector >> 1) + 1 : -1;
    public byte Group { get; init; } = 0x54;
    internal byte TilePage { get; init; }
    /// <summary>This visit freed the slot before the enemy scan.</summary>
    public bool Released { get; init; }
    public bool InhibitContact { get; init; }
    /// <summary>Live integer receiver test for the primary shot, before the enemy pass.</summary>
    public XSharp.Math.Fixed.Geometry.Box? PrimaryHitbox { get; init; }
    public X2Cx4SpriteRecord Sprite =>
        new(Group, Image, Flags, (ushort)(YRaw >> 8)) { OwnerAddress = Address, X = (ushort)(XRaw >> 8), TilePage = TilePage };
}

/// <summary>One admitted visit. Slot order is retained within each priority queue.</summary>
public sealed class X2ArmFlightWork
{
    public X2PlayerDispatchState Player { get; }
    public X2ArmDisplayWork Display { get; internal init; }
    public X2ArmDispatchRequest? Launch { get; internal init; }
    public ReadOnlySpan<X2ArmFlightActor> Actors => actors;
    public ReadOnlySpan<X2ArmFlightActor> Weapons => actors.AsSpan(0, weapons);
    public ReadOnlySpan<int> WeaponHandlers => costs.AsSpan(0, weapons);
    public ReadOnlySpan<int> EffectHandlers => costs.AsSpan(weapons);
    public ReadOnlySpan<byte> PriorityCounts => counts;
    public ReadOnlySpan<X2Cx4SpriteRecord> BeforePlayer => records.AsSpan(0, counts[1] + counts[2]);
    public ReadOnlySpan<X2Cx4SpriteRecord> AfterPlayer => records.AsSpan(counts[1] + counts[2]);

    private readonly X2ArmFlightActor[] actors;
    private readonly int weapons;
    private readonly int[] costs;
    private readonly byte[] counts = new byte[6];
    private readonly X2Cx4SpriteRecord[] records;

    internal X2ArmFlightWork(X2PlayerDispatchState player, X2ArmFlightActor[] actors, int weapons)
    {
        Player = player;
        this.actors = actors;
        this.weapons = weapons;
        costs = new int[actors.Length];
        int queued = 0;
        for (int i = 0; i < actors.Length; i++)
        {
            costs[i] = actors[i].HandlerMasterCycles;
            if (!actors[i].Submitted) continue;
            if (actors[i].Priority is < 1 or > 4)
                throw new NotSupportedException("Unexpected X2 arm shot priority.");
            counts[actors[i].Priority]++;
            queued++;
        }
        records = new X2Cx4SpriteRecord[queued];
        int cursor = 0;
        for (int q = 1; q <= 4; q++)
            foreach (var actor in actors)
                if (actor.Priority == q)
                    records[cursor++] = actor.Sprite;
    }
}

/// <summary>
/// X2 USA $00:F968 for the first stored shot, or $00:F9DB and $00:FA19 for the second.
/// The two input pools are initial reservations. Other owners keep their
/// slots and their handlers remain the host's responsibility. Start before
/// $08:B05F or $08:B078. Impact and reflection require separate notification.
/// </summary>
[Serializable]
public sealed partial class X2AirborneBusterTask
{
    [Serializable]
    private readonly record struct Follower(SnesObjectSlot Slot, int Parent, byte Ordinal);

    private SnesObjectSlotPool weapons = new(0x10D8, 64, 9);
    private SnesObjectSlotPool effects = new(0x0B48, 32, 12);
    private SnesObjectSlot[] slots = new SnesObjectSlot[3];
    private X2ArmBusterControl[] parts = new X2ArmBusterControl[3];
    private X2ArmTrailHistory[] histories = new X2ArmTrailHistory[3];
    private Follower[] followers = new Follower[6];
    private int partCount, followerCount;
    private byte flags;

    public ushort WeaponMask
    {
        get
        {
            ushort result = 0;
            for (int i = 0; i < 9; i++)
                if (!weapons.IsVacant(i)) result |= (ushort)(1 << i);
            return result;
        }
    }

    public X2AirborneBusterTask(ReadOnlySpan<byte> memory)
    {
        weapons.ImportInitialState(memory);
        effects.ImportInitialState(memory);
    }

    // The same pool owns the earlier charge and the later arm trails.
    internal X2ChargeParticleTask CreateChargeParticle() => new(effects);

    // $08:BC54 reuses the trail pool. Keep vacant coordinates and the
    // original reservations when passing the next effect to its owner.
    internal X2ChargeParticleTask BeginChargeParticle(X2PlayerDispatchWork dispatch)
    {
        if (!dispatch.ChargeParticleRequested || partCount != 0 || followerCount != 0)
            throw new InvalidOperationException("Expected a new charge request after the arm trails retired.");
        var particle = CreateChargeParticle();
        particle.Request(dispatch.Player.Arm.TriggerA5);
        return particle;
    }

    /// <summary>$08:DB28 posts routine 06 to the first overlapping
    /// satellite in weapon slot order. The prior draw flag is irrelevant.</summary>
    public bool ConfirmSatelliteDepletion(Box receiver, out ushort address, out Vector contact)
    {
        for (int i = 1; i < parts.Length; i++)
        {
            if (parts[i] is not { CanDamage: true } shot) continue;
            var weapon = shot.Origin + shot.Hitbox;
            if (!X2BusterControl.Intersects(weapon, receiver)) continue;
            address = slots[i].Address;
            contact = X2BusterControl.ContactPoint(receiver, weapon, shot.Origin);
            shot.Hit(true);
            return true;
        }
        address = 0;
        contact = default;
        return false;
    }

    /// <summary>Use the post-player state and the camera before tracking.
    /// Supply $05:8000..FFFF and the current $7F:81FE resource base.</summary>
    public X2ArmFlightWork Visit(X2PlayerDispatchWork dispatch, ushort cameraX, ushort cameraY,
        X2GraphicsTransferQueue queue, ReadOnlySpan<byte> bank05, ushort resourceBase = 0)
    {
        var player = dispatch.Player;
        if (firstShot != null || dispatch.ArmRequest is { First: true })
            return VisitFirst(dispatch, cameraX, cameraY, queue, bank05, resourceBase);
        // The first core can be culled while the second stock still
        // blinks. +35 and +7D must both be retired before taking the
        // empty-pool path on a fall or a dash.
        bool betweenShots = player.Mode is 8 or 0x54 or 0x56 && player.Arm is
            { Active7E: 0 or 0x40, Stock8E: 0, Stock8F: 2 } && player.Shot.Active35 == 0;
        bool beforeMarker = player.Mode == 0x50 && player.Substate == 0 &&
            player.Arm is { Active7E: 1, Stock8E: 0, Stock8F: 2 } && player.Shot.Active35 == 0;
        bool recharging = (player.ResumingArmCharge || dispatch.HeldByHeart) && followerCount == 0;
        if ((player.Mode == 0x4E || betweenShots || beforeMarker || recharging) &&
            dispatch.ArmRequest == null && partCount == 0 && player.Arm.Charged7D == 0)
            return new(player, [], 0) { Display = dispatch.ArmDisplay };
        bool released = player.MovingWithSecondArm && dispatch.ArmRequest is null;
        if ((!released && (player.Mode != 0x50 || player.Substate != 2)) || player.Arm.Charged7D != partCount)
            throw new NotSupportedException("Expected the airborne arm action with its live charged parts.");
        if (partCount == 0 && !dispatch.ArmRequest.HasValue)
            return new(player, [], 0) { Display = dispatch.ArmDisplay };
        if (bank05.Length != 0x8000)
            throw new ArgumentException("Supply X2 graphics metadata bank $05.", nameof(bank05));
        Span<int> handlers = stackalloc int[3];
        bool launch = dispatch.ArmRequest.HasValue;
        if (dispatch.ArmRequest is X2ArmDispatchRequest request)
        {
            if (partCount != 0 || !weapons.TryAllocate(0, out slots[0]) || slots[0].Address != request.Address)
                throw new InvalidOperationException("The arm request does not match the first available weapon slot.");
            Launch(player, request, cameraX, cameraY, handlers);
            // +35 already includes the request. $C202 and $C319 charge
            // +7D once per part. Only satellites increment both counters.
            player = player with
            {
                Shot = player.Shot with { Active35 = checked((byte)(player.Shot.Active35 + partCount - 1)) },
                Arm = player.Arm with { Charged7D = (byte)partCount }
            };
        }

        // A release counts as a handler on this pass. Keep physical slot
        // order even when a satellite outlives its core or its sibling.
        int visited = partCount, cursor = 0;
        var actors = new X2ArmFlightActor[visited + followerCount];
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i] is not { Alive: true } part) continue;
            var before = part.OriginalState;
            if (!launch)
            {
                int previousX = part.Velocity.X.RawValue >> 8;
                part.Step(cameraX, cameraY, parts[0], histories[i]);
                handlers[i] = Movement(before, previousX, part);
            }
            var state = part.OriginalState;
            if (!part.Alive)
            {
                weapons.Release(i, part.Origin);
                partCount--;
                player = player with
                {
                    Shot = player.Shot with { Active35 = checked((byte)(player.Shot.Active35 - 1)) },
                    Arm = player.Arm with { Charged7D = (byte)partCount }
                };
            }
            else if (state.Routine == 2 && !part.Visible)
                handlers[i] -= DrawingReduction(part.Origin.X.Floor(), cameraX);
            // Variant two skips $C391, retaining bit 7. Variant one posts
            // the satellite tiles once. Only the core advances its script.
            if ((launch && state.Variant != 2) || before.AnimationScript != state.AnimationScript)
            {
                var update = new X2SpriteGraphicsControl().Step((byte)(state.AnimationFrame | 0x80),
                    true, (byte)(i == 0 ? 8 : 12), 0x9C58, resourceBase, bank05);
                if (update.Transfers.Count != 2 || update.Transfers.Any(t => t.ByteCount != 128))
                    throw new NotSupportedException("Unexpected transfer list for X2 sheet $54.");
                queue.Append(update.Transfers);
            }
            actors[cursor++] = new(slots[i].Address, state.Variant, i == 0 ? (ushort)0 : slots[0].Address,
                (part.Origin.X.RawValue >> 8) & 0xFFFFFF, (part.Origin.Y.RawValue >> 8) & 0xFFFFFF,
                (short)(part.Velocity.X.RawValue >> 8), (short)(-part.Velocity.Y.RawValue >> 8),
                state.RenderClass, state.AnimationRemaining,
                (byte)(state.AnimationFrame | (state.Variant == 2 ? 128 : 0)), flags, handlers[i], part.Visible)
            {
                TilePage = (byte)(i == 0 ? 8 : 12),
                Released = !part.Alive,
                InhibitContact = state.DamageFlags != 0
            };
        }
        for (int i = 0; i < followers.Length; i++)
            if (followers[i].Slot.Address != 0)
                actors[cursor++] = ReadFollower(i, launch, cameraX, cameraY);
        return new(player, actors, visited) { Display = dispatch.ArmDisplay, Launch = dispatch.ArmRequest };
    }

    private void Launch(X2PlayerDispatchState player, X2ArmDispatchRequest request, ushort cameraX,
        ushort cameraY, Span<int> handlers)
    {
        flags = (byte)((player.Flags11 & 0x70) | 6);
        bool right = (flags & 64) != 0;
        var origin = X2ArmBusterControl.GunOrigin(new Vector(
            FixedSingle.FromRawValue(unchecked(player.Motion.XRaw << 8)),
            FixedSingle.FromRawValue(unchecked(player.Motion.YRaw << 8))), request.Command3C, right);
        parts[0] = new();
        parts[0].InitializeCore(right, slots[0].ApplyFractions(origin), cameraX, cameraY);
        partCount = 1;

        // $C1FA..C283 including $01892B, $C690, $C9B8 and $D859.
        // $DB02 re-scans every word from the beginning for each child.
        int root = 6924 + (right ? 0 : 50);
        for (byte variant = 2; variant > 0; variant--)
        {
            if (!weapons.TryAllocate(partCount, out var slot))
            {
                root += 1778;
                break;
            }
            root += 860 + 174 * ((slot.Address - 0x10D8) / 64);
            int index = partCount++;
            slots[index] = slot;
            parts[index] = new();
            histories[index] = new();
            parts[index].InitializeSatellite(variant, right, slot.ApplyFractions(origin), cameraX, cameraY);
            // $C4DF initializes 32 history cells. $C4AB keeps earlier
            // followers if a subsequent reservation fails.
            int child = 4488 + 13750 + (variant == 1 ? 3038 : 0);
            for (int ordinal = 2; ordinal >= 0; ordinal--)
            {
                if (!effects.TryAllocate(followerCount, out var effect))
                {
                    child += 2300;
                    break;
                }
                child += 776 + 174 * ((effect.Address - 0x0B48) / 32);
                followers[followerCount++] = new(effect, index, (byte)ordinal);
            }
            handlers[index] = X2MainActorWorkPlanner.LongHandler(child);
        }
        handlers[0] = X2MainActorWorkPlanner.LongHandler(root);
    }

    private static int Movement(X2ArmBusterState before, int previousX, X2ArmBusterControl part)
    {
        var after = part.OriginalState;
        var velocity = part.Velocity;
        // $C28D and $C39F test the *previous* visibility. An invisible
        // moving visit is followed by a separate transition to routine 10.
        if (!part.Alive) return before.Variant == 0 ? 596 : 816;
        if (before.Routine == 10) return before.State == 0 ? 684 : 502;
        // $2A:C399 restores routine 02 and clears the mask before $C39F.
        int resumed = before.Routine == 6 && before.Variant != 0 ? 76 : 0;
        if (after.Routine == 10) return before.Variant == 0 ? 368 : 416 + resumed;
        if (after.Routine != 2)
            throw new NotSupportedException("Expected ordinary flight or camera retirement.");
        if (before.Variant == 0)
        {
            // $C287 applies the increment to motion before capping the
            // stored speed. $C2A5 clamps at -$800, $C2B6 only above +$800.
            int clocks = 2934 + (velocity.X < 0 ? 40 : 0);
            if (previousX <= -0x7C0) clocks += 54;
            if (previousX > 0x7C0) clocks += 32;
            // $C673 follows the signed loop only on a flagged entry.
            if (before.AnimationScript != after.AnimationScript)
                clocks += 3388 + ((before.AnimationFlags & 128) != 0 ? 108 : 0);
            return X2MainActorWorkPlanner.LongHandler(clocks);
        }
        // Losing the parent sets the horizontal speed and publishes
        // the same position. Only later visits reach $C3DE / $D9E3.
        if (after.State == 2)
            return resumed + (before.State == 0 ? (velocity.X < 0 ? 2468 : 2450)
                : (velocity.X < 0 ? 2418 : 2412));
        // $C432 wraps the pattern when it reads duration zero. $D9AF
        // takes separate signed paths for X and the stored upward Y.
        return X2MainActorWorkPlanner.LongHandler(3908 + resumed + (after.PatternIndex < before.PatternIndex ? 130 : 0) +
            (velocity.X < 0 ? 8 : 0) + (velocity.Y > 0 ? 40 : 0));
    }

    // $00:D859 short-circuits at X (294) or Y (458) instead of queuing (842).
    private static int DrawingReduction(int x, ushort cameraX) =>
        unchecked((ushort)(x - cameraX + 32)) >= 320 ? 548 : 384;

    private X2ArmFlightActor ReadFollower(int index, bool launch, ushort cameraX, ushort cameraY)
    {
        var effect = followers[index];
        var point = histories[effect.Parent].Read(parts[effect.Parent].OriginalState.TrailIndex, effect.Ordinal);
        if (point.Terminal)
        {
            // $01:855B..$00:DB5C. Each reader waits for its own end marker.
            effects.Release(index, effect.Slot.ApplyFractions(default));
            followers[index] = default;
            followerCount--;
            return new() { Address = effect.Slot.Address, HandlerMasterCycles = 880, Released = true };
        }
        bool visible = unchecked((ushort)(point.X - cameraX + 32)) < 320 &&
            unchecked((ushort)(point.Y - cameraY + 16)) < 256;
        // $01:8539 selects the sequence only on initialization. Later
        // visits read a point and publish the same frame without advancing.
        var slot = effect.Slot;
        return new(slot.Address, effect.Ordinal, slots[effect.Parent].Address,
            (point.X << 8) | slot.FractionX, (point.Y << 8) | slot.FractionY, 0, 0,
            point.RenderClass, 16, (byte)(effect.Ordinal == 0 ? 0x81 : 0x80), flags,
            X2MainActorWorkPlanner.LongHandler(1740 + (launch ? 1386 : 0) -
                (visible ? 0 : DrawingReduction(point.X, cameraX))), visible) { TilePage = 12 };
    }
}
