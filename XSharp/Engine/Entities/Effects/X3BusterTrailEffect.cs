using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Non-damaging native effect34. Its independent life can outlast the
/// firing player pose; allocation and one RNG advance happen only on emission.</summary>
public sealed class X3BusterTrailEffect : SpriteEffect
{
    [Precache]
    internal new static void Precache()
    {
        var sheet = Engine.CreateSpriteSheet("X3 Native Buster Trail", true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromAsset("Sprites.X.X3BusterTrail.png");
        var sequence = sheet.AddFrameSquence("Trail");
        for (int image = 0; image < 4; image++)
            sequence.AddFrame(31, 31, image * 64, 0, 64, 64);
        sheet.ReleaseCurrentTexture();
    }
    private X3BusterTrailControl control = new();
    [XSharp.Serialization.NamedSnapshotOnly] private bool zero;
    public override byte? OriginalObjectPriority => zero ? (byte)2 : base.OriginalObjectPriority;
    public override byte? OriginalObjectPalette => zero ? (byte)3 : base.OriginalObjectPalette;

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        // $01:87C9 keeps group $9E. Its four cells read the resident
        // tiles uploaded by the full charge, even after the parent retires.
        if (zero && NativeX3Buster.TryRenderZeroCell(target, animation, 12 + control.Image)) return;
        base.RenderAnimation(target, animation);
    }
    private EntityReference<Sprite> emitter;
    private long initializedFrame;
    private int lastParentX;
    public Sprite Emitter
    {
        get => emitter; set => emitter = Engine.Entities.GetReferenceTo(value);
    }
    public byte Ordinal
    {
        get; set;
    }
    public bool Compound
    {
        get; set;
    }
    // $01:87C7 places both variants behind the shot and in front of X.
    protected override byte? OriginalObjectQueue => Engine.CurrentGame == Content.OriginalGame.X3 ? (byte)2 : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(CameraEventSlotAddress);
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => CameraEventSlotAddress != 0 && Engine.CurrentGame == Content.OriginalGame.X3;
    public override int ControllerPriority => 1000;
    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X3 Native Buster Trail";
    }
    protected override void OnSpawn()
    {
        zero = Emitter is NativeX3Buster { UsesZeroBuster: true };
        initializedFrame = Engine.FrameCounter;
        base.OnSpawn();
        // When the emitter has already retired, use the position, direction
        // and layer captured at emission, just as for a later retirement.
        if (Emitter is { } source)
        {
            Direction = source.Direction;
            Layer = source.Layer;
            lastParentX = source.Origin.X.Floor();
        }
        else
            lastParentX = Origin.X.Floor();
        DefaultDirection = Direction.RIGHT;
        CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Engine.RNG?.NextValue(); // $01:87DD calls $04:BE35 even though its result is unused.
        control.Initialize(Ordinal, Compound, Direction == Direction.RIGHT, Origin);
        control.Step(lastParentX);
        Sync();
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
        // PostSpawn marks actors alive and reapplies init parameters. A source
        // particle retired during initialization must be removed after that phase.
        if (!control.Alive)
            Kill();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initializedFrame)
        {
            if (Emitter is { } source)
                lastParentX = source.Origin.X.Floor();
            control.Step(lastParentX);
        }
        Sync();
        if (!control.Alive)
            Kill();
    }
    private void Sync()
    {
        Origin = control.Origin;
        Velocity = control.Velocity;
        // $01:87C7 selects queue two. The small pool runs after both
        // camera planes, even while the original emitter is gone.
        if (UpdateAfterCamera && Engine.Camera is { } camera)
            Visible = control.Alive && X3WeaponArea.Contains(Origin, Engine.EffectCameraLeftTop, camera.Width.Floor(), camera.Height.Floor(), 32);
        SetCurrentAnimationByName("Trail", control.Image - 12);
        Animating = false;
    }
    protected override void DoPhysics()
    {
    }
}
