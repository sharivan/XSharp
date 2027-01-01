using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:A2A3. The body and its moving tread share one engine sprite.</summary>
public sealed partial class Caterkiller : ContentEnemy, IX3WeaponTarget, IX3TaskActor
{
    X3TaskActor IX3TaskActor.Visit => new(0x0B,
        (byte)(action == Action.Descend && exit == Exit.None && tread == Tread.Stopped ? 0 : 255), RemainingTicks);

    public static EnemyDefinition Data { get; } = new(typeof(Caterkiller),
        new(EnemyMotion.Crawl, EnemyAttack.Returning, Health: 5, Damage: 2, Speed: 0.75), nativeAnimation: true)
    {
        PlacementParameters = (placement, origin) => new { Origin = origin, WallOnLeft = (placement & 0x80) != 0 }
    };
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    // $07:A2BD sets the selector during initialization.
    protected override byte? OriginalObjectQueue => Engine?.CurrentGame == OriginalGame.X3
        ? (byte)6 : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => Engine?.CurrentGame == OriginalGame.X3
        ? X3SubmissionOrder(CameraEventSlotAddress) : base.ObjectSubmissionIndex;
    public bool WallOnLeft { get; set; }
    public int RemainingTicks { get; private set; }
    public override int ControllerAge => age;

    private enum Action { Descend, Volley, Dive, Recover, Ascend, Stunned }
    private enum Tread { Stopped, Up, Down }
    private Action action;
    private Tread tread;
    private NativeSpriteAnimation bodyAnimation, treadAnimation;
    private int age, stunFrame;
    private int speed, savedSpeed;
    private enum Exit { None, Defeated, Release, Offscreen }
    private Exit exit;
    private int drillTicks;
    private bool submitted;

