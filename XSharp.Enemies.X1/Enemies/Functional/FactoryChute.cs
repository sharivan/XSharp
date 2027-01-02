using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

// The type 2 timer and the regular objects it emits have independent lifetimes.
[Entity("logic_factory_chute")]
public sealed class FactoryChute : Entity, IX1CameraEventController
{
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 300 + (CameraEventSlotAddress == 0 ? 0 : (CameraEventSlotAddress - 0x1D08) / 16);
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    [Property] public byte Parameter { get; set; }
    internal int Remaining { get; private set; }

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
        Engine.PrecacheEntityAssets<FactoryChuteBody>();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Remaining = 0;
    }

    internal static bool Outside(Vector origin)
    {
        int x = origin.X.Floor() - Engine.Camera.Left.Floor();
        int y = origin.Y.Floor() - Engine.Camera.Top.Floor();
        return x is < -64 or >= 320 || y is < -64 or >= 288;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Outside(Origin))
        {
            RetireForProximity();
            return;
        }
        if (Remaining == 0)
        {
            Remaining = 1;
            return;
        }
        if (Engine.Player is not { } player ||
            System.Math.Abs(player.Origin.X.Floor() - Origin.X.Floor()) < 40 ||
            System.Math.Abs(player.Origin.Y.Floor() - Origin.Y.Floor()) < 40 ||
            Engine.Entities.OfType<FactoryChuteBody>().Count(b => b.Alive && !b.MarkedToRemove) >= 4 ||
            --Remaining != 0)
            return;

        Remaining = Parameter switch { 0 => 240, 1 => 192, 2 => 184, _ => 143 };
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<FactoryChuteBody>(out var reference)) return;
        var child = reference.Target;
        if (!pool.TryAdmitX1Actor(child, Origin))
            throw new InvalidOperationException("Lost factory chute slot.");
        child.Cargo = (Engine.RNG.NextValue() & 2) != 0;
        child.Spawn();
    }
}

public sealed class FactoryChuteBody : Enemy, IPlayerSolidContactSource
{
    internal const string Sheet = "X1 factory shooter";
    private const string CargoSheet = "X1 factory cargo";
    public override bool OwnsPlayerCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X1;
    protected override byte? OriginalObjectQueue => 6;
    public override byte? OriginalObjectPalette => (byte)(Motion?.Palette ?? 4);
    public override byte? OriginalObjectPriority => 2;
    internal bool Cargo { get; set; }
    internal FactoryChuteMotion Motion { get; private set; } = null!;
    private PlayerSolidContact contact;
    private long birth;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheObjectGroup(typeof(FactoryChuteBody).Assembly, Sheet, "X1Chute.42.bin");
        Engine.PrecacheObjectGroup(typeof(FactoryChuteBody).Assembly, CargoSheet, "X1Chute.45.bin");
        Engine.PrecacheEntityAssets<FactoryChuteShot>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    public override void Spawn()
    {
        SpriteSheetName = PaletteName = Cargo ? CargoSheet : Sheet;
        Motion = new(Origin, Cargo);
        birth = Engine.FrameCounter;
        base.Spawn();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        InitializeHealth(Cargo ? 12 : 8);
        ContactDamage = 3;
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Visible = Animating = false;
        contact = default;
    }

    internal bool UnderPlate(Vector plate, Vector center)
    {
        var delta = (plate.RoundToFloor() + (0, 48)) - (center.RoundToFloor() + Shape.Center);
        return delta.X.Abs <= 30 + Shape.Width / 2 && delta.Y.Abs <= 16 + Shape.Height / 2;
    }

