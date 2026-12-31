using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>$03:B0DC. The fixed record outlives the linked body. Its
/// first message and return each get one ordinary small-effect request.</summary>
public sealed class RexPartner : Sprite, IPlayerControlSource
{
    internal const string Sheet = "X3.Rex.Partner";
    private EntityReference<Rex> body;
    private EntityReference<RexGate> gate;
    private EntityReference<X3CapsuleDialogueHUD> window;
    private X3PlayerApproachControl approach = new();
    public RexPartnerControl Control { get; private set; } = new();
    public override int ControllerPriority => -100;
    public override byte? OriginalObjectPalette => 6;
    public override byte? OriginalObjectPriority => 2;
    protected override byte? OriginalObjectQueue => 0;
    public bool ControlsPlayer(Player player) => approach.Controls(player);
    public PlayerControlFrame AdvancePlayerControl(Player player) => approach.Advance(player);

    [Precache(PerLevel = true)]
    internal static void Precache() => Engine.PrecacheEntityAssets<X3CapsuleDialogueHUD>();

    internal static EntityReference<RexPartner> Allocate(Rex source, EntityReference<RexGate> gate)
    {
        if (!Engine.Entities.TryCreate<RexPartner>(out var reference)) return null;
        var partner = reference.Target;
        partner.body = Engine.Entities.GetReferenceTo(source);
        partner.gate = gate;
        partner.Layer = source.Layer;
        partner.Spawn();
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
        approach = new();
        window = null;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        var dialogue = window?.Target;
        if (dialogue != null) dialogue.ResourceBusy = false;
        var signals = dialogue?.DialogueSignals ?? default;
        bool held = Control.RestrictEnemies;
        var player = Engine.Player;
        bool linked = body?.Target is { Alive: true, MarkedToRemove: false };
        bool walking = player != null && approach.Controls(player);
        Control.Advance(Engine.World.ForegroundLayout, Engine.Camera.LeftTop, linked,
            dialogue?.Spawning == true || signals.Printing, signals is { Visible: true, Mouth: 0 },
            walking, approach.Stationary, Rex.Read);
        if (held && !Control.RestrictEnemies) body?.Target?.ResumeControl();
        if (Control.SignalGate) gate?.Target?.Signal();
        if (Control.RequestApproach) approach.Begin(Engine, this, Control.Target);
        if (Control.Message != 0) RequestMessage((byte)Control.Message);
        if (Control.Phase == RexPartnerControl.Step.Done)
        {
            Kill();
            return;
        }
        Direction = Control.Right ? Direction.RIGHT : Direction.LEFT;
        PlaceWithoutCollision(Control.Origin);
        Visible = Control.Submitted;
        if (Visible)
            SetCurrentAnimationByName("Original", Control.Image switch
            {
                99 => 20,
                >= 60 and <= 66 => Control.Image - 47,
                _ => Control.Image
            });
    }

    private void RequestMessage(byte id)
    {
        var pool = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (pool is { Pool.HasFree: false } || !Engine.Entities.TryCreate<X3CapsuleDialogueHUD>(out window)) return;
        var hud = window.Target;
        if (pool != null && !pool.TryReserveUntilDeath(hud, out _))
            throw new InvalidOperationException("Dialogue allocation changed during the fixed pass.");
        hud.InitialMessageId = id;
        hud.SetSceneMessage(Rex.Message(id));
        // $02:F9F5 cannot queue the font while the landing transfer
        // still occupies $1F38. The next fixed pass sees it drained.
        hud.ResourceBusy = Control.Phase == RexPartnerControl.Step.FirstMessage;
        hud.Spawn();
    }

    protected override void OnDeath()
    {
        approach.End(this, cancelled: true);
        window?.Target?.Kill();
        if (Control.RestrictEnemies) body?.Target?.ResumeControl();
        base.OnDeath();
    }
}
