using XSharp.Engine.Parity;
using XSharp.Engine.Players;

namespace XSharp.Engine.Entities.Effects;

public sealed class X1ShotgunIceEffect : SpriteEffect
{
    [Graphics.Precache] internal new static void Precache() { }
    public SnesObjectSlot NativeSlot { get; set; }
    public int DebrisIndex { get; set; }
    public bool Right { get; set; }
    public override bool InitializeInCurrentUpdate => true;
    private X1ShotgunIceParticle particle = new();
    private long initializedFrame;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.ShotgunIceSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initializedFrame = Engine.FrameCounter;
        CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        DefaultDirection = Direction.LEFT;
        Direction = Right ^ (DebrisIndex >= 0 && (DebrisIndex & 1) != 0) ? Direction.RIGHT : Direction.LEFT;
        if (DebrisIndex < 0) particle.BeginTrail(Origin, Engine.X1WeaponView, NativeSlot);
        else particle.BeginDebris(Origin, Right, DebrisIndex, Engine.RNG, Engine.X1WeaponView, NativeSlot);
        Sync();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter) return;
        particle.Step(Engine.X1WeaponView);
        Sync();
        if (particle.Routine == 0) Kill();
    }

    private void Sync()
    {
        Origin = particle.Origin;
        Velocity = particle.Velocity;
        Visible = particle.Visible;
        SetCurrentAnimationByName("Original", particle.Image);
        PaletteName = BaseEngine.ShotgunIceSheet;
        Animating = false;
    }

    protected override void DoPhysics() { }
}
