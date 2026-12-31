namespace XSharp.Gameplay.X2;

public sealed partial class X2NormalGameplayClock
{
    [XSharp.Serialization.NamedSnapshotOnly] private byte? heldSubstateA6;
    [XSharp.Serialization.NamedSnapshotOnly] private bool heldLowHealth;

    /// <summary>
    /// Process one active $1518 heart with no other items, no $1318
    /// owners and an empty enemy pool. Negative $0B48 effects keep
    /// running. A null return means both terrain and tracking are held.
    /// The last visit reopens both in the current display.
    /// </summary>
    public X2LatePlayerWork? ResolveHeartGrant(X2PlacedHeartWork heart, X2HeartInventory inventory,
        ReadOnlySpan<int> weapons, ReadOnlySpan<int> effects, byte floorState2F,
        Func<ushort, ushort, byte> readTile)
    {
        Start(X2NormalGameplayPhase.Terrain);
        if (heart.HeldOnEntry != heldSubstateA6.HasValue || heart.ReleasePlacement)
            throw new NotSupportedException("Expected a resident X2 heart with consistent item and player gates.");
        // A carried burner has already been scanned on entry to the
        // lock. On the final grant visit the weapon is still held.
        bool carry = heart.HeldOnEntry && lockedFall.Previous6A == 0x5E;
        Charge(X2MainActorWorkPlanner.HeartPass(heart, weapons, effects, carry ? true : null));
        if (!heart.HeldOnEntry)
        {
            // $08:DC64 saves the previous action and substate before
            // posting $98. X already moved in this display.
            if (Player is not { Mode: 8, Substate: 2 } and not { Mode: 0x5E, Substate: 1,
                Arm: { Weapon33: 0x10, Charged7D: 1 }, Shot.Active35: 1 })
                throw new NotSupportedException("Expected a fall or carried Speed Burner at X2 heart contact.");
            heldSubstateA6 = Player.Substate;
            lockedFall = lockedFall with { Previous6A = Player.Mode, Lock6E = 1, ActionA3 = 0x98 };
            Player = Player with { Arm = Player.Arm with { TriggerA5 = (byte)(Player.Arm.TriggerA5 & 127) } };
        }
        if (heart.PausesActors)
        {
            var next = heart.Award ?? inventory;
            heldLowHealth = (next.Health & 127) <= (next.Capacity >> 2);
            Phase = X2NormalGameplayPhase.HeldActors;
            return null;
        }

        // $08:DC9C posts the action for the next early player dispatch.
        // The current late dispatch sees mode $18 and the retained origin.
        lockedFall = lockedFall with { Lock6E = 0, ActionA3 = (byte)(lockedFall.Previous6A | 128) };
        Player = Player with { Arm = Player.Arm with { TriggerA5 = (byte)(Player.Arm.TriggerA5 | 128) } };
        return ResolveTerrain(floorState2F, 0, readTile);
    }
}
