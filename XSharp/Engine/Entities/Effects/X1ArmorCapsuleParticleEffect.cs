using System;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Prepared small-pool37 image12 presentation. Particle velocity RNG
/// belongs to initialization; the enclosing body owns emission/position RNG.</summary>
public sealed class X1ArmorCapsuleParticleEffect : SpriteEffect, IX1MovingPoolEffect
{
    [Precache]
    internal new static void Precache()
    {
        X1CapsulePalettes.Precache(Engine);
        if (Engine.GetSpriteSheetByName(X1CapsulePresentation.BodyKey) == null)
            X1CapsulePresentation.PrecacheBody(Engine);
    }
    [field: XSharp.Serialization.NamedSnapshotOnly]
    public int NativeSlot { get; internal set; } = -1;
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
    public override bool UpdateAfterCamera => NativeSlot >= 0 && Engine.UseOriginalObjectSlots;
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
    public override void Spawn()
    {
        sampledDirection = NativeSlot >= 0 ? Direction.LEFT : Direction;
        base.Spawn();
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        sampledX = NativeSlot >= 0 ? Origin.X : Origin.X.Floor();
        Direction = sampledDirection;
        byte fraction = NativeSlot >= 0 ? unchecked((byte)(Origin.Y.RawValue >> 8)) : (byte)0;
        control = new(GrowthStage, unchecked((ushort)Origin.Y.Floor()), fraction);
        initializedFrame = Engine.FrameCounter; Invincible = true; Animating = false; Advance();
    }
    protected override void OnPostSpawn() { base.OnPostSpawn(); SyncPosition(); Direction = sampledDirection; }
    protected override void OnThink()
    { base.OnThink(); if (!Engine.Paused && Engine.FrameCounter != initializedFrame) Advance(); }
    private void Advance()
    {
        // Rev 1 $82:FAAB masks eleven bits of A after $84:9086.
        // The saved seed and the returned accumulator share only the low byte.
        var step = control.Advance(Engine.RNG.NextAccumulatorValue);
        SyncPosition();
        Visible = step.Draw && (!UpdateAfterCamera || InX1Viewport());
        if (step.Draw) { SetCurrentAnimationByName("Original", step.Image); Animating = false; }
        if (step.Remove) Kill();
    }
    private void SyncPosition()
    {
        Origin = (sampledX, FixedSingle.FromSubpixels(control.Snapshot.YRaw));
        Velocity = (0, FixedSingle.FromSubpixels(-control.Snapshot.Velocity));
    }

    protected override void OnDeath()
    {
        // $82:FA80..FAD6 initializes one image, then leaves its script
        // clock alone. The small-effect slot controller stores final speeds.
        if (NativeSlot >= 0 && Engine.UseOriginalObjectSlots)
        {
            var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1928, 32, 31).Pool;
            if (pool.TryGetOwnedSlot(Index, out _))
            {
                pool.WriteRetainedWord(Index, 0x0A, (ushort)(0x37 | GrowthStage << 8));
                if (control != null)
                {
                    pool.WriteRetainedWord(Index, 0x0C, control.Snapshot.TargetY);
                    pool.WriteRetainedByte(Index, 0x11, 0x28);
                    pool.WriteRetainedWord(Index, 0x12, 0x0802);
                    pool.WriteRetainedWord(Index, 0x14, 0xB718);
                    pool.WriteRetainedWord(Index, 0x16, 0x8C26);
                    pool.WriteRetainedByte(Index, 0x18, 0);
                    pool.WriteRetainedWord(Index, 0x1E, 0x40);
                }
            }
        }
        base.OnDeath();
    }
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => Box.EMPTY_BOX;
}
