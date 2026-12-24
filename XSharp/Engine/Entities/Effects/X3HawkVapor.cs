using XSharp.Engine.Graphics;

namespace XSharp.Engine.Entities.Effects;

// $01:C90D creates 10/0D. $02:F263 only initializes the script.
// $02:F35B advances it before moving and submitting each subsequent image.
public sealed class X3HawkVapor : SpriteEffect
{
    private long initialized;
    private int age;
    public int RiseSpeed { get; set; } = 256;

    [Precache] internal new static void Precache() => Engine.PrecacheX3WeaponEffects();
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.X3WeaponEffects;
        SetAnimationNames("HawkVapor");
        DefaultDirection = Direction.LEFT;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initialized = Engine.FrameCounter;
        age = 0;
        Velocity = (0, XSharp.Math.Fixed.FixedSingle.FromSubpixels(-RiseSpeed));
        Visible = Animating = KillOnOffscreen = CheckCollisionWithSolidSprites = false;
    }

    internal static int Image(int tick) => tick switch
    {
        <= 0 or > 24 => -1,
        < 6 => 0,
        < 11 => 1,
        < 16 => 2,
        < 19 => 3,
        < 22 => 4,
        _ => 5
    };

    protected override void OnThink()
    {
        base.OnThink();
        if (initialized == Engine.FrameCounter) return;
        int image = Image(++age);
        if (image < 0)
        {
            Kill();
            return;
        }
        Origin += Velocity;
        CurrentAnimation.CurrentFrame = image;
        var camera = Engine.Camera;
        if (camera == null) Visible = true;
        else
        {
            var view = Engine.EffectCameraLeftTop;
            int x = Origin.X.Floor() - view.X.Floor(), y = Origin.Y.Floor() - view.Y.Floor();
            Visible = x >= -32 && x < camera.Width.Floor() + 32 && y >= -32 && y < camera.Height.Floor() + 32;
        }
    }

    protected override void DoPhysics() { }
}
