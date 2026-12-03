using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using XSharp.Engine.Parity;

namespace XSharp.Engine.Entities.Effects;

public sealed class X2ShoryukenTrailEffect : SpriteEffect
{
    [Graphics.Precache] internal new static void Precache() { }
    private X2ShoryukenFlameControl control = new();
    private EntityReference<Player> playerOwner;
    private long initializedFrame;
    public SnesObjectSlot NativeSlot { get; set; }
    public Player PlayerOwner { get => playerOwner; set => playerOwner = Engine.Entities.GetReferenceTo(value); }
    public override bool InitializeInCurrentUpdate => true;
    protected override void OnCreate()
    {
        base.OnCreate(); SpriteSheetName = BaseEngine.ShoryukenFlameSheet; SetAnimationNames("Original"); InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        var facing = Direction; var position = Origin; base.OnSpawn(); Direction = facing; DefaultDirection = Direction.RIGHT;
        initializedFrame = Engine.FrameCounter;
        PaletteName = BaseEngine.ShoryukenFlameSheet;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false; KillOnOffscreen = true;
        control.InitializeTrail(NativeSlot.ApplyFractions(position), Direction == Direction.RIGHT, () => Engine.RNG.NextValue());
        Visible = false; Animating = false;
    }
    protected override void OnThink()
    {
        base.OnThink(); if (Engine.Paused || Engine.FrameCounter == initializedFrame) return;
        control.Step(default, 0, PlayerOwner is { Alive: true, Shoryukening: true });
        Origin = control.Origin; Visible = control.Draw; Animating = false; SetCurrentAnimationByName("Original", control.Image);
        if (!control.Alive) Kill();
    }
    protected override void OnDeath()
    {
        if (NativeSlot.Address != 0) SnesObjectPoolController.GetOrCreate(Engine, 0xB48, 32, 12).Pool.Release(Index, Origin);
        base.OnDeath();
    }
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
