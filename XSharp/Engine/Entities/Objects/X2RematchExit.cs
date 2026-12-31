using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>X2 $2A:EFC1. The type 0 ID $0E is a separate stage event,
/// not a ninth boss or another variant of the active transfer pad.</summary>
internal sealed class X2RematchExit : Entity, IMovieActorState, ICameraShakeSource
{
    internal enum Phase : byte { Waiting, Message = 2, Complete = 4 }
    private EntityReference<X2CapsuleDialogueHUD> dialogue;
    internal Phase Step { get; private set; }

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
        if (X2CapsuleDialoguePresentation.HasRematchProgram)
            Engine.PrecacheEntityAssets<X2CapsuleDialogueHUD>();
    }

    // This slot runs after the player and before $00:E135 samples the pulse.
    private SteppedShakeControl shake = new();
    public bool CameraShakeActive => shake.Active;
    public bool PublishesEventScroll => true;
    public Vector CameraShakeOffset => new(0, shake.Offset);
    public override int ControllerPriority => 100 + (CameraEventSlotAddress == 0 ? 0 : (CameraEventSlotAddress - 0x1518) / 48);
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "stage", dispatch = 0x0E, phase = (byte)Step, mask = Engine.X2RematchMask,
        shake = shake.Remaining, offset = shake.Offset,
        printing = X2CapsuleDialogueHUD.FortressMessageOpen(dialogue),
        ownedSlots = CameraEventSlotAddress == 0 ? null : new[] { CameraEventSlotAddress }
    };

    internal override bool CanReserveCameraEvent()
    {
        if (!base.CanReserveCameraEvent()) return false;
        if (!Engine.UseOriginalObjectSlots) return true;
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1518, 48, 16);
        if (!pool.TryReserveUntilDeath(this, out var slot)) return false;
        CameraEventSlotAddress = slot.Address;
        return true;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        Step = Phase.Waiting;
        dialogue = null;
        shake = new();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.FreezingSprites ||
            Engine.CurrentGame != OriginalGame.X2 || Engine.CurrentStage != 12 ||
            Engine.CurrentCheckpoint?.Point != 1 ||
            Engine.Player is not { Alive: true, MarkedToRemove: false, Dying: false } player || player.Health <= 0)
            return;

        if (Step == Phase.Waiting)
        {
            if (player.PlayerSpawning || !player.HasFloorContact || Engine.X2RematchMask != 0xFF) return;
            player.BeginEncounterHold(this);
            if (!player.IsEncounterHeldBy(this)) return;
            // $02:E7B4 can fail to find a slot. Even then the event
            // waits until its next update before checking the busy bit.
            Step = Phase.Message;
            dialogue = X2CapsuleDialogueHUD.RequestFortressMessage(Engine, 0x30);
            return;
        }

        if (Step == Phase.Message && !X2CapsuleDialogueHUD.FortressMessageOpen(dialogue))
        {
            Step = Phase.Complete;
            player.EndEncounterHold(this);
            Engine.FinishX2Rematches(player);
        }

        // $2A:EFFA..F01F is common to the message and the entire exit.
        // The last scan still runs when X disappears, before $00:99FB.
        if (Step == Phase.Complete && !player.X2VictoryScanning) return;
        int tick = unchecked((byte)ILogicClockSource.GetTick(this));
        if ((tick & 63) == 0) shake.Begin(64, 3, 1);
        shake.Advance();
        Engine.EmitX2RegionBurst(Origin + (-128, -128), tick, 1, 255, 255, Cue);
    }

    private static void Cue(byte command) =>
        Engine.PlayNativeSound(OriginalGame.X2, command, "Rematch exit", typeof(X2RematchExit).FullName, "Common");

    protected override void OnDeath()
    {
        if (Step == Phase.Message) Engine.Player?.EndEncounterHold(this);
        base.OnDeath();
    }
}
