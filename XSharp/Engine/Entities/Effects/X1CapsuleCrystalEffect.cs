using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>X1 small-pool10 forehead glint, allocated by action38's old
/// flag01 marker. Geometry and graphics come from its raw upload16, not gfx9B.</summary>
public sealed class X1CapsuleCrystalEffect : SpriteEffect, IX1SmallPoolEffect
{
    [Precache]
    internal new static void Precache() => X1CapsulePresentation.PrecacheCrystal(Engine);
    [field: XSharp.Serialization.NamedSnapshotOnly]
    public int NativeSlot { get; internal set; } = -1;
    public override bool UpdateAfterCamera => NativeSlot >= 0 && Engine.UseOriginalObjectSlots;
    private X1CapsulePlayerAnimation control;
    private long initializedFrame;
    private Direction sampledDirection;
    public X1CapsulePlayerAnimation.State? ControlState => control?.Snapshot;
    public override bool InitializeInCurrentUpdate => true;
    protected override void OnCreate()
    {
        base.OnCreate(); SetAnimationNames("Original"); InitialAnimationName = "Original";
        SpawnOnNear = Respawnable = KillOnOffscreen = false;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }
    protected override void OnCreated()
    { base.OnCreated(); SpriteSheetName = PaletteName = X1CapsulePresentation.CrystalKey; }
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
        var step = control.Advance(); Visible = step.Draw && (!UpdateAfterCamera || InX1Viewport());
        if (step.Draw) { SetCurrentAnimationByName("Original", step.Image); Animating = false; }
        if (step.Finished) Kill();
    }
    protected override void OnDeath()
    {
        if (NativeSlot >= 0 && Engine.UseOriginalObjectSlots)
        {
            var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1928, 32, 31).Pool;
            if (pool.TryGetOwnedSlot(Index, out _))
            {
                pool.WriteRetainedWord(Index, 10, 0x2D10);
                if (control?.Snapshot is { Entry: >= 0 } state)
                {
                    var cell = X1CapsulePlayerData.Crystal[state.Entry];
                    pool.WriteRetainedByte(Index, 0x11, Direction == Direction.RIGHT ? (byte)0x60 : (byte)0x20);
                    pool.WriteRetainedByte(Index, 0x12, 0);
                    pool.WriteRetainedByte(Index, 0x13, state.Remaining);
                    pool.WriteRetainedWord(Index, 0x14, (ushort)(0xE738 + 3 * state.Entry));
                    pool.WriteRetainedWord(Index, 0x16, (ushort)(0xA3 | (cell.Image | 0x80) << 8));
                    pool.WriteRetainedByte(Index, 0x18, 8);
                }
            }
        }
        base.OnDeath();
    }
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => Box.EMPTY_BOX;
}
