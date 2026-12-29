using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>Type three $36, roles two and one in that allocation order.
/// X and direction are copied once. Only Y follows the history buffer.</summary>
public sealed class AgileAfterimage : Sprite, IMovieActorState
{
    private EntityReference<X2HunterEncounter>? owner;
    private bool finished;
    public int Role { get; private set; }
    public ushort NativeSlot { get; private set; }
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal static void Precache() { }

    internal static bool Launch(X2HunterEncounter body, int role)
    {
        if (!Engine.Entities.TryCreate<AgileAfterimage>(out var reference, new
            {
                Origin = body.PixelOrigin, Direction = body.Direction
            })) return false;
        var echo = reference.Target;
        if (!X2FortressSlots.ReserveActor(Engine, echo, out var slot))
        {
            echo.Spawn();
            echo.Kill();
            return false;
        }
        echo.NativeSlot = slot.Address;
        echo.Origin = slot.ApplyFractions(echo.Origin);
        echo.owner = Engine.Entities.GetReferenceTo(body);
        echo.Role = role;
        echo.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = X2HunterArt.Agile;
        SetAnimationNames(X2HunterArt.Original);
        InitialAnimationName = X2HunterArt.Original;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        if (owner?.Target == null) return;
        SetCurrentAnimationByName(X2HunterArt.Original, X2HunterArt.Get(Engine, X2HunterArt.Agile).Select(0).Pose);
        Animating = false;
        Publish();
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void OnThink() => Publish();

    private void Publish()
    {
        if (finished || owner?.Target is not { Alive: true, MarkedToRemove: false } body)
        {
            Kill();
            return;
        }
        // $04:BC0D submits the preceding height on the sentinel visit.
        if (body.Agile.Afterimage(Role) is int height)
            PlaceWithoutCollision(Origin + new Vector(0, height - PixelOrigin.Y));
        else finished = true;
        Visible = true;
    }

    object IMovieActorState.DescribeMovieActor() => new { dispatch = 0x36, Role, NativeSlot, finished };
}
