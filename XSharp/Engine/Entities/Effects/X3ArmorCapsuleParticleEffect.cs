using System;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Prepared presentation of scene32 actor39. The world emitter owns
/// allocation and X-offset RNG. Velocity RNG belongs to this actor's first update.</summary>
public sealed class X3ArmorCapsuleParticleEffect : SpriteEffect
{
    [Precache]
    internal new static void Precache()
    {
        X3CapsulePresentation.PrecacheBody(Engine, false);
        X3CapsulePresentation.PrecacheBody(Engine, true);
    }
    private X3ArmorCapsuleParticleControl control;
    private long initializedFrame;
    private FixedSingle sampledX;
    private Direction sampledDirection;
    private EntityReference<ArmorCapsuleX3> capsuleOwner;
    public ArmorCapsuleX3 CapsuleOwner { get => capsuleOwner; set => capsuleOwner = Engine.Entities.GetReferenceTo(value); }
    public byte GrowthStage
    {
        get;
        set
        {
            if (value > 7) throw new ArgumentOutOfRangeException(nameof(value));
            if (control != null && value != field) throw new InvalidOperationException("A live particle cannot change growth stage.");
            field = value;
        }
    } = 1;
    public bool Enhanced
    {
        get;
        set
        {
            if (ResourcesCreated && value != field) throw new InvalidOperationException("A live particle cannot change its prepared palette.");
            field = value;
        }
    }
    public X3ArmorCapsuleParticleControl.State? ControlState => control?.Snapshot;
    public override bool InitializeInCurrentUpdate => true;

    protected override void OnCreate()
    {
        base.OnCreate(); SetAnimationNames("Original"); InitialAnimationName = "Original";
        SpawnOnNear = Respawnable = KillOnOffscreen = false;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }
    protected override void OnCreated()
    {
        base.OnCreated(); SpriteSheetName = PaletteName = X3CapsulePresentation.BodyKey(Enhanced);
    }
    public override void Spawn()
    {
        sampledDirection = Direction; // Entity.Spawn resets it before OnSpawn.
        base.Spawn();
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        PaletteName = CapsuleOwner?.BeamPaletteName ?? X3CapsulePresentation.BodyKey(Enhanced);
        sampledX = Origin.X.Floor(); Direction = sampledDirection;
        control = new(GrowthStage, unchecked((ushort)Origin.Y.Floor()));
        initializedFrame = Engine.FrameCounter; Invincible = true; Animating = false;
        Advance();
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn(); SyncPosition(); Direction = sampledDirection;
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (!Engine.Paused && Engine.FrameCounter != initializedFrame) Advance();
    }
    private void Advance()
    {
        var step = control.Advance(Engine.RNG.NextValue);
        SyncPosition(); Visible = step.Draw;
        if (step.Draw) { SetCurrentAnimationByName("Original", step.Image); Animating = false; }
        if (step.Remove) Kill();
    }
    private void SyncPosition() => Origin = (sampledX, (FixedSingle)(control.Snapshot.YRaw / 256.0));
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => Box.EMPTY_BOX;
}