    // $04:EE21 keeps a charge only while the owner is in mode 00 or 02.
    internal bool SupportsCharge => exit == Exit.None && drillTicks == 0;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    protected override bool AutomaticallyRetireOffscreen => !Engine.UseOriginalObjectSlots;
    bool IX3WeaponTarget.Submitted => submitted;
    bool IX3WeaponTarget.ActiveForTargeting => submitted && SupportsCharge;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<CaterkillerShot>();
        Engine.CallPrecacheAction<CaterkillerFragment>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames(("Original", 2));
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        AttachLegacyAnimation();
        InitializeBody();
    }

    private bool AttachLegacyAnimation() =>
        X3LegacyAnimation.Attach(this, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    private void InitializeBody()
    {
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Direction = WallOnLeft ? Direction.RIGHT : Direction.LEFT;
        age = stunFrame = savedSpeed = drillTicks = 0;
        exit = Exit.None;
        submitted = false;
        action = Action.Descend;
        RemainingTicks = 32;
        SetSpeed(0xC0);
        var data = Data.Art.OriginalAnimation;
        bodyAnimation = new();
        bodyAnimation.Set(data.Table, 2, data.Read);
        tread = Tread.Stopped;
        treadAnimation = new();
        treadAnimation.Set(data.Table, 1, data.Read);
        SyncFrames();
    }

    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { } // $02:D78E runs only in moving phases.
    protected override Box GetHitbox() => new(-12, -18, 24, 36);
    protected override Box GetCollisionBox() => new(-15, -18, 30, 36);

    private void SetSpeed(int downward)
    {
        speed = downward;
        Velocity = (0, FixedSingle.FromSubpixels(speed));
    }

    protected override void UpdateController()
    {
        if (age == 0 && AttachLegacyAnimation())
            InitializeBody();

        switch (exit)
        {
            case Exit.Offscreen:
                RetireForProximity();
                return;
            case Exit.Defeated:
                // $07:A44E rolls row 0A before requesting debris and the blast.
                Visible = submitted = false;
                X3WeaponDrops.Roll(Engine, Origin, 10);
                CaterkillerFragment.Emit(this);
                Engine.EmitX3SmallExplosion(Origin, GetType().FullName);
                exit = Exit.Release;
                return;
            case Exit.Release:
                Break();
                return;
        }
        if (drillTicks > 0)
        {
            if (X3EnemyDamage.AdvanceDrillStun(this, ref drillTicks, out submitted))
                exit = Exit.Offscreen;
            AdvanceTread();
            SyncFrames();
            return;
        }
        if (SpawnOnCameraColumn && FrameCounter == 0)
        {
            TreadRecord.Emit(this, CameraEventSlotAddress);
            Visible = false;
            return;
        }

        age++;
        switch (action)
        {
            case Action.Descend:
                if (RemainingTicks > 0)
                    RemainingTicks--;
                else
                    Descend();
                break;
            case Action.Volley:
                if (--RemainingTicks == 0)
                    BeginAscent();
                break;
            case Action.Dive:
                if (RemainingTicks > 0)
                    RemainingTicks--;
                else
                    Dive();
                break;
            case Action.Recover:
                if (--RemainingTicks == 0)
                {
                    SetSpeed(savedSpeed);
                    BeginAscent();
                }
                break;
            case Action.Ascend:
                Origin += Velocity;
                if (AtWallEnd(-1))
                {
                    SetSpeed(-speed);
                    SetTread(Tread.Stopped);
                    RemainingTicks = 16;
                    action = Action.Descend;
                }
                break;
            case Action.Stunned:
                if (RemainingTicks == 0)
                    Health = 1;
                else
                    RemainingTicks--;
                break;
        }

        // $07:A31C runs before the animation tick. A qualifying hit starts
        // selector 11 immediately and still allows player contact this tick.
        if (submitted && OwnsWeaponCollisionPass) CheckFirstX3Weapon();
        if (exit != Exit.None || MarkedToRemove) return;
        var data = Data.Art.OriginalAnimation;
        if (action == Action.Stunned)
            stunFrame = (stunFrame + 1) & 7;
        else
            bodyAnimation.Advance(data.Table & 0xFF0000, data.Read);
        AdvanceTread();
        SyncFrames();
        if (submitted) X3EnemyContact.CheckPlayer(this, Hitbox);
        submitted = X3ProjectileSlots.InDrawWindow(Origin);
        if (SpawnOnCameraColumn) Visible = submitted;
        if (Engine.UseOriginalObjectSlots && KillOnOffscreen && !submitted)
        {
            exit = Exit.Offscreen;
            Visible = CheckTouchingEntities = false;
            HitResponse = HitResponse.IGNORE;
        }
    }

    // Helper 27 runs independently of the body's mode 0A timer.
    private void AdvanceTread()
    {
        if (tread == Tread.Stopped) return;
        var data = Data.Art.OriginalAnimation;
        treadAnimation.Advance(data.Table & 0xFF0000, data.Read);
    }

    // $02:DAB8 and $02:DA99 use integer positions and unsigned, half-open comparisons.
    private void Descend()
    {
        Origin += Velocity;
        var player = Engine.Player;
        if (player != null && player.Origin.Y.Floor() - Origin.Y.Floor() is >= -64 and < 64)
        {
            SetTread(Tread.Stopped);
            if (player.Origin.X.Floor() - Origin.X.Floor() is >= -48 and < 48)
            {
                action = Action.Dive;
                savedSpeed = speed;
                SetSpeed(0);
                RemainingTicks = 40;
            }
            else
            {
                action = Action.Volley;
                RemainingTicks = 0x120;
                Fire(player.Origin);
            }
            return;
        }
        SetTread(Tread.Down);
        if (AtWallEnd(1))
            BeginAscent();
    }

    private void Dive()
    {
        if (!AtWallEnd(1))
        {
            SetSpeed(speed + 5);
            Origin += Velocity;
            SetTread(Tread.Down);
            // $07:A3EC compares the native upward-positive word to $FE80.
            if (speed <= 0x180)
                return;
        }
        action = Action.Recover;
        SetTread(Tread.Stopped);
        RemainingTicks = 40;
    }

    private void BeginAscent()
    {
        SetSpeed(-speed);
        SetTread(Tread.Up);
        action = Action.Ascend;
    }

    // $06:BD1B, $07:A489..A4D3. The second probe offsets the whole
    // collider toward the wall by eight pixels and along it by 32.
    private bool AtWallEnd(int sign)
    {
        bool Block(int x, int y) =>
            (Engine.World.ForegroundLayout.GetMapFrom(Origin + (x, y) + Consts.WORLD_OFFSET)?.CollisionData
                ?? CollisionData.NONE).IsSolidBlock();
        int edge = sign * 18;
        if (Block(0, edge) || Block(-15, edge) || Block(15, edge))
            return true;
        int wall = WallOnLeft ? -23 : 23;
        int ahead = sign * 32;
        return !Block(wall, ahead) && !Block(wall, ahead - 12) && !Block(wall, ahead + 12);
    }

    // Helper $27, $02:F938. Stop holds the last tread frame rather than resetting it.
    private void SetTread(Tread next)
    {
        if (next == tread) return;
        tread = next;
        if (tread == Tread.Stopped) return;
        var data = Data.Art.OriginalAnimation;
        treadAnimation.Set(data.Table, tread == Tread.Down ? 1 : 0, data.Read);
    }

    private void SyncFrames()
    {
        // $3F:90C5, selector 11 lies outside the supplied five-selector sidecar.
        ReadOnlySpan<int> stunned = [27, 29, 28, 29];
        CurrentAnimation.CurrentFrame = action == Action.Stunned ? stunned[stunFrame / 2] : bodyAnimation.Frame;
        var belt = Animations["Original1"];
        belt.Visible = true;
        belt.CurrentFrame = treadAnimation.Frame;
        Animating = false;
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        base.RenderAnimation(target, animation);
        Animations["Original1"]?.Render(target);
    }

    protected override void Fire(Vector target)
    {
        SpawnCharge(true);
        SpawnCharge(false);
    }

    private void SpawnCharge(bool lower)
    {
        if (!X3ProjectileSlots.TryCreate(Origin.RoundToFloor(), out CaterkillerShot shot)) return;
        shot.Owner = Engine.Entities.GetReferenceTo(this);
        shot.Lower = lower;
        shot.Spawn();
    }

    public override BombReaction ParasiticBombReaction => BombReaction.Anchor;

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver05(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage) =>
        SupportsCharge && base.OnTakeDamage(attacker, ref damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (damage <= 0) return;
        if (action != Action.Stunned && attacker is INativeWeaponAttack
            { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true, NativeWeaponIndex: 7 or 16 or 24 })
        {
            // Both lethal and surviving branches call $07:A4EB. It rejects
            // re-entry even after the timer reaches zero and HP becomes 1.
            action = Action.Stunned;
            Health = 32;
            RemainingTicks = 48;
            stunFrame = 0;
            SyncFrames();
        }
        else if (Health <= 0)
        {
            // The lethal receiver exits before the body's display
            // check. The tread still has its own small-effect pass.
            if (SpawnOnCameraColumn) Visible = submitted = false;
            exit = Exit.Defeated;
            HitResponse = HitResponse.IGNORE;
            CheckTouchingEntities = false;
        }
        else if (X3EnemyDamage.IsDrill(attacker))
            drillTicks = 17;
    }

    protected override bool OnBreak() => exit != Exit.Defeated && base.OnBreak();

    protected override void OnExplode()
    {
        if (exit != Exit.Release) base.OnExplode();
    }

    protected override void DropItems()
    {
        if (exit != Exit.Release) X3WeaponDrops.Roll(Engine, Origin, 10);
    }
}

public sealed class CaterkillerFragment : X3ShatterPiece, IX3TaskActor
{
    X3TaskActor IX3TaskActor.Visit => new(0x2B, Stage: 0x1F);
    protected override byte? OriginalObjectQueue => 2;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(ShatterSlot);

    [Precache]
    internal static void Precache() { }

    // $07:A466 requests scripts 6, 7, 8 and 10 from assembly 1F.
    internal static void Emit(Caterkiller body) => EmitPieces<CaterkillerFragment>(body, [22, 23, 24, 26]);
}
