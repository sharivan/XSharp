using System;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>X2 forehead glint for capsule and victory poses. Geometry
/// and graphics come from raw request $16.</summary>
public sealed class X2CapsuleCrystalEffect : SpriteEffect
{
    [Precache]
    internal new static void Precache() => X2CapsulePresentation.PrecacheCrystal(Engine);
    private X2CapsulePlayerAnimation control;
    private long initializedFrame;
    private Direction sampledDirection;
    public X2CapsulePlayerAnimation.State? ControlState => control?.Snapshot;
    public override bool InitializeInCurrentUpdate => true;

    internal static bool TrySpawn(Player player, out EntityReference<X2CapsuleCrystalEffect> crystal)
    {
        crystal = null;
        // $08:BFD0 scans the small records after requesting the graphics.
        // Only the integer position is copied. Both fractions survive reuse.
        if (!SnesObjectPoolController.TryGetEffectPool(Engine, 0x1818, 32, 40, out var pool) ||
            !Engine.Entities.TryCreate(out crystal, new { player.Direction, player.Layer }))
            return false;
        var child = crystal.Target;
        child.Origin = player.Origin.RoundToFloor();
        if (pool != null)
        {
            var slots = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
            if (!slots.TryReserveUntilDeath(child, out var slot))
                throw new InvalidOperationException("The checked X2 crystal slot became unavailable.");
            child.CameraEventSlotAddress = slot.Address;
            child.Origin = slot.ApplyFractions(child.Origin);
        }
        child.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate(); SetAnimationNames("Original"); InitialAnimationName = "Original";
        SpawnOnNear = Respawnable = KillOnOffscreen = false;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }
    protected override void OnCreated()
    { base.OnCreated(); SpriteSheetName = PaletteName = X2CapsulePresentation.CrystalKey; }
    public override void Spawn() { sampledDirection = Direction; base.Spawn(); }
    protected override void OnSpawn()
    {
        base.OnSpawn(); DefaultDirection = Direction.RIGHT; Direction = sampledDirection;
        Visible = Animating = false; Invincible = true;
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
