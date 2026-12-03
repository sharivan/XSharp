using System;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Prepared small-pool37 image12 presentation. Particle velocity RNG
/// belongs to initialization; the enclosing body owns emission/position RNG.</summary>
public sealed class X1ArmorCapsuleParticleEffect : SpriteEffect
{
    [Precache]
    internal new static void Precache()
    {
        X1CapsulePalettes.Precache(Engine);
        if (Engine.GetSpriteSheetByName(X1CapsulePresentation.BodyKey) == null)
            X1CapsulePresentation.PrecacheBody(Engine);
    }
    private X1ArmorCapsuleParticleControl control;
    private EntityReference<X1CapsulePlayerScene> sceneOwner;
    private long initializedFrame;
    private FixedSingle sampledX;
    private Direction sampledDirection;
    public X1CapsulePlayerScene SceneOwner { get => sceneOwner; set => sceneOwner = Engine.Entities.GetReferenceTo(value); }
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
    public X1ArmorCapsuleParticleControl.State? ControlState => control?.Snapshot;
    public override bool InitializeInCurrentUpdate => true;
    public override Palette Palette
    {
        get => Engine.GetPaletteByName(X1CapsulePalettes.Key(0xC0, SceneOwner?.PaletteState?.BeamResource ?? 0x160)) ?? base.Palette;
        set => base.Palette = value;
    }
    protected override void OnCreate()
    {
        base.OnCreate(); SetAnimationNames("Original"); InitialAnimationName = "Original";
        SpawnOnNear = Respawnable = KillOnOffscreen = false;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }
    protected override void OnCreated()
    {
        base.OnCreated(); SpriteSheetName = X1CapsulePresentation.BodyKey; PaletteName = X1CapsulePalettes.Key(0xC0, 0x160);
    }
    public override void Spawn() { sampledDirection = Direction; base.Spawn(); }
    protected override void OnSpawn()
    {
        base.OnSpawn(); sampledX = Origin.X.Floor(); Direction = sampledDirection;
        control = new(GrowthStage, unchecked((ushort)Origin.Y.Floor()));
        initializedFrame = Engine.FrameCounter; Invincible = true; Animating = false; Advance();
    }
    protected override void OnPostSpawn() { base.OnPostSpawn(); SyncPosition(); Direction = sampledDirection; }
    protected override void OnThink()
    { base.OnThink(); if (!Engine.Paused && Engine.FrameCounter != initializedFrame) Advance(); }
    private void Advance()
    {
        var step = control.Advance(Engine.RNG.NextValue); SyncPosition(); Visible = step.Draw;
        if (step.Draw) { SetCurrentAnimationByName("Original", step.Image); Animating = false; }
        if (step.Remove) Kill();
    }
    private void SyncPosition() => Origin = (sampledX, (FixedSingle)(control.Snapshot.YRaw / 256.0));
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => Box.EMPTY_BOX;
}
