using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.Items;

public class SubTankItem : PlacedTankItem
{
    [NamedSnapshotOnly] private bool floorContact;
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
        floorContact = supported = claimPending = retiring = false;
    }

    protected override void OnStartTouch(Entity entity)
    {
        if (NativeTiming && !HasCollectionCarrier && entity is Player player)
        {
            // $81:E5C2 / $81:E61A advance the last submitted pose on contact.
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
            Visible = InX1Viewport();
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
            // $81:E68E selects removal on the dispatcher restoration pass.
            retiring = true;
            return;
        }
        if (claimPending)
        {
            // $81:E633 scans four reserve slots after the camera gate. There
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
        AdvanceTankMotion(ref floorContact, ref supported);
    }

    protected override void OnCollecting(Player player)
    {
        if (NativeTiming && !HasCollectionCarrier)
            Engine.StartNativeX1SubTankAcquiring();
        else
            Engine.StartSubTankAcquiring();
    }
}
