using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>Non-damaging native cursor; normal engine limits, equipment and
/// per-player one-cursor admission are enforced by the registered ability.</summary>
[NativeSoundGame(OriginalGame.X2)]
public sealed class X2ItemTracerWeapon : Weapon
{
    [Precache]
    internal new static void Precache()
    {
        Engine.PrecacheNativeSoundContext(OriginalGame.X2);
        var sheet = Engine.CreateSpriteSheet("X2 Item Tracer", true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromAsset("Sprites.X.X2ItemTracer.png");
        var sequence = sheet.AddFrameSquence("Cursor");
        for (int i = 0; i < 10; i++)
            sequence.AddFrame(new Box(i * 64 + 31, 31, i * 64, 0, 64, 64), Box.EMPTY_BOX);
        sheet.ReleaseCurrentTexture();
    }
    private X2ItemTracerControl control = new();
    private long initializedFrame;
    public Player PlayerOwner
    {
        get => (Player) Shooter; set => Shooter = value;
    }
    public X2ItemTracerControl.State OriginalState => control.Snapshot;
    public override bool InitializeInCurrentUpdate => true;
    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X2 Item Tracer";
        SetAnimationNames("Cursor");
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        Layer = 1; // $01:897B ORA #$36 forces both priority bits.
        initializedFrame = Engine.FrameCounter;
        DefaultDirection = Direction.RIGHT;
        Direction = PlayerOwner.Direction;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false;
        PaletteName = null;
        control.Initialize(PlayerOwner.Origin, Direction == Direction.RIGHT);
        Sync();
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }
    protected override void OnPostThink()
    {
        base.OnPostThink();
        if (Engine.FrameCounter == initializedFrame)
        {
            control.Initialize(PlayerOwner.Origin, Direction == Direction.RIGHT);
            Sync();
        }
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initializedFrame)
        {
            control.Step(Engine.FirstItemTracerTarget(), Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
            if (control.SoundRequested is { } sound)
                Engine.PlayNativeSound(OriginalGame.X2, sound, "Item Tracer target lock", GetType().FullName);
        }
        Sync();
        if (!control.Alive)
            Kill();
    }
    private void Sync()
    {
        Origin = control.Origin;
        Velocity = Vector.NULL_VECTOR;
        Damage = 0;
        Animating = false;
        Visible = control.Visible;
    }
    public override bool CanHit(Enemy enemy)
    {
        return false;
    }

    protected override void OnStartTouch(Entity entity)
    {
    }
    protected override void DoPhysics()
    {
    }
    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (control.Visible)
            animation.Render(target, Engine.GetSpriteSheetByName("X2 Item Tracer").GetFrame(control.Image));
    }
}
