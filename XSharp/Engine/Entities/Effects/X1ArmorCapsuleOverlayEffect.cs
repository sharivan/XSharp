using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Source actor4E. The admitting world capsule creates this prepared
/// visual/reward child; ownership is committed on its source animation marker.</summary>
public sealed class X1ArmorCapsuleOverlayEffect : SpriteEffect
{
    [Precache]
    internal new static void Precache()
    {
        foreach (var part in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs })
            X1CapsulePresentation.PrecacheOverlay(Engine, part);
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
    }

    private EntityReference<Player> owner;
    private EntityReference<ArmorCapsule> capsuleOwner;
    public ArmorCapsule CapsuleOwner { get => capsuleOwner; set => capsuleOwner = Engine.Entities.GetReferenceTo(value); }
    private X1ArmorCapsuleOverlayControl control;
    private Vector sampledOrigin;
    private Direction sampledDirection;
    private long initializedFrame;
    private X1CapsuleReward reward;
    public Player PlayerOwner { get => owner; set => owner = Engine.Entities.GetReferenceTo(value); }
    public X1CapsuleReward Reward
    {
        get => reward;
        set
        {
            if (!System.Enum.IsDefined(value)) throw new System.ArgumentOutOfRangeException(nameof(value));
            if (ResourcesCreated && value != reward) throw new System.InvalidOperationException("A live overlay cannot change its reward.");
            reward = value;
        }
    }
    public bool Outbound { get; set; }
    public X1ArmorCapsuleOverlayControl.State? ControlState => control?.Snapshot;
    [field: XSharp.Serialization.NamedSnapshotOnly]
    internal bool InitializeOnAllocation { get; set; } = true;
    [field: XSharp.Serialization.NamedSnapshotOnly]
    internal bool HasOverlayAttributes { get; set; }
    public override bool InitializeInCurrentUpdate => InitializeOnAllocation;
    public override Palette Palette { get => PlayerOwner?.Palette ?? base.Palette; set => base.Palette = value; }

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
        control = new(Reward, Outbound);
        SpriteSheetName = X1CapsulePresentation.OverlayKey(control.Part);
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (PlayerOwner == null) PlayerOwner = Engine.Player;
        initializedFrame = Engine.FrameCounter;
        control = new(Reward, Outbound);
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
            sampledOrigin = X1CapsuleOverlaySlots.Initialize(this, control.Part,
                player.Origin.RoundToFloor() + new Vector(0, -64), player.Direction);
            sampledDirection = player.Direction; Layer = player.Layer;
        }
        Origin = sampledOrigin; Direction = sampledDirection;
        Visible = step.Draw;
        if (step.Draw)
        {
            X1CapsuleOverlaySlots.Submit(this, control, step);
            SetCurrentAnimationByName("Original", X1CapsulePresentation.OverlayFrame(Outbound, step.Image));
            Animating = false;
        }
        if (step.SoundCommand is { } sound)
            Engine.PlayNativeSound(OriginalGame.X1, sound, "Capsule incoming upgrade overlay", GetType().FullName);
        if (step.RequestReward)
        {
            if (CapsuleOwner is { } capsule) capsule.GrantConfiguredReward();
            else Engine.TryAcquireX1CapsuleReward(Reward);
        }
        if (step.Remove) Kill();
    }
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => Box.EMPTY_BOX;
}
