using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.Items;

public class HeartTank : PlacedTankItem
{
    [NamedSnapshotOnly] private bool floorContact;
    [NamedSnapshotOnly] private bool supported;
    [NamedSnapshotOnly] private bool retiring;

    protected override bool UseOriginalTiming => Engine.PlayerProfile.UseOriginalX1HeartTankTiming;
    protected override bool RemoveAfterCollection => !NativeTiming || !Engine.AcquiringX1HeartTank;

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
        floorContact = supported = retiring = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!NativeTiming || HasCollectionCarrier) return;
        if (FrameCounter == 0)
        {
            Visible = InX1Viewport();
            return;
        }
        if (Collected)
        {
            // $81:EB62 changes to the release state on the restoration pass.
            Visible = false;
            if (retiring) Kill();
            retiring = true;
            return;
        }
        if (KillOnOffscreen && !IsInLiveArea(VectorKind.ORIGIN))
        {
            RetireForProximity();
            return;
        }
        AdvanceTankMotion(ref floorContact, ref supported);
    }

    protected override void OnCollecting(Player player)
    {
        Engine.StartHeartTankAcquiring();
    }
}
