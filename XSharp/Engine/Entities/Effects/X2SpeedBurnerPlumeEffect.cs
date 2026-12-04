using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

public sealed class X2SpeedBurnerPlumeEffect : SpriteEffect
{
    [Graphics.Precache] internal new static void Precache() { }
    private EntityReference<X2SpeedBurnerWeapon> emitter;
    private X2SpeedBurnerPlumeControl control = new();
    private long initializedFrame;
    public X2SpeedBurnerWeapon Emitter { get => emitter; set => emitter = Engine.Entities.GetReferenceTo(value); }
    public bool LowerOrbit { get; set; }
    public SnesObjectSlot NativeSlot { get; set; }
    public override bool InitializeInCurrentUpdate => true;

    protected override void OnCreate()
    {
        base.OnCreate(); SpriteSheetName = BaseEngine.SpeedBurnerSheet; SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        var position = Origin; var facing = Direction;
        base.OnSpawn(); Direction = facing; DefaultDirection = Direction.LEFT;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false; initializedFrame = Engine.FrameCounter;
        control.Begin(NativeSlot.ApplyFractions(position), LowerOrbit);
        Advance(); Sync();
    }

    protected override void OnPostSpawn() { base.OnPostSpawn(); Sync(); }
    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initializedFrame) Advance();
        if (!control.Alive) { Kill(); return; }
        Sync();
    }

    private void Advance()
    {
        bool ownerAlive = Emitter != null && (Emitter.Alive || Emitter.Spawning) && !Emitter.MarkedToRemove;
        control.Step(ownerAlive, ownerAlive ? Emitter.IntegerHorizontalMotion : 0,
            Engine.FrameCounter, Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        if (control.BubbleRequested) Engine.EmitX2WaterVapor(control.Origin, Direction, Layer);
    }

    private void Sync()
    {
        Origin = control.Origin; Velocity = control.Velocity; Visible = control.Visible;
        Priority = control.DrawQueue / 2;
        PaletteName = BaseEngine.SpeedBurnerSheet;
        SetCurrentAnimationByName("Original", control.Image); Animating = false;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void OnDeath()
    {
        if (NativeSlot.Address != 0)
            SnesObjectPoolController.GetOrCreate(Engine, 0xB48, 32, 12).Pool.Release(Index, Origin);
        NativeSlot = default; base.OnDeath();
    }
}