    private bool Pressed(Vector center) => Engine.Entities.OfType<Compressor>().Any(p =>
        p.Alive && !p.MarkedToRemove && p.Motion is { Mode: 6 } && UnderPlate(p.Motion.Origin, center));

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter == birth) return;
        var player = Engine.Player;
        var previous = Origin.RoundToFloor();
        Motion.Advance(player?.Origin.X.Floor() ?? 0,
            cell => (byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(cell.X, cell.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0),
            Pressed);
        Origin = Motion.Origin;
        // $87:9E96 checks $1F96 bit 6 on the first hazard visit.
        // The frozen stage package replaces lava with ordinary solid cells.
        if (Motion.Landed && Motion.Material == (byte)CollisionData.SOLID &&
            Engine.CurrentStageVariant == StageVariant.PenguinDefeated)
        {
            Break();
            return;
        }
        if (Motion.Landed || Motion.Converted)
            Engine.RNG.NextValue();
        if (Motion.Converted)
            Engine.PlayNativeSound(OriginalGame.X1, 0x3E, "Factory press", GetType().FullName);
        Direction = Motion.FacingRight ? Direction.RIGHT : Direction.LEFT;
        if (Motion.Shot) FactoryChuteShot.Emit(Origin, Direction);
        Visible = true;
        SetCurrentAnimationByName("Original", Motion.Frame);
        Animating = false;
        contact = default;
        if (player is { Alive: true, NoClip: false })
        {
            if (Motion.Platform)
                ResolveContact(player, previous);
            else if (!Cargo && !Motion.Compressed && Hitbox.RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor()))
                Hurt(player, ContactDamage);
        }
        if (FactoryChute.Outside(Origin)) Kill();
    }

    private void ResolveContact(Player player, Vector previous)
    {
        int dx = player.Origin.X.Floor() - previous.X.Floor();
        int dy = player.Origin.Y.Floor() - previous.Y.Floor();
        int limit = Shape.Width.Floor() / 2 + 6;
        int top = Shape.Top.Floor() - 13;
        int bottom = Shape.Bottom.Floor() + 15;
        if (System.Math.Abs(dx) > limit || dy < top || dy > bottom) return;

        var move = Origin.RoundToFloor() - previous;
        if (dy <= top + 6)
        {
            player.Origin += move + (0, top - dy);
            contact = new(Direction.DOWN);
        }
        else if (dy >= bottom - 6)
        {
            if (player.Landed && Motion.Phase == 2)
                Hurt(player, ContactDamage);
            else
            {
                player.Origin += (0, bottom - dy + move.Y);
                contact = new(Direction.UP);
            }
        }
        else
        {
            var side = dx < 0 ? Direction.RIGHT : Direction.LEFT;
            player.Origin += ((dx < 0 ? -limit : limit) - dx + move.X, 0);
            contact = new(side, side);
        }
    }

    public PlayerSolidContact GetPlayerSolidContact(Player player) => player.NoClip ? default : contact;

    private Box Shape => Motion?.Compressed == true
        ? Cargo ? new(-20, 13, 40, 12) : new(-21, 6, 42, 12)
        : Cargo ? new(-16, -16, 32, 38) : new(-12, -9, 24, 26);
    protected override Box GetHitbox() => Shape;
    protected override void DoPhysics() { }
}

public sealed class FactoryChuteShot : Enemy, IX1HostileProjectile
{
    public bool FinishMotionBeforeEnemies => true;
    public override bool OwnsPlayerCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X1;
    protected override byte? OriginalObjectQueue => 2;
    public override byte? OriginalObjectPalette => 4;
    public override byte? OriginalObjectPriority => 2;
    private long birth;

    internal static void Emit(Vector origin, Direction direction)
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<FactoryChuteShot>(out var reference)) return;
        var shot = reference.Target;
        if (!pool.TryAdmitX1Actor(shot, origin + (direction == Direction.RIGHT ? 25 : -25, -4)))
            throw new InvalidOperationException("Lost factory shot slot.");
        shot.birth = Engine.FrameCounter;
        shot.Spawn();
        shot.Direction = direction;
        Engine.PlayNativeSound(OriginalGame.X1, 0x55, "Factory cannon", typeof(FactoryChuteShot).FullName);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = FactoryChuteBody.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        InitializeHealth(2);
        ContactDamage = 2;
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Visible = Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (birth == Engine.FrameCounter) return;
        if (Visible) Origin += (Direction == Direction.RIGHT ? 4 : -4, 0);
        Visible = true;
        SetCurrentAnimationByName("Original", 18);
        Animating = false;
        if (Engine.Player is { Alive: true, NoClip: false } player &&
            Hitbox.RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor()))
        {
            var before = player.Health;
            Hurt(player, ContactDamage);
            if (player.Health != before) Kill();
        }
        if (FactoryChute.Outside(Origin)) Kill();
    }

    protected override Box GetHitbox() => new(-10, -5, 20, 8);
    protected override void DoPhysics() { }
}
