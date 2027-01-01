using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 projectile $0A, $04:F242..F62A. A suspended spark splits on its first terrain impact.</summary>
public sealed class MetaCapsuleShot : ContentEnemy, INativeProjectileContact, IX3TaskActor
{
    X3TaskActor IX3TaskActor.Visit => new(0x0A,
        (byte)(retiring || initializeNextPass ? 255 : motion switch
        {
            Motion.Free => 0,
            Motion.Suspended => 6,
            Motion.AlongFloor or Motion.AlongCeiling => 2,
            _ => 4
        }),
        Remaining, Owner?.Target?.TaskSlot ?? 0, (byte)(motion switch
        {
            Motion.AlongFloor => 4,
            Motion.AlongCeiling => 8,
            Motion.AlongLeftWall => 2,
            Motion.AlongRightWall => 1,
            _ => 0
        }));

    public override EnemyDefinition Definition => MetaCapsule.Data;
    public override bool UsesGenericController => false;
    // $04:F268 sets the selector during initialization.
    protected override byte? OriginalObjectQueue => Engine?.CurrentGame == OriginalGame.X3
        ? (byte)4 : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => Engine?.CurrentGame == OriginalGame.X3
        ? X3SubmissionOrder(CameraEventSlotAddress) : base.ObjectSubmissionIndex;
    public override int ControllerAge => age;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x0A;
    public EntityReference<MetaCapsule> Owner { get; set; }
    public int Remaining { get; private set; }

