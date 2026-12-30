using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Group-23 central chassis art. Damage remains owned by the independent armor receiver.</summary>
internal sealed class PararoidS38CenterVisual : Sprite
{
    protected override byte? OriginalObjectQueue => 4;
    protected override int? ObjectSubmissionIndex => PararoidS38Components.SubmissionIndex(motion?.Subtype);
    internal static EnemyDefinition Data
    {
        get;
    } = new(typeof(PararoidS38CenterVisual),
        new(EnemyMotion.Stationary, Damage: 0), nativeAnimation: true);
    internal EntityReference<PararoidS38Components> Components { get; private set; } = null!;
    private PararoidS38ComponentMotion motion = null!;
    private byte previousPose = 2;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    internal void Initialize(PararoidS38Components components, Vector origin)
    {
        Components = Engine.Entities.GetReferenceTo(components);
        motion = new(0x84, origin.RoundToFloor());
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        DefaultDirection = Direction.LEFT;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false;
        Sync();
        Visible = PararoidS38.RequestsDraw(Origin);
    }

    internal void Advance(Vector origin, Direction facing, byte pose, bool hit)
    {
        motion.Advance(origin, pose, pose != previousPose);
        previousPose = pose;
        Direction = facing;
        string row = hit ? "flashingPalette" : Data.Key;
        if (PaletteName != row)
            PaletteName = row;
        Sync();
        Visible = PararoidS38.RequestsDraw(Origin);
    }

    private void Sync()
    {
        Origin = motion.Origin;
        SetCurrentAnimationByName("Original", motion.Animation.Frame);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Components?.Target is not { Alive: true, MarkedToRemove: false })
            Kill();
    }

    protected override void DoPhysics()
    {
    }
    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }
}
