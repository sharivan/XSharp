using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;

namespace XSharp.Engine.Entities.Enemies.Snowball;

public enum SnowballDebrisType
{
    SMALLEST = 0,
    SMALL = 1,
    MEDIUM = 2,
    BIG = 3
}

public class SnowballDebrisEffect : SpriteEffect, IX1SmallPoolEffect
{
    #region StaticFields
    private static readonly string[] ANIMATION_NAMES = ["SmallestDebris", "SmallDebris", "MediumDebris", "BigDebris"];
    #endregion

    #region Precache
    [Precache]
    new internal static void Precache()
    {
        Engine.CallPrecacheAction<Snowball>();
    }
    #endregion

    private long initializedFrame;
    public int NativeSlot { get; set; }
    public X1TerrainDebrisControl OriginalControl { get; } = new();
    public override bool InitializeInCurrentUpdate => true;

    public SnowballDebrisType DebrisType
    {
        get;
        set
        {
            field = value;

            if (ResourcesCreated)
                SetCurrentAnimationByName(ANIMATION_NAMES[(int)value]);
        }
    } = SnowballDebrisType.SMALL;

    public SnowballDebrisEffect()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        DefaultDirection = Direction.LEFT;

        PaletteName = "snowballPalette";
        SpriteSheetName = "Snowball";

        SetAnimationNames(ANIMATION_NAMES);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        HasGravity = false;
        KillOnOffscreen = false;
        Blinking = false;
        Visible = false; Animating = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        initializedFrame = Engine.FrameCounter;
        OriginalControl.InitializeSnowball((byte)DebrisType, NativeSlot, Origin,
            unchecked((short)(Velocity.X.RawValue >> 8)), unchecked((short)(-Velocity.Y.RawValue >> 8)));
        Visible = false; Animating = false;
        SetCurrentAnimationByName(ANIMATION_NAMES[(int)DebrisType]);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;

        if (Engine.FrameCounter != initializedFrame)
            OriginalControl.Advance(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        Origin = OriginalControl.Origin; Velocity = OriginalControl.Velocity; Visible = OriginalControl.Visible;
        if (!OriginalControl.Alive) Kill();
    }
    protected override void DoPhysics() { }
}
