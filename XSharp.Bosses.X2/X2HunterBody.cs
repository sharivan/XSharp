using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>The two roaming bodies with a separate type-three room exit.
/// Violen also has a fortress variant and shares its existing actor.</summary>
public abstract class X2HunterBody : Boss
{
    private bool scanning;
    protected abstract string Bank { get; }
    protected abstract int Receiver { get; }
    protected abstract int BodyHealth { get; }
    protected abstract byte ResolveResponse(int row, int column);
    protected abstract bool ApplyDamage(int amount);

    public ushort NativeSlot { get; private set; }
    private bool hasSlot;
    public override OriginalGame SoundGame => OriginalGame.X2;
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    protected override bool DashPelletBonus => false;

    protected bool Reserve()
    {
        if (hasSlot) return true;
        if (!X2FortressSlots.ReserveActor(Engine, this, out var slot)) return false;
        hasSlot = true;
        NativeSlot = slot.Address;
        return true;
    }

    protected static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Bank;
        SetAnimationNames(X2HunterArt.Original);
        InitialAnimationName = X2HunterArt.Original;
    }

    protected override void OnSpawn()
    {
        PaletteName = Bank;
        base.OnSpawn();
        KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    protected override void DoPhysics() { }
    protected override bool OnBreak() => false;
    protected override void OnDying() { }
    protected override void OnDamaged(Sprite attacker, FixedSingle damage) { }
    protected override void OnPlayBossBattleOST() { }
    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;

    protected static Vector Position(int x, int y) => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));

    protected void ShowBody(int x, int y, int horizontal, int upward, bool right, int pose, int flash)
    {
        PlaceWithoutCollision(Position(x, y));
        Velocity = Position(horizontal, -upward);
        Direction = right ? Direction.RIGHT : Direction.LEFT;
        Visible = true;
        SetCurrentAnimationByName(X2HunterArt.Original, pose);
        Animating = false;
        PaletteName = flash > 0 && (ILogicClockSource.GetTick(this) & 2) != 0 ? "flashingPalette" : Bank;
    }

    // $08:B634 aligns to camera + 48. The acceptance test runs before
    // horizontal motion. Only $08:B68A writes the horizontal speed.
    // Grounded visits preserve the vertical speed and $08:B6B4 changes
    // the pose and facing without clearing either speed on arrival.
    protected static PlayerControlFrame AlignForFinalRoom(Player player, ref int walk, ref int speed)
    {
        int dx = player.PixelOrigin.X.Floor() - Engine.Camera.LeftTop.X.Floor() - 48;
        switch (walk)
        {
            case 2:
                walk = 4;
                return new(player.Velocity, default, PlayerState.STAND, true);
            case 4:
                speed = dx < 0 ? 376 : -376;
                player.Direction = speed > 0 ? Direction.RIGHT : Direction.LEFT;
                walk = 6;
                return new(new Vector(FixedSingle.FromSubpixels(speed), player.Velocity.Y), default, PlayerState.WALK);
            case 6 when dx is < -1 or > 1:
                return new(player.Velocity, Position(speed, 0), PlayerState.WALK, AnimationStart: -1);
            case 6:
                player.Direction = Direction.RIGHT;
                walk = 8;
                return new(player.Velocity, default, PlayerState.STAND) { HoldStandingCell = true };
            default:
                return new(player.Velocity, default, PlayerState.STAND, AnimationStart: -1) { HoldStandingCell = true };
        }
    }

    protected bool InView() => WithinCamera(PixelOrigin - Engine.Camera.LeftTop.RoundToFloor());

    internal static bool WithinCamera(Vector relative) =>
        (ushort)(relative.X.Floor() + 32) < 320 && (ushort)(relative.Y.Floor() + 16) < 256;

    protected void DisplayHealth()
    {
        HealthHUD.Visible = true;
        if (BodyHealth <= Health) return;
        InitializeHealth(BodyHealth);
        Engine.PlayNativeSound(SoundGame, 0x15, "Hunter", GetType().FullName, "Common", channelIndex: 0);
    }

    private byte? Response(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true } weapon
            ? ResolveResponse(Receiver, weapon.NativeWeaponIndex)
            : Receiver == 0 ? (byte)0x80 : Receiver == 5 ? (byte)0 : null;

    protected virtual void OnWeaponReflected() { }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!scanning || IgnoreShots || Exploding) return false;
        var response = Response(attacker);
        if (response is not (0 or 0x80)) return base.OnTakeDamage(attacker, ref damage);
        if (attacker is Weapon shot)
        {
            if (response == 0x80)
            {
                shot.ReflectionSoundGame = SoundGame;
                shot.Reflect();
                OnWeaponReflected();
            }
            else NotifyBlockedWeapon(shot);
        }
        damage = 0;
        return false;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && Response(attacker) is byte code ? code == 0x80 ? 0 : code : base.GetWeaponDamage(attacker, damage);

    protected bool ScanWeapons()
    {
        // $08:E2E5 closes the receiver when X has died. $08:D79A
        // stops on the first eligible slot, including a blocked shot.
        if (Engine.Player is not { Alive: true, Dying: false } player || player.Health <= 0) return false;
        HitResponse = HitResponse.ACCEPT;
        scanning = true;
        try { SnesObjectPoolController.FirstX2PlayerWeapon(this, includeOtherWeapons: true)?.Hit(this); }
        finally { scanning = false; }
        if (BodyHealth <= Health) return false;
        bool lethal = ApplyDamage(BodyHealth - Health.Floor());
        Engine.PlayNativeSound(SoundGame, NativeDamageCommand, "Hunter", GetType().FullName, "Common");
        if (lethal) Die();
        return lethal;
    }

    protected void ScanPlayer(Player player, int damage = 3)
    {
        ContactDamage = damage;
        var target = player.MountedVehicle ?? player;
        if (IntersectsHitboxes(target)) Hurt(target, ContactDamage);
    }
}
