using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;

using static XSharp.Engine.Consts;

namespace XSharp.Engine.Entities.Items;

public enum BigHealthRecoverState
{
    DROPPING = 0,
    IDLE = 1
}

public class BigHealthRecover : Item, IFSMEntity<BigHealthRecoverState>
{
    private const int ReserveCueDelay = 4;

    #region Precache
    [Precache]
    internal static void Precache()
    {
        Engine.CallPrecacheAction<Weapon>();
    }
    #endregion

    public BigHealthRecoverState State
    {
        get => GetState<BigHealthRecoverState>();
        set => SetState(value);
    }

    public BigHealthRecover()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        SpriteSheetName = "X Weapons";

        SetAnimationNames("BigHealthRecoverDropping", "BigHealthRecoverIdle");

        SetupStateArray<BigHealthRecoverState>();
        RegisterState(BigHealthRecoverState.DROPPING, "BigHealthRecoverDropping");
        RegisterState(BigHealthRecoverState.IDLE, "BigHealthRecoverIdle");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        State = BigHealthRecoverState.DROPPING;
    }

    protected override void OnLanded()
    {
        base.OnLanded();

        State = BigHealthRecoverState.IDLE;
    }

    protected override void OnCollecting(Player player)
    {
        if (!Engine.TryStoreSubTankHealth(2, out bool full))
            player.Heal(BIG_HEALTH_RECOVER_AMOUNT);
        else if (!full)
        {
            // Keep the original pickup controller for the delayed sound. OnThink also runs on the contact update.
            DurationFrameCounter = -ReserveCueDelay - 1;
            KillOnOffscreen = false;
            Visible = false;
            Static = true;
        }
    }

    protected override bool RemoveAfterCollection => DurationFrameCounter >= 0;

    protected override void OnThink()
    {
        if (!Collected)
            base.OnThink();
        else if (++DurationFrameCounter == 0)
        {
            Engine.PlayCollectionSound(CollectionAudioAction.SubTankFill);
            Kill();
        }
    }
}