    private enum Motion { Suspended, Free, AlongFloor, AlongCeiling, AlongLeftWall, AlongRightWall }
    private Motion motion, initialMotion;
    private int age, inheritedTime;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    private bool initializeNextPass, retiring, submitted, splitAttempted;
    protected override bool AutomaticallyRetireOffscreen => false;

    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);

    // $04:F4B3 submits the reflected spark immediately, even behind the scan cursor.
    public override bool InitializeInCurrentUpdate => CameraEventSlotAddress != 0 && initialMotion != Motion.Suspended;

    internal static bool TryAllocate(Vector origin, out MetaCapsuleShot shot)
    {
        if (!X3ProjectileSlots.TryCreate(origin, out shot)) return false;
        shot.initializeNextPass = shot.CameraEventSlotAddress != 0;
        return true;
    }

    [Precache]
    internal static void Precache()
    {
        // Reuses the body's prepared sheet.
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        SpawnFacedToPlayer = false;
        base.OnSpawn();
        CheckCollisionWithWorld = false;
        CheckCollisionWithSolidSprites = false;
        UpsideDown = Owner?.Target?.CeilingMounted == true;
        Health = 3;
        ContactDamage = 2;
        // $04:F2B4 checks player contact but skips the regular weapon pass.
        HitResponse = HitResponse.IGNORE;
        motion = initialMotion;
        // $04:F268 holds the launch point without clearing +1A/+1C.
        // $04:F40F replaces both words when the suspension runs out.
        if (motion == Motion.Suspended && CameraEventSlotAddress != 0 &&
            SnesObjectPoolController.X3EnemyProjectiles(Engine) is { Pool.UsesNativeSlots: true } slots)
            Velocity = new Vector(FixedSingle.FromSubpixels((short)slots.Pool.ReadRetainedWord(Index, 26)),
                FixedSingle.FromSubpixels(-(short)slots.Pool.ReadRetainedWord(Index, 28)));
        splitAttempted = motion != Motion.Suspended;
        age = 0;
        Remaining = motion == Motion.Suspended ? 30 : inheritedTime;
        SetCurrentAnimationByName("Original", 20);
        Animating = false;
        submitted = initialMotion != Motion.Suspended && X3ProjectileSlots.InDrawWindow(Origin);
        if (CameraEventSlotAddress != 0) Visible = submitted;
    }

    protected override void UpdateController()
    {
        // $04:F254 returns without movement, script advance or timer decay.
        if (initializeNextPass)
        {
            initializeNextPass = false;
            // $00:DCB7 clears the previous request. A reflected copy
            // behind the cursor already drew in its parent's sweep.
            Visible = false;
            return;
        }

        if (retiring)
        {
            Kill();
            return;
        }

        age++;
        if (motion == Motion.Suspended)
        {
            // $07:C298 copies the direct page (TDC) into +3E. $04:F40F
            // rejects an inactive or mode-4 owner only during suspension.
            if (Owner?.Target is not { Alive: true, MarkedToRemove: false, Retiring: false })
            {
                Retire();
                return;
            }

            if (--Remaining == 0)
            {
                motion = Motion.Free;
                Remaining = 120;
                Velocity = Aim();
            }
        }
        else if (motion != Motion.Free && !submitted && KillOnOffscreen)
        {
            // $04:F31B marks both states for retirement but returns to
            // $F2B9. The last script tick and blink debit still run.
            Retire();
            if (CameraEventSlotAddress == 0) return;
        }
        else
            Travel();

        // $04:F2B4 tests player contact before F5AE submits this update.
        if (submitted) X3EnemyContact.CheckPlayer(this, Hitbox);
        bool submit = true;
        if (motion != Motion.Suspended)
        {
            // $04:F5AE debits even the launch update. Zero still submits
            // selector 7 before mode 4 takes over on the next dispatch.
            Remaining--;
            if (Remaining < 48)
            {
                int period = Remaining >= 32 ? 2 : Remaining >= 16 ? 4 : 8;
                submit = Remaining % period == 0;
                if (motion != Motion.Free)
                {
                    var speed = FixedSingle.FromSubpixels(Remaining >= 32 ? 256 : Remaining >= 16 ? 170 : 128);
                    // $04:F606 writes both words. Zero takes the positive
                    // native speed, which points up on the vertical axis.
                    Velocity = new Vector(Velocity.X < 0 ? -speed : speed, Velocity.Y > 0 ? speed : -speed);
                }
            }
        }

        int frame = (age / 2 % 4) switch { 1 => 21, 3 => 22, _ => 20 };
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
        // A skipped blink leaves the low bit of the last submission flag set.
        if (submit) submitted = X3ProjectileSlots.InDrawWindow(Origin);
        bool visible = submit && submitted;
        if (Visible != visible) Visible = visible;
        if (Remaining == 0 || KillOnOffscreen && Origin.Y.Floor() - Engine.WorldCameraLeftTop.Y.Floor() < 8)
            Retire();
    }

    protected override void OnDeath()
    {
        if (Alive && CameraEventSlotAddress != 0 && !initializeNextPass &&
            SnesObjectPoolController.X3EnemyProjectiles(Engine) is { Pool.UsesNativeSlots: true } slots &&
            slots.Pool.TryGetOwnedSlot(Index, out _))
        {
            slots.Pool.WriteRetainedWord(Index, 26, unchecked((ushort)(Velocity.X.RawValue >> 8)));
            slots.Pool.WriteRetainedWord(Index, 28, unchecked((ushort)(-Velocity.Y.RawValue >> 8)));
        }
        base.OnDeath();
    }

    private void Retire()
    {
        // $04:F2D3 enters mode 4. $04:F2E2 frees the record one dispatch
        // later. Carry Arm checks for active sparks at $07:B417 in between.
        if (CameraEventSlotAddress == 0)
        {
            Kill();
            return;
        }
        retiring = true;
        ContactDamage = 0;
        CheckTouchingEntities = false;
    }

    private Vector Aim() => X3Aim32.Velocity(X3Aim32.Select(Origin, Engine.Player?.Origin ?? Origin));

    private void Travel()
    {
        var incoming = Velocity;
        var layout = Engine.World.ForegroundLayout;
        var box = GetCollisionBox();
        // $04:F308 and $F393 integrate a single axis. The other speed
        // word can still select the terrain branch or survive a turn.
        var delta = motion switch
        {
            Motion.AlongFloor or Motion.AlongCeiling => new Vector(incoming.X, 0),
            Motion.AlongLeftWall or Motion.AlongRightWall => new Vector(0, incoming.Y),
            _ => incoming
        };
        var terrain = X3ProjectileTerrain.ProbeBothAxes(layout, Origin, delta, box, 4, incoming.Y < 0);
        int flags = terrain.Flags;
        bool wall = (flags & 3) != 0;
        Origin = terrain.Position;
        bool horizontal = (flags & 12) != 0;
        var side = (flags & 2) != 0 ? Motion.AlongLeftWall : Motion.AlongRightWall;
        var surface = (flags & 4) != 0 ? Motion.AlongFloor : Motion.AlongCeiling;

        // The two outside-corner checks compare the raw map material.
        bool SolidAt(int dx, int dy) => (byte)(layout.GetMapFrom(
            PixelOrigin + (dx, dy) + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE) >= 0x33;

        switch (motion)
        {
            case Motion.Free:
                if (wall)
                    Follow(side, incoming.Y > 0 ? 2 : -2);
                else if (horizontal)
                    Follow(surface, incoming.X < 0 ? -2 : 2);
                else
                    return;
                if (!splitAttempted)
                {
                    splitAttempted = true;
                    Split();
                }
                break;
            case Motion.AlongFloor:
            case Motion.AlongCeiling:
                bool floor = motion == Motion.AlongFloor;
                if (wall)
                    Follow(side, floor ? -2 : 2);
                else if (floor ? (flags & 4) == 0 : !SolidAt(8, -14) && !SolidAt(-10, -14))
                    Follow(incoming.X < 0 ? Motion.AlongRightWall : Motion.AlongLeftWall, floor ? 2 : -2);
                break;
            case Motion.AlongLeftWall:
            case Motion.AlongRightWall:
                bool left = motion == Motion.AlongLeftWall;
                int dx = left ? -14 : 14;
                if (horizontal)
                    Follow(surface, left ? 2 : -2);
                else if (!SolidAt(dx, 8) && !SolidAt(dx, -8))
                {
                    motion = Motion.Free;
                    Velocity = new Vector(left ? -2 : 2, -incoming.Y);
                }
                break;
        }
    }

    private void Follow(Motion surface, int speed)
    {
        // $04:F53C resets the other axis on first contact. Once on
        // a surface, $F32D and $F3F4 replace only the new tangent.
        var retained = motion != Motion.Free && CameraEventSlotAddress != 0 ? Velocity : Vector.NULL_VECTOR;
        motion = surface;
        Velocity = surface is Motion.AlongFloor or Motion.AlongCeiling
            ? new Vector(speed, retained.Y) : new Vector(retained.X, speed);
    }

    private void Split()
    {
        if (!TryAllocate(Origin, out var copy))
            return;

        // $00:DC59 visits later records during this tick. Earlier ones still
        // owe their initialization dispatch before they can move.
        copy.initializeNextPass = copy.CameraEventSlotAddress != 0 && copy.CameraEventSlotAddress < CameraEventSlotAddress;
        copy.Owner = Owner;
        copy.initialMotion = motion;
        copy.inheritedTime = Remaining;
        copy.LaunchVelocity = new Vector(-Velocity.X, -Velocity.Y);
        copy.Spawn();
    }

    // Travel performs the only sweep, after the aim delay and before timer decay.
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => new(-7, -7, 16, 16);
    protected override Box GetCollisionBox() => new(-5, -5, 12, 12);
    protected override void DropItems() { }
}
