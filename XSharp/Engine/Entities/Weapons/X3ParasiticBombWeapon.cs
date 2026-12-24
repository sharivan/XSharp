using System;
using System.Collections.Generic;
using XSharp.Enemies.Common.Native;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X3)]
public sealed class X3ParasiticBombWeapon : X3SpecialWeapon, INativeWeaponAttack
{
    [Precache] internal new static void Precache() => Engine.PrecacheBombArt();

    private enum Mode { Shot, Wrap, Carry, Cursor, Lock, Waiting, Cooldown, Bee, Pursuit, Armed, Reflected }
    private Mode mode;
    private BombReaction reaction;
    private EntityReference<Enemy> captive, target;
    private EntityReference<X3ParasiticBombWeapon> launcher, bee;
    private NativeSpriteAnimation animation = new();
    private int ticks, angle;
    private long started;
    public int Cursor { get; set; } = -1;
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }
    public Direction InitialDirection { get; set; }
    public Enemy Captive => captive?.Target;
    public OriginalGame WeaponGame => OriginalGame.X3;
    public byte NativeWeaponIndex => Captive != null ? (byte)30 : Cursor >= 0 || launcher is not null ? (byte)17 : (byte)8;
    public override WeaponAttackIdentity AttackIdentity => new(BaseEngine.ParasiticBombWeaponId,
        NativeWeaponIndex == 17 ? "charged" : "normal");
    public override bool InitializeInCurrentUpdate => true;
    internal void SetLauncher(X3ParasiticBombWeapon cursor) => launcher = Engine.Entities.GetReferenceTo(cursor);

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.BombSheet;
        SetAnimationNames("Original");
    }

    private void Begin(Mode next, int selector)
    {
        mode = next;
        ticks = 0;
        animation.Set(0x3F8459, selector, Engine.ReadBomb);
        ShowPose();
    }

    private void ShowPose()
    {
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        started = Engine.FrameCounter;
        DefaultDirection = Direction.LEFT;
        Layer = PlayerOwner.Layer;
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = AutoAdjustOnTheFloor = false;
        if (Cursor >= 0)
        {
            Damage = 0;
            Origin = CursorOrigin();
            Begin(Mode.Cursor, 8);
            PublishWeaponRecord(0xBA5A, null);
            return;
        }
        (Origin, Direction) = PlayerOwner.X3WeaponLaunch(Origin, InitialDirection);
        Velocity = (Direction == Direction.RIGHT ? 3 : -3, 0);
        if (launcher is not null)
        {
            Damage = 0;
            Begin(Mode.Bee, 12);
            PublishWeaponRecord(0xBA5E, null);
            return;
        }
        Begin(Mode.Shot, 0);
        PublishWeaponRecord(0xB925, null);
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        ShowPose();
    }

    // $04:D00E takes the receiver out of its own controller. $02:DE62
    // follows the carrier until that weapon record disappears.
    internal bool TryAttach(Enemy enemy)
    {
        if (mode != Mode.Shot || MarkedToRemove || enemy.ParasiticBombReaction == BombReaction.Damage) return false;
        reaction = enemy.ParasiticBombReaction;
        captive = Engine.Entities.GetReferenceTo(enemy);
        enemy.Parasite = Engine.Entities.GetReferenceTo(this);
        Origin = enemy.Origin.RoundToFloor();
        Damage = 0;
        Begin(Mode.Wrap, 1);
        started = Engine.FrameCounter;
        Engine.PlayNativeSound(OriginalGame.X3, 0x3B, "Parasitic Bomb", GetType().FullName);
        return true;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter == started || MarkedToRemove) return;
        if (PlayerOwner is not { Alive: true, Dying: false } ||
            Cursor < 0 && !X3WeaponArea.Contains(Origin, Engine.Camera) ||
            captive is not null && Captive is not { Alive: true, MarkedToRemove: false })
        {
            Kill();
            return;
        }
        animation.Advance(0x3F0000, Engine.ReadBomb);
        ShowPose();
        ticks++;
        switch (mode)
        {
            case Mode.Shot:
            case Mode.Reflected:
                Origin += new Vector(Velocity.X, 0);
                break;
            case Mode.Wrap:
                if ((animation.Flags & 128) == 0) break;
                Begin(Mode.Carry, 2);
                Damage = 15;
                PublishWeaponRecord(0xB92F, null);
                CheckCollisionWithWorld = reaction == BombReaction.Roll;
                if (!CheckCollisionWithWorld) Velocity = Vector.NULL_VECTOR;
                break;
            case Mode.Carry:
                if (ticks >= (reaction == BombReaction.Seek ? 180 : 240)) { Kill(); return; }
                if (reaction == BombReaction.Seek)
                {
                    if (!ValidTarget && (ticks & 3) == 0) FindTarget();
                    if (!ValidTarget) Velocity = Engine.BombVelocity(++angle, false);
                    else if ((ticks & 3) == 0) Aim(target.Target.Origin);
                    Origin += Velocity;
                    Captive.Origin = Origin.RoundToFloor();
                }
                break;
            default:
                if (Cursor >= 0) UpdateCursor();
                else UpdateBee();
                break;
        }
    }

    public override FixedSingle GetGravity() => FixedSingle.FromSubpixels(32);
    protected override void DoPhysics()
    {
        if (mode != Mode.Carry || reaction != BombReaction.Roll || MarkedToRemove || Captive == null) return;
        base.DoPhysics();
        Captive.Origin = Origin.RoundToFloor();
        if (Velocity.X == 0 || (Direction == Direction.RIGHT ? BlockedRight : BlockedLeft)) Kill();
    }

    private bool ValidTarget => target?.Target is { Alive: true, MarkedToRemove: false, IsParasitized: false, Health: var hp } && hp > 0;

    // $01:9927 and $01:B025 compare the two axes separately in slot order.
    internal static bool Improves(int dx, int dy, int bestX, int bestY) => dx < bestX || dy < bestY;

    private void FindTarget()
    {
        target = null;
        var candidates = new List<Enemy>();
        foreach (var entity in Engine.Entities)
        {
            if (entity is not Enemy { Alive: true, Spawning: false, MarkedToRemove: false } e ||
                e.Health <= 0 || e.WeaponHoldsActor || e is IEnemyProjectile || e.IgnoreShots ||
                (e is IX3WeaponTarget native ? !native.ActiveForTargeting :
                    !e.Visible || !X3WeaponArea.Contains(e.Origin, Engine.Camera, 0)) ||
                Cursor >= 0 && (e.Invincible || Reserved(e)) || e.ResolvePersistentWeaponDamage(this, 1) == 0)
                continue;
            candidates.Add(e);
        }
        static int Order(Enemy e) => X3RideArmorShotControl.SlotOrder(e.CameraEventSlotAddress, e.Index);
        candidates.Sort((a, b) => Order(a).CompareTo(Order(b)));
        int x = int.MaxValue, y = int.MaxValue;
        foreach (var e in candidates)
        {
            int dx = System.Math.Abs(e.Origin.X.Floor() - Origin.X.Floor());
            int dy = System.Math.Abs(e.Origin.Y.Floor() - Origin.Y.Floor());
            if (!Improves(dx, dy, x, y)) continue;
            x = dx;
            y = dy;
            target = Engine.Entities.GetReferenceTo(e);
        }
    }

    private bool Reserved(Enemy e)
    {
        foreach (var entity in Engine.Entities)
            if (entity is X3ParasiticBombWeapon { Cursor: >= 0, Alive: true, MarkedToRemove: false } other &&
                other != this && other.target?.Target == e) return true;
        return false;
    }

    private void Aim(Vector point)
    {
        angle = NativeAim32.SelectX1((ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(),
            (ushort)point.X.Floor(), (ushort)point.Y.Floor());
        Velocity = Engine.BombVelocity(angle, true);
    }

    private Vector CursorOrigin() => PlayerOwner.Origin.RoundToFloor() + new Vector(Cursor < 2 ? -16 : 16, Cursor % 2 == 0 ? -20 : 20);

    private void UpdateCursor()
    {
        if (!PlayerOwner.PressingShot || PlayerOwner.TakingDamage || Engine.SelectedSpecialWeapon?.Id != BaseEngine.ParasiticBombWeaponId ||
            Engine.GetWeaponEnergy(BaseEngine.ParasiticBombWeaponId) == 0)
        {
            Kill();
            return;
        }
        if (mode == Mode.Cooldown)
        {
            if (ticks < 30) return;
            Visible = true;
            Begin(Mode.Cursor, 8);
        }
        if (mode == Mode.Cursor)
        {
            if (!ValidTarget)
            {
                Origin = CursorOrigin();
                if ((ticks & 3) == 0) FindTarget();
                if (!ValidTarget) return;
                Aim(target.Target.Origin);
            }
            var point = target.Target.Origin.RoundToFloor();
            var delta = point - Origin;
            if (delta.X.Abs < 5 || delta.Y.Abs < 5)
            {
                Origin = point;
                Begin(Mode.Lock, 10);
                return;
            }
            if ((Engine.FrameCounter & 3) == 0) Aim(point);
            Origin += Velocity;
            return;
        }
        if (!ValidTarget || mode == Mode.Waiting && bee?.Target is not { Alive: true, MarkedToRemove: false })
        {
            target = null;
            Visible = false;
            mode = Mode.Cooldown;
            ticks = 0;
            return;
        }
        Origin = target.Target.Origin.RoundToFloor();
        if (mode == Mode.Lock && ticks >= 16 && Engine.SpawnBomb(PlayerOwner, -1, this) is { } child)
        {
            bee = Engine.Entities.GetReferenceTo(child);
            mode = Mode.Waiting;
        }
    }

    private void UpdateBee()
    {
        if (mode == Mode.Armed)
        {
            if (ticks >= 120) Kill();
            else Origin += Velocity;
            return;
        }
        if (launcher?.Target is not { Alive: true, MarkedToRemove: false, ValidTarget: true } cursor)
        {
            Kill();
            return;
        }
        if (mode == Mode.Bee)
        {
            Velocity -= new Vector(FixedSingle.FromSubpixels(Direction == Direction.RIGHT ? 16 : -16), 0);
            if (ticks == 9) mode = Mode.Pursuit;
        }
        else if ((Engine.FrameCounter & 3) == 0 || ticks == 10)
        {
            Aim(cursor.Origin);
            if (Velocity.X != 0) Direction = Velocity.X > 0 ? Direction.RIGHT : Direction.LEFT;
        }
        Origin += Velocity;
        if (X2BusterControl.Intersects(Hitbox, cursor.Hitbox))
        {
            mode = Mode.Armed;
            ticks = 0;
            Damage = 5;
        }
    }

    protected override FixedSingle GetBaseDamage() => X3BusterDamageData.Common(8);
    protected override Box GetHitbox() => NativeWeaponIndex switch
    {
        30 => new((0, 0), (-16, -16), (16, 16)),
        17 when Cursor >= 0 => new((0, 0), (-8, -8), (8, 8)),
        17 => new((1, -2), (-8, -9), (8, 9)),
        _ => new((0, 0), (-13, -12), (13, 12))
    };
    protected override Box GetCollisionBox() => Captive is { } e ? e.Hitbox - e.Origin : GetHitbox();
    public override bool CanHit(Enemy enemy) => Damage > 0 && !MarkedToRemove && enemy != Captive &&
        X2BusterControl.Intersects(Hitbox, enemy.Hitbox);
    protected override void OnStartTouch(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void OnTouching(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }

    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        Damage = 0;
        Kill();
    }

    public override void Reflect()
    {
        if (Damage <= 0) return;
        Damage = 0;
        PlayReflectionSound();
        if (Captive != null) { Kill(); return; }
        Velocity = (-Velocity.X, -3);
        mode = Mode.Reflected;
    }

    protected override void OnDeath()
    {
        if (Captive is { } host && host.Parasite?.Target == this)
        {
            host.Parasite = null;
            host.Break();
        }
        captive = null;
        base.OnDeath();
    }
}
