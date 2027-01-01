using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.Items;

public partial class HeartTank : PlacedTankItem
{
    [NamedSnapshotOnly] private bool floorContact;
    [NamedSnapshotOnly] private bool supported;
    [NamedSnapshotOnly] private bool retiring;

    protected override bool UseOriginalTiming => Engine.PlayerProfile.UseOriginalX1HeartTankTiming;
    protected override bool RemoveAfterCollection => !NativeTiming ||
        (X2PlacedHeart || X3PlacedHeart ? HasCollectionCarrier : !Engine.AcquiringX1HeartTank);

    #region Precache
    [Precache]
    internal static void Precache()
    {
        Engine.CallPrecacheAction<Weapon>();
    }
    #endregion

    public HeartTank()
    {
        DurationFrames = 0;
        SpriteSheetName = "X Weapons";

        SetAnimationNames("HeartTank");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        floorContact = X2PlacedHeart && X2HealthFloorContact;
        supported = retiring = x2OpeningHeart = false;
        x2HeartVisit = 0;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!NativeTiming || HasCollectionCarrier) return;
        if (X2PlacedHeart && !Collected)
        {
            AdvanceX2Heart();
            return;
        }
        if (FrameCounter == 0)
        {
            X1ObjectSlotResources.Initialize(this);
            Visible = InTankViewport();
            return;
        }
        if (Collected)
        {
            // X1 $81:EB62 and X2 $01:E502 select retirement on the
            // restoration pass. The next item visit releases the record.
            Visible = false;
            if (retiring) Kill();
            retiring = true;
            return;
        }
        if (KillOnOffscreen && !(X3PlacedHeart ? InRecoveryWindow(64) : IsInLiveArea(VectorKind.ORIGIN)))
        {
            RetireForProximity();
            return;
        }
        AdvanceTankMotion(ref floorContact, ref supported);
    }

    internal void RetainX1Grant(int remaining)
    {
        // $81:EB37 restarts the clock at four. $81:EB58 spends one
        // point even if reaching 32 forced an early restoration.
        if (OwnedX1PickupPool() is { } pool && pool.TryGetOwnedSlot(Index, out var slot) &&
            slot.Address == CameraEventSlotAddress)
            pool.WriteRetainedWord(Index, 0x26, (ushort)(4 | remaining << 8));
    }

    protected override void OnCollecting(Player player)
    {
        Engine.StartHeartTankAcquiring();
        // X2 $01:E483 and X3 $01:E97B retire a capped pickup on
        // the next item visit, without entering a recovery hold.
        if (X2PlacedHeart && !Engine.AcquiringX2HeartTank || X3PlacedHeart && !Engine.AcquiringX3HeartTank)
            retiring = true;
    }
}
