using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Scene32 actor10/subtype22 spawned by the player's celebration
/// marker. Samples the player origin once; image offsets place the forehead glint.</summary>
public sealed class X3CapsuleCrystalEffect : SpriteEffect
{
    [Precache]
    internal new static void Precache()
    { X3CapsulePalettes.Precache(Engine); X3CapsulePresentation.PrecacheCrystal(Engine); }
    private EntityReference<ArmorCapsuleX3> capsuleOwner;
    private X3CapsulePlayerAnimation control;
    private long initializedFrame;
    private Direction sampledDirection;
    public ArmorCapsuleX3 CapsuleOwner { get => capsuleOwner; set => capsuleOwner = Engine.Entities.GetReferenceTo(value); }
    public X3CapsulePlayerAnimation.State? ControlState => control?.Snapshot;
    public override bool InitializeInCurrentUpdate => true;
    protected override void OnCreate()
    {
        base.OnCreate(); SetAnimationNames("Original"); InitialAnimationName = "Original";
        SpawnOnNear = Respawnable = KillOnOffscreen = false;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }
    protected override void OnCreated()
    { base.OnCreated(); SpriteSheetName = X3CapsulePresentation.CrystalKey; PaletteName = X3CapsulePalettes.Key(0x80, 0xA0); }
    public override void Spawn() { sampledDirection = Direction; base.Spawn(); }
    protected override void OnSpawn()
    {
        base.OnSpawn(); Direction = sampledDirection; DefaultDirection = Direction.RIGHT;
        PaletteName = CapsuleOwner?.ScenePaletteName ?? X3CapsulePalettes.Key(0x80, 0xA0);
        Visible = Animating = false; Invincible = true;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        control = new(true); initializedFrame = Engine.FrameCounter; Advance();
    }
    protected override void OnPostSpawn() { base.OnPostSpawn(); Direction = sampledDirection; }
    protected override void OnThink()
    { base.OnThink(); if (!Engine.Paused && Engine.FrameCounter != initializedFrame) Advance(); }
    private void Advance()
    {
        var step = control.Advance(); Visible = step.Draw;
        if (step.Draw) { SetCurrentAnimationByName("Original", step.Image); Animating = false; }
        if (step.Finished) Kill();
    }
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => Box.EMPTY_BOX;
}
