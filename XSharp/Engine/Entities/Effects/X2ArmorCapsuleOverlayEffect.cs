using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Source actor4E. The admitting world capsule creates this prepared
/// visual/reward child; ownership is committed on its source animation marker.</summary>
public sealed class X2ArmorCapsuleOverlayEffect : SpriteEffect
{
    [Precache]
    internal new static void Precache()
    {
        foreach (var part in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs })
            X2CapsulePresentation.PrecacheOverlay(Engine, part);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2);
    }

    private EntityReference<Player> owner;
    private EntityReference<ArmorCapsule> capsuleOwner;
    public ArmorCapsule CapsuleOwner { get => capsuleOwner; set => capsuleOwner = Engine.Entities.GetReferenceTo(value); }
    private X2ArmorCapsuleOverlayControl control;
    private Vector sampledOrigin;
    private Direction sampledDirection;
    private long initializedFrame;
    private ArmorParts part = ArmorParts.Legs;
    public Player PlayerOwner { get => owner; set => owner = Engine.Entities.GetReferenceTo(value); }
    public ArmorParts Part
    {
        get => part;
        set
        {
            if (value is not (ArmorParts.Helmet or ArmorParts.Arms or ArmorParts.Body or ArmorParts.Legs))
                throw new System.ArgumentOutOfRangeException(nameof(value));
            if (ResourcesCreated && value != part) throw new System.InvalidOperationException("A live overlay cannot change its part.");
            part = value;
        }
    }
    public bool Outbound { get; set; }
    public X2ArmorCapsuleOverlayControl.State? ControlState => control?.Snapshot;
    // $00:D1C1 will reach a higher slot later in this pass. An earlier
    // recycled slot first samples the player on the next enemy pass.
    public override bool InitializeInCurrentUpdate => CameraEventSlotAddress == 0 ||
        CameraEventSlotAddress > (CapsuleOwner?.CameraEventSlotAddress ?? 0);
    public override int ControllerPriority => CameraEventSlotAddress == 0 ? base.ControllerPriority :
        100 + (CameraEventSlotAddress - 0x0D18) / 64;
    protected override void OnDeath()
    {
        base.OnDeath();
        CameraEventSlotAddress = 0;
    }
    private bool clearPalette;
    public override Palette Palette { get => clearPalette ? Engine.GetPaletteByName(X2CapsulePalettes.Key(0x80, 0xE4)) :
        PlayerOwner?.Palette ?? base.Palette; set => base.Palette = value; }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Original"); InitialAnimationName = "Original";
        SpawnOnNear = Respawnable = KillOnOffscreen = false;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }
    protected override void OnCreated()
    {
        base.OnCreated();
        control = new(Part, Outbound);
        SpriteSheetName = X2CapsulePresentation.OverlayKey(Part);
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (PlayerOwner == null) PlayerOwner = Engine.Player;
        initializedFrame = Engine.FrameCounter;
        control = new(Part, Outbound);
        DefaultDirection = Direction.RIGHT; Invincible = true; Animating = false; Visible = false;
        PaletteName = Engine.NormalPlayerPalette;
        Advance();
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Origin = sampledOrigin; Direction = sampledDirection;
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (!Engine.Paused && Engine.FrameCounter != initializedFrame) Advance();
    }
    private void Advance()
    {
        var player = PlayerOwner;
        if (player == null || !player.Alive || player.MarkedToRemove || player.Dying) { Kill(); return; }
        var step = control.Advance();
        if (step.InitializePresentation)
        {
            sampledOrigin = player.Origin.RoundToFloor() + new Vector(0, -64);
            if (CameraEventSlotAddress != 0)
                sampledOrigin += Origin - Origin.RoundToFloor();
            sampledDirection = player.Direction; Layer = player.Layer;
        }
        Origin = sampledOrigin; Direction = sampledDirection;
        Visible = step.Draw; clearPalette = step.ClearPaletteBits;
        if (step.Draw) { SetCurrentAnimationByName("Original", X2CapsulePresentation.OverlayFrame(Outbound, step.Image)); Animating = false; }
        if (step.SoundCommand is { } sound)
            Engine.PlayNativeSound(OriginalGame.X2, sound, "Capsule incoming upgrade overlay", GetType().FullName);
        if (step.RequestReward)
        {
            if (CapsuleOwner is { } capsule) capsule.GrantConfiguredReward();
            else Engine.TryAcquireArmorCapsule(OriginalGame.X2, Part);
            // $01:CDE5 dispatches even on the second inventory marker.
            if (!Outbound && CapsuleOwner is not { GrantUpgrade: false })
                player.X2ArmorReward(Part);
        }
        if (step.Remove) Kill();
    }
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => Box.EMPTY_BOX;
}
