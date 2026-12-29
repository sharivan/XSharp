using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Fixed $0CC8. The rescue holds the room and the pilot after
/// the ordinary enemy has released its own record.</summary>
public sealed class MosquitusRescue : Sprite, IX3RoomDoorLock, IPlayerControlSource
{
    internal const string Sheet = "X3.Mosquitus.Rescue";
    private EntityReference<Mosquitus> body;
    private EntityReference<Player> participant;
    private EntityReference<X3CapsuleDialogueHUD> window;
    private X3PlayerWaitControl wait;
    private bool transferred, previousVisibility, hiding;
    public MosquitusRescueControl Control { get; private set; } = new();
    public override int ControllerPriority => -100;
    public override byte? OriginalObjectPalette => 6;
    public override byte? OriginalObjectPriority => 2;
    protected override byte? OriginalObjectQueue => 4;
    bool IX3RoomDoorLock.BlocksRoomDoor => Alive && !MarkedToRemove;
    public bool ControlsPlayer(Player player) => wait?.Active == true && participant?.Target == player &&
        player is { Alive: true, Dying: false, IsCaptured: false, CrossingBossDoor: false };
    public PlayerControlFrame AdvancePlayerControl(Player player) => wait.AdvancePlayer(player);

    [Precache(PerLevel = true)]
    internal static void Precache() => Engine.PrecacheEntityAssets<X3CapsuleDialogueHUD>();

    internal static EntityReference<MosquitusRescue> Allocate(Mosquitus owner)
    {
        if (!Engine.Entities.TryCreate<MosquitusRescue>(out var reference)) return null;
        var actor = reference.Target;
        actor.body = Engine.Entities.GetReferenceTo(owner);
        actor.participant = Engine.Entities.GetReferenceTo(Engine.Player);
        actor.Layer = owner.Layer;
        actor.Spawn();
        return reference;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        DefaultDirection = Direction.LEFT;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = Animating = Visible = false;
        CanGoOutOfMapBounds = true;
        Control = new();
        wait = null;
        window = null;
        transferred = hiding = false;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    internal void ContinueAfterBody()
    {
        if (participant?.Target is not { } player || !player.TryLockSceneInput(this))
        {
            Kill();
            return;
        }
        transferred = true;
        wait = new();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (participant?.Target is not { Alive: true, Dying: false } player ||
            !transferred && body?.Target is not { Alive: true, MarkedToRemove: false })
        {
            Kill();
            return;
        }
        if (!hiding && Control.Phase == MosquitusRescueControl.State.Start)
        {
            previousVisibility = player.Visible;
            hiding = true;
            player.Visible = false;
            Engine.PlayNativeSound(OriginalGame.X3, 0x0D, "Mosquitus rescue", GetType().FullName);
        }
        var dialogue = window?.Target;
        var voice = dialogue?.DialogueSignals ?? default;
        Control.Advance(player.PixelOrigin, Engine.Camera.LeftTop, transferred || body?.Target?.Terminal == true,
            player.Standing && !player.PlayerSpawning, dialogue?.Spawning == true || voice.Printing,
            voice is { Visible: true, Mouth: 0 }, Mosquitus.Read);
        if (Control.BeginArrival)
        {
            wait?.Cancel();
            if (!player.TryBeginX3Rescue(this, Control.Arrival,
                Control.FacingRight ? Direction.LEFT : Direction.RIGHT))
            {
                Kill();
                return;
            }
            // $03:B2F7 introduces X inside the existing record. No
            // Player.OnSpawn runs here. $04:91FD resets both components
            // before the first descent, including a stationary old pilot.
            player.Velocity = player.Physics.TeleportSpeed * Vector.DOWN_VECTOR;
            hiding = false;
            player.Visible = true;
        }
        if (Control.RequestDialogue)
        {
            wait = new();
            RequestMessage();
        }
        if (Control.Phase == MosquitusRescueControl.State.Complete)
        {
            if (player.TryFinishX3Rescue(this))
                Engine.ResumeStageMusic(OriginalGame.X3, 0x17);
            Kill();
            return;
        }
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        PlaceWithoutCollision(Control.Origin);
        Visible = Control.Visible;
        if (Visible) SetCurrentAnimationByName("Original", Control.SheetImage);
    }

    private void RequestMessage()
    {
        var pool = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (pool is { Pool.HasFree: false } || !Engine.Entities.TryCreate<X3CapsuleDialogueHUD>(out window)) return;
        var hud = window.Target;
        if (pool != null && !pool.TryReserveUntilDeath(hud, out _))
            throw new InvalidOperationException("Dialogue allocation changed during the fixed pass.");
        hud.InitialMessageId = 0x4D;
        hud.SetSceneMessage(Mosquitus.Message);
        hud.Spawn();
    }

    protected override void OnDeath()
    {
        if (participant?.Target is { } player)
        {
            if (hiding) player.Visible = previousVisibility;
            if (Control.Phase != MosquitusRescueControl.State.Complete)
                player.CancelX3Intro(this);
            player.ReleaseSceneInput(this);
        }
        wait?.Cancel();
        window?.Target?.Kill();
        base.OnDeath();
    }
}
