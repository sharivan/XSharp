using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>$2E/08 has its own appearance cycle. It leaves after one
/// message on the duel path and after two on the reunion path.</summary>
public sealed class X2FinalProjection : Sprite, IMovieActorState
{
    protected override byte? OriginalObjectQueue => 4;
    private enum Phase { Drop, Restart, Watch, Talk, Rise }
    private EntityReference<X2FinalZero>? owner;
    private Phase phase;
    private int y256;
    private int speed;
    private int remaining;
    private int timer;
    private byte mouth;
    private bool second;
    private X2HunterAnimation.Cursor cursor;
    public ushort NativeSlot { get; private set; }
    public override int ControllerPriority => -100 + (NativeSlot == 0 ? 0 : (NativeSlot - 0x1318) / 64);

    [Precache]
    internal static void Precache() => X2HunterArt.PrecacheFinal(Engine);

    internal static void Launch(X2FinalZero body)
    {
        if (!X2FortressSlots.HasProjectileSlot(Engine) || !Engine.Entities.TryCreate<X2FinalProjection>(out var reference, new
            {
                Origin = new Vector(3784, 224)
            })) return;
        var projection = reference.Target;
        if (!X2FortressSlots.ReserveProjectile(Engine, projection, out var slot))
            throw new InvalidOperationException("The checked X2 projection slot became unavailable.");
        projection.NativeSlot = slot.Address;
        projection.owner = Engine.Entities.GetReferenceTo(body);
        projection.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = X2HunterArt.Sigma;
        SetAnimationNames(X2HunterArt.Original);
        InitialAnimationName = X2HunterArt.Original;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        y256 = 224 << 8;
        speed = -0x600;
        remaining = 7;
        phase = Phase.Drop;
        cursor = X2HunterArt.Get(Engine, X2HunterArt.Sigma).Select(0);
        second = false;
        mouth = 0;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnThink()
    {
        if (owner?.Target is not { Alive: true, MarkedToRemove: false } body)
        {
            Kill();
            return;
        }
        var bank = X2HunterArt.Get(Engine, X2HunterArt.Sigma);
        switch (phase)
        {
            case Phase.Drop:
                int previous = y256;
                y256 -= speed;
                if (y256 < 336 << 8) break;
                var contact = X2FlatTerrain.Resolve(3784 << 8, y256, 3784 << 8, previous, speed,
                    0, 0, 22, 32, 0, X2FinalZero.Sample);
                y256 = contact.Y256;
                if (contact.Floor) phase = --remaining < 0 ? Phase.Watch : Phase.Restart;
                break;
            case Phase.Restart:
                y256 = (224 << 8) | (y256 & 255);
                speed -= 0x180;
                phase = Phase.Drop;
                break;
            case Phase.Watch:
            case Phase.Talk:
                if (phase == Phase.Watch && body.Printing) phase = Phase.Talk;
                else if (phase == Phase.Talk && !body.Printing)
                {
                    if (!second && body.Control.Copy)
                    {
                        second = true;
                        phase = Phase.Watch;
                    }
                    else
                    {
                        speed = 0x400;
                        phase = Phase.Rise;
                        timer = 10;
                    }
                    break;
                }
                if (mouth != body.Mouth) cursor = bank.Select(body.Mouth == 2 ? 17 : 0);
                if (!body.Talking) cursor = bank.Advance(cursor);
                mouth = body.Mouth;
                break;
            case Phase.Rise:
                if (--timer >= 0) break;
                speed += 0x40;
                y256 -= speed;
                if ((y256 >> 8) < Engine.Camera.LeftTop.Y - 64)
                {
                    Kill();
                    return;
                }
                break;
        }
        PlaceWithoutCollision(new Vector(3784, FixedSingle.FromSubpixels(y256)));
        Velocity = new Vector(0, FixedSingle.FromSubpixels(-speed));
        SetCurrentAnimationByName(X2HunterArt.Original, cursor.Pose);
        Animating = false;
        Visible = true;
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        dispatch = 0x2E, role = 8, NativeSlot, phase = phase.ToString(), y256, speed, remaining, timer, second, cursor
    };
}
