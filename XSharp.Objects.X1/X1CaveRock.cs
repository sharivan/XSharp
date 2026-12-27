using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Enemies.X1;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>$83:BC26. The producer supplies a candidate. The regular
/// actor must still pass its own X, player-distance and ceiling tests.</summary>
public sealed class X1CaveRock : Enemy, ICameraShakeSource, IMovieActorState
{
    public const string Sheet = "X1 Cave Rock";
    private X1HorizontalShakeControl pulse = new();
    private int age, upward;
    private byte airborne;
    public int Phase { get; private set; }
    public int Bounces { get; private set; }
    public Vector CameraShakeOffset => new(0, pulse.Offset);
    public override bool InitializeInCurrentUpdate => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    object IMovieActorState.DescribeMovieActor() => new { Phase, Bounces, age, upward, airborne, CameraShakeOffset };

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheX1ObjectGroup(typeof(X1CaveRock).Assembly, Sheet, "X1Cave.4E.bin");
        Engine.PrecacheEntityAssets<X1CaveFragment>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
    }

    internal static byte Material(Vector point) =>
        (byte)(Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? 0);

    internal static void Replace(Vector point, int mapId) =>
        Engine.World.ForegroundLayout.SetMapLocal(point + Consts.WORLD_OFFSET, Engine.ResolveLevelMap("ForegroundTilemap", mapId));

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override Box GetHitbox() => new(-9, -8, 18, 16);
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        HitResponse = HitResponse.ACCEPT;
        CheckTouchingEntities = CheckCollisionWithSolidSprites = CheckCollisionWithWorld = false;
        KillOnOffscreen = Respawnable = Animating = Visible = false;
        Health = ContactDamage = 1;
        age = upward = Bounces = Phase = 0;
        airborne = 255;
        Velocity = Vector.NULL_VECTOR;
        int x = PixelOrigin.X.Floor();
        if (x is < 1504 or >= 3104 ||
            Engine.Player is { } player && System.Math.Abs(x - player.Origin.X.Floor()) < 24 && (Engine.RNG.NextValue() & 15) < 10)
        {
            Kill();
            return;
        }
        Engine.PlayNativeSound(OriginalGame.X1, 0x20, "Cave rock", GetType().FullName);
        pulse.Begin(20, 3, 1);

        // A custom layout can lack a ceiling. Stop when the next probe
        // would leave the map instead of wrapping indefinitely.
        while (Origin.Y.Floor() >= 9)
        {
            byte ceiling = Material(PixelOrigin - (0, 9));
            if (ceiling >= 0x34)
            {
                if (ceiling == 0x34) Kill();
                else
                {
                    Phase = 2;
                    Visible = InX1Viewport();
                }
                return;
            }
            Origin -= (0, 16);
        }
        Kill();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Phase == 0) return;
        pulse.Advance();
        // Group $4E script zero uses four visits per frame until the
        // self-loop at image nine. Marker one begins on image four.
        if (age < 36) age++;
        SetCurrentAnimationByName("Original", age >> 2);
        Animating = false;
        if (Phase == 2)
        {
            if (age == 16)
            {
                Phase = 4;
                upward = -512;
                Velocity = (0, 2);
            }
        }
        else
        {
            var previous = PixelOrigin;
            upward -= 64;
            Velocity = (0, FixedSingle.FromSubpixels(-upward));
            Origin += Velocity;
            var terrain = X1EnemyTerrain.Resolve(Origin, (ushort)previous.X.Floor(), (ushort)previous.Y.Floor(),
                (short)upward, 64, airborne, false, new(0, 0, 7, 7, 0),
                point => Material(new Vector(point.X, point.Y)));
            airborne = terrain.Airborne;
            Origin = terrain.Origin;
            if ((terrain.Contact & 4) != 0)
            {
                int rebound = unchecked((ushort)-upward) >> 2;
                if (Bounces > 0 && rebound < 256)
                {
                    Replace(PixelOrigin, 0x227);
                    Phase = 0;
                    Kill();
                    return;
                }
                Bounces++;
                upward = rebound;
                Velocity = (0, FixedSingle.FromSubpixels(-upward));
            }
        }

        if (Engine.Player is { Alive: true, MarkedToRemove: false, Dying: false, NoClip: false } player &&
            Hitbox.IsOverlaping(player.Hitbox))
        {
            if (player.PixelOrigin.Y < PixelOrigin.Y || Engine.PlayerArmorEquipment.Helmet?.Game != OriginalGame.X1)
                Hurt(player, ContactDamage);
            Shatter();
            return;
        }
        if (ResolveOriginalWeapons(Engine.Entities.OfType<Weapon>().ToArray(), true) || TouchesCragMan())
        {
            Shatter();
            return;
        }
        if (!AirportMargins.Contains(Engine, Origin)) Kill();
        else Visible = InX1Viewport();
    }

    private bool TouchesCragMan()
    {
        var type = Engine.Content.GetDefaultActorType(OriginalGame.X1, 0x34);
        if (type == null) return false;
        // $83:BF21 examines the first live candidate only.
        foreach (var actor in Engine.Entities)
            if (actor.Alive && !actor.MarkedToRemove && actor.GetType() == type)
                return Hitbox.IsOverlaping(actor.Hitbox);
        return false;
    }

    protected override bool OnBreak() => false;

    private void Shatter()
    {
        Phase = 0;
        X1CaveFragment.Burst(PixelOrigin);
        Kill();
    }
}
