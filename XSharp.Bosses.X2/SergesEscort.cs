using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>Type three $56. The board requests the shield and passes
/// its own address as the shield's position source.</summary>
public sealed class SergesEscort : Enemy, IPlayerSolidContactSource, IMovieActorState
{
    private EntityReference<Serges>? owner;
    private EntityReference<SergesEscort>? platform;
    private Direction contact, wall;
    private Vector fraction;
    [XSharp.Serialization.NamedSnapshotOnly] private bool shieldSubmitted;

    public ushort NativeSlot { get; private set; }
    public int Role { get; private set; }
    public SergesPlatformControl Board { get; private set; } = new();
    public SergesShieldControl Shield { get; private set; } = new();
    public override OriginalGame SoundGame => OriginalGame.X2;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool InitializeInCurrentUpdate => true;
    private static X2HunterAnimation Bank => X2HunterArt.Get(Engine, X2HunterArt.Serges);

    [Precache]
    internal static void Precache() { }

    internal static void RequestPlatform(Serges actor)
    {
        if (Reserve(actor, null) is not { } board) return;
        board.Board.Advance(default, Bank);
        var shield = Reserve(actor, board);
        shield?.Shield.Advance(board.Board, actor.Control, Bank, 0, false);
    }

    private static SergesEscort? Reserve(Serges source, SergesEscort? board)
    {
        if (!Engine.Entities.TryCreate<SergesEscort>(out var reference)) return null;
        var part = reference.Target;
        if (!X2FortressSlots.ReserveActor(Engine, part, out var slot))
        {
            part.Spawn();
            part.Kill();
            return null;
        }
        part.Role = board == null ? 2 : 4;
        part.NativeSlot = slot.Address;
        part.fraction = slot.ApplyFractions(Vector.NULL_VECTOR);
        part.owner = Engine.Entities.GetReferenceTo(source);
        if (board != null) part.platform = Engine.Entities.GetReferenceTo(board);
        part.Spawn();
        return part;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = X2HunterArt.Serges;
        SetAnimationNames(X2HunterArt.Original);
        InitialAnimationName = X2HunterArt.Original;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        CanGoOutOfMapBounds = true;
        Visible = Animating = false;
        CollisionData = CollisionData.NONE;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        InitializeHealth(127);
    }

    protected override void DoPhysics() { }
    protected override bool OnBreak() => false;
    protected override void DropItems() { }
    protected override Box GetHitbox() => Role == 4 ? new(-24, -50, 48, 42) : new(-16, -9, 32, 16);

    public PlayerSolidContact GetPlayerSolidContact(Player player) => new(contact, wall);
    public void AddResolvedSolids(Player player, EntitySet<Sprite> solids)
    {
        if (CollisionData == CollisionData.SOLID && Engine.UpdatePlayerPhysicsBeforeActors) solids.Add(this);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Role == 4 && HitResponse == HitResponse.ACCEPT && attacker is Weapon shot)
        {
            shot.ReflectionSoundGame = SoundGame;
            shot.Reflect();
        }
        damage = 0;
        return false;
    }

    private void Publish(int x, int y, int pose)
    {
        var next = new Vector(x, y) + fraction;
        Velocity = next - Origin;
        PlaceWithoutCollision(next);
        SetCurrentAnimationByName(X2HunterArt.Original, pose);
        Animating = false;
    }

    protected override void OnThink()
    {
        if (owner?.Target is not { Alive: true, MarkedToRemove: false } actor)
        {
            Kill();
            return;
        }
        var body = actor.Control;
        if (Role == 4)
        {
            if (platform?.Target is not { Alive: true, MarkedToRemove: false } board)
            {
                Kill();
                return;
            }
            var step = Shield.Advance(board.Board, body, Bank, unchecked((int)ILogicClockSource.GetTick(this)),
                Engine.Player?.PressedShot == true);
            if (step.Retire)
            {
                Kill();
                return;
            }
            Publish(Shield.X, Shield.Y, Shield.Cursor.Pose);
            Visible = step.Submit;
            if (step.Pulse) actor.PlayCue(0x77);
            // $29:9FE5 scans against the previous +$0E, before the
            // odd-clock submission. The low bit survives an even visit.
            bool scan = step.Scan && shieldSubmitted;
            HitResponse = scan ? HitResponse.ACCEPT : HitResponse.IGNORE;
            if (scan) SnesObjectPoolController.FirstX2PlayerWeapon(this, includeOtherWeapons: true)?.Hit(this);
            if (step.Submit) shieldSubmitted = true;
            return;
        }

        contact = wall = Direction.NONE;
        bool retiring = body.State >= SergesControl.Phase.Retiring;
        CollisionData = body.PlatformLocked || retiring ? CollisionData.NONE : CollisionData.SOLID;
        Board.Advance(new(body.X, body.Y, body.PlatformLocked, body.PlatformTravel, body.PlatformDeploy, retiring)
        {
            Surface = Surface,
            EndContact = CheckPoint,
            Carry = (dx, dy) => Engine.Player.Origin += (dx, dy)
        }, Bank);
        if (Board.State == SergesPlatformControl.Phase.Finished)
        {
            Kill();
            return;
        }
        Publish(Board.X, Board.Y, Board.Cursor.Pose);
        Visible = Board.State == SergesPlatformControl.Phase.Active;
    }

    private bool Surface(int x, int y)
    {
        contact = X2MovingSolid.Probe(Engine.Player, new Vector(x, y), 16, 8, out var push, out wall);
        if (contact != Direction.NONE) Engine.Player.Origin += push;
        return contact == Direction.DOWN;
    }

    private void CheckPoint(int x, int y)
    {
        if (Engine.Player is not { Alive: true, Dying: false } player) return;
        var target = player.MountedVehicle ?? player;
        var end = new Box(x - 5, y - 6, 10, 12);
        if (X2BusterControl.Intersects(end, target.Hitbox)) Hurt(target, 1);
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        dispatch = 0x56, Role, NativeSlot, contact, wall,
        board = Board.State.ToString(), Shield.Remaining, cursor = Role == 4 ? Shield.Cursor : Board.Cursor
    };
}
