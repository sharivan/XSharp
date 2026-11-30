using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Native Giga small actor00. Allocation/type RNG belongs to Player;
/// the effect initializes its position with two further draws only for stars.</summary>
public sealed class X2GigaAmbientEffect : SpriteEffect
{
    [Precache]
    internal new static void Precache()
    {
        var sheet = Engine.CreateSpriteSheet("X2 Giga Ambient", true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromAsset("Sprites.X.X2GigaAmbient.png");
        var sequence = sheet.AddFrameSquence("Ambient");
        for (int image = 0; image < 9; image++)
            sequence.AddFrame(128, 128, image * 256, 0, 256, 256);
        sheet.ReleaseCurrentTexture();
    }

    private long initializedFrame;
    public byte Subtype
    {
        get; set;
    }
    public SnesObjectSlot NativeSlot
    {
        get; set;
    }
    public X2GigaAmbientControl OriginalControl { get; } = new();
    public override bool InitializeInCurrentUpdate => true;
    public override int ControllerPriority => 1000 + (NativeSlot.Address == 0 ? 0 : (NativeSlot.Address - 0xB48) / 32);
    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X2 Giga Ambient";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        initializedFrame = Engine.FrameCounter;
        CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false;
        Direction = DefaultDirection = Direction.RIGHT;
        OriginalControl.Initialize(Subtype, NativeSlot.ApplyFractions(Origin), Engine.Player?.Origin ?? Origin,
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(), Engine.RNG.NextValue);
        Sync();
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused)
            return;
        if (Engine.FrameCounter != initializedFrame)
            OriginalControl.Step(Engine.Player?.Origin ?? Origin, Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(), unchecked((byte) Engine.FrameCounter));
        Sync();
        if (!OriginalControl.Alive)
            Kill();
    }
    private void Sync()
    {
        Origin = OriginalControl.Origin;
        Velocity = OriginalControl.Velocity;
        Visible = OriginalControl.Visible;
        SetCurrentAnimationByName("Ambient", OriginalControl.Image);
        Animating = false;
        CurrentAnimation.Mirrored = (OriginalControl.Attributes & 64) != 0;
        CurrentAnimation.Flipped = (OriginalControl.Attributes & 128) != 0;
    }
    protected override void OnDeath()
    {
        Engine.ReleaseGigaAmbient(this);
        base.OnDeath();
    }
    protected override void DoPhysics()
    {
    }
}
