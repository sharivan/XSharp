using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Bosses.X3.DopplerSigma;

namespace XSharp.Bosses.X3;

/// <summary>$04:E3B3, ID $2C. The shield is one persistent projectile.
/// The two kinds of flame redirect independently, and the two Kaiser
/// attacks share the same projectile records as the window worker.</summary>
public sealed class DopplerSigmaShot : Enemy, INativeProjectileContact, IMovieActorState
{
    private EntityReference<DopplerSigma> owner;
    private NativeSpriteAnimation pose = new();
    private int index, step, selector, box, path, delay, angle, timer;
    private Vector anchor;
    private bool startup, split, retiring;
    private int drillTicks;
    public int Kind { get; private set; }
    public DopplerSigma Body => owner?.Target;
    public bool Thrown => Kind == 0 && step == 2;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x2C;
    public byte? ShieldResponse => null;
    public bool ExcludeFromShieldScan => false;
    public override OriginalGame SoundGame => OriginalGame.X3;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -100 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    public override bool OwnsPlayerCollisionPass => true;
    public bool DefersPlayerRecoil => Kind is 6 or 8;
    public bool UsesPreTerrainContact(Player player) => DefersPlayerRecoil && Engine.UpdatePlayerPhysicsBeforeActors &&
        player is { NoClip: false, Static: false, Freezed: false, MountedVehicle: null };
    public override bool OwnsWeaponCollisionPass => true;
    public override byte? OriginalObjectPriority => Kind >= 6 ? (byte)3 : (byte)2;
    public override byte? OriginalObjectPalette => Kind < 6 ? (byte)5 : (byte)4;
    protected override byte? OriginalObjectQueue => (byte)selector;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(CameraEventSlotAddress);
    protected override bool AutomaticallyRetireOffscreen => false;
    object IMovieActorState.DescribeMovieActor() => new
    {
        dispatch = NativeProjectileId, subtype = Kind, step, retiring, drillTicks, selector, index, box, path, delay, angle, timer,
        pose.Frame, pose.Flags, pose.Remaining, parent = Body?.RecordAddress
    };

    [Precache]
    internal static void Precache() { }

    internal static bool TryFire(DopplerSigma body, int kind, int index = 0)
    {
        // $05:9F29 runs after the movement step, before the actor publishes its new position.
        var point = kind >= 6 ? body.Battle.Origin.RoundToFloor() : body.PixelOrigin;
        if (!X3BossProjectiles.TryCreate(point, out DopplerSigmaShot shot)) return false;
        shot.owner = Engine.Entities.GetReferenceTo(body);
        shot.Kind = kind;
        shot.index = index;
        shot.Layer = body.Layer;
        shot.SpriteSheetName = shot.PaletteName = kind >= 6 ? KaiserSheet : ShieldSheet;
        shot.Spawn();
        return true;
    }

    internal static void TryWindow(DopplerSigma body) => DopplerSigmaWindow.Attach(body);

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = ShieldSheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = Animating = Visible = false;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CanGoOutOfMapBounds = true;
        HitResponse = Kind is 2 or 4 ? HitResponse.IGNORE : HitResponse.ACCEPT;
        startup = true;
        retiring = false;
        step = path = drillTicks = 0;
        Direction = Kind < 6 && Body?.Battle.Right == true ? Direction.RIGHT : Direction.LEFT;
        // Neither $05:9F29 nor the missile initializer writes +$12.
        selector = Kind >= 6 && CameraEventSlotAddress != 0
            ? SnesObjectPoolController.X3EnemyProjectiles(Engine).Pool.ReadRetainedByte(Index, 0x12) : 4;
        box = Kind switch { 0 => 0xF0DF, 2 => 0xF0E3, 4 => index == 1 ? 0xF0F7 : 0xF101, _ => 0xF115 };
        ContactDamage = Kind switch { 4 => 1, 8 => 14, _ => 8 };
        InitializeHealth(Kind is 0 or 2 ? 8 : Kind == 8 ? 14 : 1);
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override Box GetCollisionBox() => GetHitbox();
    protected override Box GetHitbox()
    {
        if (box == 0) return Box.EMPTY_BOX;
        int x = ShotByte(box + 2), y = ShotByte(box + 3);
        return new((Signed(box), Signed(box + 1)), (-x, -y), (x, y));
    }

