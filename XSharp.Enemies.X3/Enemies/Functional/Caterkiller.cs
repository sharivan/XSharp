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
public sealed class Caterkiller : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Caterkiller),
        new(EnemyMotion.Crawl, EnemyAttack.Returning, Health: 5, Damage: 2, Speed: 0.75), nativeAnimation: true)
    {
        PlacementParameters = (placement, origin) => new { Origin = origin, WallOnLeft = (placement & 0x80) != 0 }
    };
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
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

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<CaterkillerShot>();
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
        age = stunFrame = savedSpeed = 0;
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
                stunFrame = (stunFrame + 1) & 7;
                break;
        }
        var data = Data.Art.OriginalAnimation;
        if (action != Action.Stunned)
            bodyAnimation.Advance(data.Table & 0xFF0000, data.Read);
        if (tread != Tread.Stopped)
            treadAnimation.Advance(data.Table & 0xFF0000, data.Read);
        SyncFrames();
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
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8) return;
        CaterkillerShot shot = Engine.Entities.Create<CaterkillerShot>();
        shot.Owner = Engine.Entities.GetReferenceTo(this);
        shot.Lower = lower;
        shot.Origin = (Origin.X.Floor(), Origin.Y.Floor());
        shot.Spawn();
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        // Receiver 05 ($06:E5CF). The high-bit reaction and Gravity Well
        // columns are handled separately from the ordinary damage values.
        if (damage > 0 && attacker is INativeWeaponAttack
            { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true, NativeWeaponIndex: var index })
        {
            ReadOnlySpan<byte> row = [3, 5, 30, 9, 18, 4, 5, 9, 0, 15, 9, 5, 0, 15, 2, 9, 9, 15, 15,
                30, 9, 0, 15, 6, 5, 5, 9, 5, 5, 9, 15, 18, 9, 9, 30, 9, 6, 127];
            if (index < row.Length && index != 8)
                return row[index];
        }
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (bodyAnimation != null && action != Action.Stunned && damage > 0 && attacker is INativeWeaponAttack
            { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true, NativeWeaponIndex: 7 or 16 or 24 })
        {
            // $07:A4EB runs for both lethal and nonlethal contacts.
            action = Action.Stunned;
            Health = 32;
            RemainingTicks = 48;
            stunFrame = 0;
            SyncFrames();
        }
    }

    protected override void DropItems()
    {
        // Row 10 at $06:B4C3 selects no item, small health or small ammo.
        int roll = Engine.RNG.NextValue() & 255;
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        if (roll >= 223) Engine.DropSmallAmmoRecover(Origin, Consts.ITEM_DURATION_FRAMES);
        else if (roll >= 190) Engine.DropSmallHealthRecover(Origin, Consts.ITEM_DURATION_FRAMES);
    }
}
