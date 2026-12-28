using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.Items;

public class SubTankItem : PlacedTankItem
{
    [NamedSnapshotOnly] private bool floorContact;
    [NamedSnapshotOnly] private bool ceilingContact;
    [NamedSnapshotOnly] private bool supported;
    [NamedSnapshotOnly] private bool claimPending;
    [NamedSnapshotOnly] private bool retiring;

    protected override bool UseOriginalTiming => Engine.PlayerProfile.UseOriginalX1SubTankTiming;
    protected override bool RemoveAfterCollection => !NativeTiming || HasCollectionCarrier;

    #region Precache
    [Precache]
    internal static void Precache()
    {
        Engine.CallPrecacheAction<Weapon>();
    }
    #endregion

    public SubTankItem()
    {
        SpriteSheetName = "X Weapons";
        DurationFrames = 0;

        SetAnimationNames("SubTank");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        floorContact = ceilingContact = supported = claimPending = retiring = false;
        if (!NativeTiming || CameraEventSlotAddress == 0) return;
        if (X2PlacedTank)
        {
            floorContact = X2HealthFloorContact;
            ceilingContact = X2HealthCeilingContact;
            return;
        }
        var pool = X3PlacedTank ? SnesObjectPoolController.X3StageObjects(Engine)?.Pool : OwnedX1PickupPool();
        byte prior = pool?.ReadRetainedByte(Index, 0x2B) ?? 0;
        floorContact = (prior & 4) != 0;
        ceilingContact = (prior & 8) != 0;
    }

    protected override void OnStartTouch(Entity entity)
    {
        if (NativeTiming && !HasCollectionCarrier && entity is Player player)
        {
            // X1 $81:E61A, X2 $01:DBD7 and X3 $01:DC11 latch contact for the next visit.
            if (player.Health > 0) claimPending = true;
            return;
        }
        base.OnStartTouch(entity);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!NativeTiming || HasCollectionCarrier) return;
        if (FrameCounter == 0)
        {
            Visible = InTankViewport();
            return;
        }
        if (retiring)
        {
            Kill();
            return;
        }
        if (KillOnOffscreen && !InRecoveryWindow(64))
        {
            Visible = false;
            RetireForProximity();
            return;
        }
        if (Collected)
        {
            // $81:E68E, $01:DC54 and $01:DC88 select removal on the restore visit.
            retiring = true;
            return;
        }
        if (claimPending)
        {
            // Each game scans four reserve slots after the camera gate. There
            // is no second overlap test and a failed claim spends no ID.
            claimPending = false;
            Visible = false;
            if (Engine.Player is { Alive: true, MarkedToRemove: false } player && player.Health > 0 &&
                (Engine.GameManager?.Context.SubTanks.Count ?? 0) < 4)
                base.OnStartTouch(player);
            else
                retiring = true;
            return;
        }
        // The first fall reads only the old ceiling bit, even if the slot
        // still carries a floor contact from its previous owner.
        if (FrameCounter == 2 && ceilingContact) return;
        AdvanceTankMotion(ref floorContact, ref supported);
    }

    protected override void OnCollecting(Player player)
    {
        if (!NativeTiming || HasCollectionCarrier)
            Engine.StartSubTankAcquiring();
        else if (Engine.CurrentGame == Content.OriginalGame.X1)
            Engine.StartNativeX1SubTankAcquiring();
        else
        {
            // X2 $01:DC40 / X3 $01:DC74 load 80. Restore follows the final decrement.
            Engine.PlayCollectionSound(Players.CollectionAudioAction.SubTank);
            Engine.FreezeForUpdates(81, Engine.HoldPlayerForCurrentUpdate);
        }
    }
}
