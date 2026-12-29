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
            // X2 $01:D576 and X3 $01:D809 submit this visit's pose before
            // collection. Its first countdown is on the next visit. Automatic
            // touch callbacks run before OnThink and consume one update here.
            bool insideController = (X2HealthRecovery || X3LaunchedHealth) && !HasCollectionCarrier;
            DurationFrameCounter = -ReserveCueDelay - (insideController ? 0 : 1);
            KillOnOffscreen = false;
            if (insideController)
                Animating = false;
            else
                Visible = false;
            Static = true;
        }
    }

    protected override bool RemoveAfterCollection => DurationFrameCounter >= 0;

    protected override void OnThink()
    {
        if (!Collected || (X2HealthRecovery || X3LaunchedHealth) && DurationFrameCounter >= 0)
            base.OnThink();
        else
        {
            if (X2HealthRecovery || X3LaunchedHealth)
                Visible = false;
            if (++DurationFrameCounter == 0)
            {
                Engine.PlayCollectionSound(CollectionAudioAction.SubTankFill);
                Kill();
            }
        }
    }
}
