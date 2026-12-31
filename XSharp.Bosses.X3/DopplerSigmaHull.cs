using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

public sealed partial class DopplerSigma : IBackgroundScrollSource
{
    public bool ControlsBackground => Kaiser && Alive && !MarkedToRemove;
    public bool BackgroundVisible => false;
    public bool RepeatHorizontally => false;
    public Vector BackgroundCameraPosition => Opening.Action is 0 or 2 or 4 or 6 or 8 && !Opening.Combat
        ? new(128, 0) : new(Battle.BackgroundX, Battle.BackgroundY);
    internal bool HullVisible => ControlsBackground && (Opening.Action >= 10 || Opening.Combat) &&
        (!Closing || PartsVisible);
}

/// <summary>$05:9A6E changes BG2's tilemap. The 32-column page wraps
/// horizontally independently of the body and the three OBJ links.</summary>
public sealed class DopplerSigmaHull : Sprite, IMovieActorState
{
    private EntityReference<DopplerSigma> owner;
    private int repeat;
    public override byte? OriginalObjectPalette => 4;
    protected override bool UsesX3BackgroundPage => true;
    public override byte? OriginalObjectPriority => 1;
    protected override byte? OriginalObjectQueue => null;
    object IMovieActorState.DescribeMovieActor() => new
    {
        plane = "BG2", page = 0x5800, repeat, offset = owner?.Target?.BackgroundCameraPosition
    };

    [Precache]
    internal static void Precache() { }

    internal static void Attach(DopplerSigma body)
    {
        for (int i = 0; i <= 1; i++)
        {
            if (!Engine.Entities.TryCreate<DopplerSigmaHull>(out var reference)) return;
            var hull = reference.Target;
            hull.repeat = i;
            hull.owner = Engine.Entities.GetReferenceTo(body);
            hull.Origin = body.Origin;
            hull.Spawn();
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = DopplerSigma.BackgroundSheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = Visible = Animating = false;
        CanGoOutOfMapBounds = true;
        UpdatePosition();
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
    protected override void OnThink()
    {
        base.OnThink();
        UpdatePosition();
    }

    private void UpdatePosition()
    {
        if (owner?.Target is not { Alive: true, MarkedToRemove: false, Kaiser: true } body)
        {
            Kill();
            return;
        }
        PlaceWithoutCollision(Engine.WorldCameraLeftTop.RoundToFloor() - body.BackgroundCameraPosition + (256 * repeat, 0));
        Visible = body.HullVisible;
    }
}
