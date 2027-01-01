using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>Hostile $0F. Each missile opens its own launch tube, then
/// follows one route until leaving the extended camera rectangle.</summary>
public sealed class X1AnglergeMissile : Enemy, IMovieActorState
{
    private EntityReference<X1Anglerge> owner;
    public X1Anglerge Body
    {
        get => owner?.Target;
        set => owner = Engine.Entities.GetReferenceTo(value);
    }
    public byte Variant { get; set; }
    public byte Route { get; set; }
    public byte Action { get; private set; }
    private byte directionCode, duration;
    private int elapsed, selector, cursor;
    private bool started, destroyed;
    private Box region;
    public override bool InitializeInCurrentUpdate => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    protected override bool UsesX1CommonResistance => true;
    protected override Box GetHitbox() => region;
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;
    object IMovieActorState.DescribeMovieActor() => new
    {
        Variant, Route, Action, directionCode, duration, elapsed, selector, cursor, started, destroyed
    };

    [Precache]
    internal static void Precache() => X1OceanArt.PrepareNative(Engine, X1Anglerge.Sheet, 0x33);

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = MirrorAnimationFromDirection = false;
        SpriteSheetName = X1Anglerge.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = Animating = false;
        Health = 4;
        ContactDamage = 2;
        Action = Route;
        directionCode = (byte) (7 + (Variant & 1));
        selector = Variant & 1;
        elapsed = 0;
        started = destroyed = false;
        region = new Box(-5, selector == 1 ? -15 : -8, 16, 22);
        Velocity = (-3.5, 3.5);
    }

    protected override bool OnBreak()
    {
        destroyed = true;
        return false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;
        if (destroyed)
        {
            Engine.SpawnX1ImpactExplosion(PixelOrigin);
            Kill();
            return;
        }
        if (!started)
            started = true;
        else if (Action < 8)
        {
            cursor = X1AnglergePrograms.Start(Route, Variant);
            Action = 12;
        }
        else if (Action == 8)
            Turn();
        else if (!X1AnglergePrograms.MissileAtFinalPose(selector, elapsed))
        {
            elapsed++;
            if (Action == 12 && Body is not { Alive: true, Phase: 2 })
                destroyed = true;
        }
        else if (Action == 12)
        {
            Action = 8;
            region = (Variant & 1) == 0 ? new(-33, 7, 52, 12) : new(-32, -19, 50, 12);
        }
        else
        {
            region = directionCode switch
            {
                0 => new(-20, -47, 12, 52),
                1 => new(-26, 0, 12, 52),
                2 => new(-42, 11, 44, 12),
                3 => new(-42, -25, 44, 12),
                6 => new(-28, -7, 44, 12),
                _ => region
            };
            if (--duration == 0)
            {
                cursor = (byte) (cursor + 2);
                Action = 8;
            }
            else
                Origin += Velocity;
        }

        SetCurrentAnimationByName("Original", X1AnglergePrograms.Image(selector, elapsed));
        Visible = InX1Viewport();
        Animating = false;
        CheckOriginalWeapons(true);
        if (!destroyed && Engine.Player is { Alive: true, Dying: false, NoClip: false } player &&
            player.Health > 0 && IntersectsHitboxes(player))
            Hurt(player, ContactDamage);
        if (!X1Anglerge.InsideMargins(Origin))
            Kill();
    }

    // $82:9269..9389 changes the sprite pivot as the command turns.
    // Existing subpixel fractions survive these integer adjustments.
    private void Turn()
    {
        byte before = directionCode;
        (duration, directionCode) = X1AnglergePrograms.Turn(cursor);
        Action = 10;
        Velocity = directionCode switch
        {
            0 => new Vector(0, -3.5),
            1 => new Vector(0, 3.5),
            _ => new Vector(-3.5, 0)
        };
        if (directionCode > 3)
        {
            directionCode = before;
            return;
        }
        Origin += (directionCode, before) switch
        {
            (0 or 1, 7) => new Vector(-6, 13),
            (0 or 1, 8) => new Vector(-6, -14),
            (0, 3) => new Vector(-19, -18),
            (0 or 1, 2) or (2, 0) => new Vector(-17, 17),
            (1, 3) => new Vector(-19, -20),
            (2, 1) => new Vector(-22, 22),
            (3, 0 or 1) => new Vector(-14, -21),
            _ => Vector.NULL_VECTOR
        };
        (selector, region) = directionCode switch
        {
            0 => (9, new Box(-20, -18, 12, 24)),
            1 => (11, new Box(-24, -7, 12, 24)),
            2 => (12, new Box(-12, 4, 18, 20)),
            _ => (10, new Box(-15, -26, 18, 20))
        };
        elapsed = 0;
    }
}