    private static int Signed(int address) => unchecked((sbyte)ShotByte(address));
    private static int Word(int address) => unchecked((short)(ShotByte(address) | ShotByte(address + 1) << 8));
    private static int Low(int baseWord, int low) => (baseWord & ~255) | (low & 255);

    private void Select(int program)
    {
        pose.Set(Kind >= 6 ? DopplerSigmaOpening.KaiserScripts : DopplerSigmaOpening.CapScripts, program, Read);
        SetCurrentAnimationByName("Original", pose.Frame);
        Animating = false;
    }

    private void Start()
    {
        switch (Kind)
        {
            case 0:
                Select(15);
                // The initial shield visit consumes the first count while
                // hidden. The fifth visit already submits image 42.
                pose.Advance(0x3F0000, Read);
                break;
            case 2:
                PlaceWithoutCollision(Origin + (Direction == Direction.RIGHT ? 36 : -36, -8));
                Select(10);
                break;
            case 4:
                if (split)
                {
                    Direction = index > 0 ? Direction.RIGHT : Direction.LEFT;
                    Velocity = (index, 0);
                    Select(12);
                    step = 4;
                    break;
                }
                int address = (index - 1) * 2 + (Direction == Direction.RIGHT ? 6 : 0);
                PlaceWithoutCollision(Origin + (Word(0xF12B + address), Word(0xF137 + address)));
                if (index == 3) Direction = Direction == Direction.RIGHT ? Direction.LEFT : Direction.RIGHT;
                Select(index == 1 ? 11 : 12);
                break;
            case 6:
                Offset(0xF143);
                Velocity = ((index & 2) == 0 ? -2 : 2, 0);
                delay = 1;
                Select(17);
                break;
            case 8:
                Offset(0xF14B);
                angle = ShotByte(0xF153 + index);
                Velocity = BlastHornetControl.VelocityFor(angle);
                delay = 2;
                timer = 60;
                Select(18);
                break;
        }

        void Offset(int table)
        {
            int a = table + index * 2;
            // Only the integer low bytes change. Fractions stay in the physical slot.
            int x = Origin.X.Floor(), y = Origin.Y.Floor();
            PlaceWithoutCollision(Origin + (Low(x, x + Signed(a)) - x, Low(y, y + Signed(a + 1)) - y));
        }
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Body is not { Alive: true, MarkedToRemove: false } body || retiring ||
            body.Kaiser != (Kind >= 6) || Engine.Player is not { Alive: true, Dying: false } player)
        {
            Kill();
            return;
        }
        if (drillTicks > 0)
        {
            drillTicks = X3DrillStun.Advance(drillTicks);
            Visible = X3WeaponArea.Contains(Origin, Engine.Camera);
            return;
        }
        if (body.Closing)
        {
            if (Kind >= 6)
            {
                // $1F54 = 4 bypasses the display refresh. Only the burst is submitted.
                Visible = false;
                Impact();
            }
            else Kill();
            return;
        }
        if (startup)
        {
            startup = false;
            Start();
            return;
        }
        // $04:E90C and $04:E96B aim before the player terrain pass.
        // $04:CB31 uses the same uncorrected origin for the contact.
        var target = UsesPreTerrainContact(player) ? player.RequestedPhysicsOrigin : player.Origin;
        switch (Kind)
        {
            case 0: Shield(body); break;
            case 2: Ground(); break;
            case 4: Air(); break;
            default: Seek(target); break;
        }
        if (MarkedToRemove) return;
        var relative = Origin - Engine.WorldCameraLeftTop;
        Visible = relative.X >= -32 && relative.X < 288 && relative.Y >= -32 && relative.Y < 256;
        if (Kind == 6 && !Visible)
        {
            retiring = true; // $04:E8E1 skips the impact.
            return;
        }
        if (Kind >= 6 && body.WindowActor?.Contains(Origin) == true)
        {
            Impact();
            return;
        }
        if (Kind is 0 or 6 or 8) CheckFirstX3Weapon();
        // A lethal weapon hit bypasses the player and animation work.
        // A floor impact still runs both while the missile has HP.
        if (MarkedToRemove || Kind >= 6 && Health == 0) return;
        var victim = player.MountedVehicle ?? player;
        if (X3BusterControl.Intersects(Hitbox, victim.Hitbox + (target - player.Origin)))
        {
            var before = victim.Health;
            Hurt(victim, ContactDamage);
            if (Kind >= 6 && victim.Health < before)
            {
                Impact();
                return;
            }
        }
        // $04:E94C advances the steering script before the display pass.
        if (Kind == 8) pose.Advance(0x3F0000, Read);
        SetCurrentAnimationByName("Original", pose.Frame);
        Animating = false;
        if (Kind == 8) CurrentAnimation.Flipped = (angle & 30) is >= 10 and <= 22;
        else pose.Advance(0x3F0000, Read);
    }

    private void Shield(DopplerSigma body)
    {
        if (step == 2)
        {
            int x = ShotByte((path == 0 ? 0xF19B : 0xF205) + index);
            if (x != 0)
            {
                int y = ShotByte((path == 0 ? 0xF1D0 : 0xF276) + index++);
                Offset(anchor, x, y);
                return;
            }
            body.Battle.ShieldActive = false;
            step = index = 0;
            Select(15 + path);
        }
        Direction = body.Direction;
        anchor = body.PixelOrigin;
        int part = (body.Opening.Combat ? body.Battle.Flags : body.Opening.Flags) & 63;
        // $04:E663 changes +$12 as well as the attachment point.
        // Both records stay on OBJ2. The shield crosses the body queue
        // (6) when the arm extends and again when the arm withdraws.
        int queue = ShotByte(0xF187 + part);
        if (queue != selector)
        {
            selector = queue;
            RefreshObjectOrder();
        }
        Offset(anchor, ShotByte(0xF15F + 2 * part), ShotByte(0xF160 + 2 * part));
        if (body.Battle.Action != 6 || (body.Battle.Flags & 64) == 0) return;
        step = 2;
        if (body.Health < 8) path = 1;
        body.Battle.ShieldActive = true;
        Select(17 + path);

        void Offset(Vector point, int dx, int dy)
        {
            int x = point.X.Floor(), y = point.Y.Floor();
            PlaceWithoutCollision((Low(x, x + (Direction == Direction.RIGHT ? -dx : dx)), Low(y, y + dy)));
        }
    }

    private int Sweep()
    {
        var hit = X3ProjectileTerrain.ProbeBothAxes(Engine.World.ForegroundLayout, Origin, Velocity, GetCollisionBox(), 4);
        PlaceWithoutCollision(hit.Position);
        return hit.Flags;
    }

    private bool Wall(int flags)
    {
        if ((flags & 3) == 0) return false;
        PlaceWithoutCollision((Low(Origin.X.Floor(), ShotByte((flags & 2) == 0 ? 0xF2E8 : 0xF2E7)), Origin.Y));
        return true;
    }

    private void Ground()
    {
        switch (step)
        {
            case 0:
                Velocity = (Direction == Direction.RIGHT ? 4 : -4, 0);
                anchor = Origin;
                step = 2;
                break;
            case 2:
                if (Wall(Sweep()))
                {
                    Velocity = (0, -4);
                    step = 6;
                    box = 0xF0ED;
                    Select(14);
                }
                else if (index is not (0 or 3) && System.Math.Abs((int)(Origin.X - anchor.X)) >= 16)
                {
                    step = 4;
                    anchor = Origin;
                    Velocity = (Velocity.X, FixedSingle.FromSubpixels(-Word(0xF11F + 2 * index)));
                }
                break;
            case 4:
                PlaceWithoutCollision(Origin + Velocity);
                if (System.Math.Abs((int)(Origin.Y - anchor.Y)) >= 24)
                {
                    step = 2;
                    index = 0;
                    Velocity = (Velocity.X, 0);
                }
                break;
            default: Rise(); break;
        }
    }

    private void Air()
    {
        switch (step)
        {
            case 0:
                Velocity = (index == 1 ? 0 : Direction == Direction.RIGHT ? 4 : -4, 4);
                step = 2;
                break;
            case 2:
                int flags = Sweep();
                if (Wall(flags)) { step = 8; return; }
                if ((flags & 4) == 0) return;
                if (index != 1)
                {
                    Velocity = (Velocity.X, 0);
                    step = 4;
                }
                else
                {
                    Split(4);
                    Split(-4);
                    Kill();
                }
                break;
            case 4:
                box = 0xF10B;
                PlaceWithoutCollision((Origin.X, Low(Origin.Y.Floor(), ShotByte(0xF2E9))));
                step = 6;
                Select(13);
                break;
            case 6:
                if (Wall(Sweep())) step = 8;
                break;
            case 8:
                Velocity = (0, -4);
                box = 0xF0ED;
                step = 10;
                Select(14);
                break;
            default: Rise(); break;
        }
    }

    private void Split(int dx)
    {
        if (!X3BossProjectiles.TryCreate(PixelOrigin, out DopplerSigmaShot child)) return;
        child.owner = owner;
        child.Kind = 4;
        child.split = true;
        child.index = dx;
        child.Layer = Layer;
        child.SpriteSheetName = child.PaletteName = ShieldSheet;
        child.Spawn();
    }

    private void Rise()
    {
        PlaceWithoutCollision(Origin + Velocity);
        if (Origin.Y < Engine.Camera.Top - 32) Kill();
    }

    // $04:E8CD / $04:E929 / $04:E9A0 leave the projectile in state four.
    // The next dispatcher visit releases it, even if no small slot was free.
    private void Impact()
    {
        retiring = true;
        Engine.EmitX3SmallExplosion(PixelOrigin, GetType().FullName);
    }

    private void Seek(Vector target)
    {
        if (Kind == 6)
        {
            if (delay > 0)
            {
                if (Sweep() != 0)
                {
                    delay = 0;
                    Velocity = BlastHornetControl.VelocityFor(BlastHornetControl.Aim(Origin, target));
                }
            }
            else PlaceWithoutCollision(Origin + Velocity);
            return;
        }
        if (step != 0)
        {
            Velocity = BlastHornetControl.VelocityFor(angle) * 2;
            if (Sweep() != 0) Impact();
            return;
        }
        PlaceWithoutCollision(Origin + Velocity);
        if (--timer < 0)
        {
            step = 2;
            return;
        }
        if (--delay != 0) return;
        delay = 2;
        int goal = BlastHornetControl.Aim(Origin, target);
        if (goal == angle)
        {
            Velocity = BlastHornetControl.VelocityFor(angle) * 2;
            timer = 0;
        }
        else
        {
            // $02:E11F increments on an exact half turn.
            angle = (angle + (((goal - angle) & 31) <= 16 ? 1 : -1)) & 31;
            Velocity = BlastHornetControl.VelocityFor(angle);
        }
        Direction = (angle & 30) is > 0 and < 16 ? Direction.RIGHT : Direction.LEFT;
        Select(ShotByte(0xF157 + ((angle & 15) >> 1)));
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        Kind >= 6 && damage > 0 && NeonTiger.Column(attacker) is byte column
            ? MissileDamage(column) : base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (Kind >= 6 && Health > 0 && damage > 0 && X3DrillStun.Applies(attacker))
            drillTicks = X3DrillStun.InitialTicks;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Kind >= 6 && (drillTicks > 0 || NeonTiger.Column(attacker) is byte column && MissileDamage(column) == 0))
            return false;
        if (Kind != 0) return base.OnTakeDamage(attacker, ref damage);
        if (attacker is Weapon weapon)
        {
            if (NeonTiger.Column(attacker) is 8 or 12 or 21 or 30) NotifyBlockedWeapon(weapon);
            else
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
        }
        damage = 0;
        return false;
    }

    protected override bool OnBreak()
    {
        if (Kind >= 6) Impact();
        else Kill();
        return false;
    }
}
