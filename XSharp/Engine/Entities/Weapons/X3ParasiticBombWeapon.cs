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

    private enum Mode { Shot, Wrap, Carry, Cursor, Lock, Waiting, Cooldown, Bee, Pursuit, Armed, Reflected, Approach, Launch, Retiring }
    private Mode mode;
    private enum Contact { None, Link, Impact, Release, Deflect }
    [XSharp.Serialization.NamedSnapshotOnly] private Contact contact;
    [XSharp.Serialization.NamedSnapshotOnly] private readonly List<EntityReference<Enemy>> earlierCaptives = [];
    private BombReaction reaction;
    private EntityReference<Enemy> captive, target;
    private EntityReference<X3ParasiticBombWeapon> launcher, bee;
    private NativeSpriteAnimation animation = new();
    [XSharp.Serialization.NamedSnapshotOnly] private bool searchTurn;
    [XSharp.Serialization.NamedSnapshotOnly] private bool cancelRequested;
    private int ticks, angle;
    private long started;
    public int Cursor { get; set; } = -1;
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }
    public Direction InitialDirection { get; set; }
    public Enemy Captive => captive?.Target;
    public OriginalGame WeaponGame => OriginalGame.X3;
    public byte NativeWeaponIndex => captive is not null && contact != Contact.Link ? (byte)30 :
        Cursor >= 0 || launcher is not null ? (byte)17 : (byte)8;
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
        contact = Contact.None;
        DefaultDirection = Direction.LEFT;
        Layer = PlayerOwner.Layer;
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = AutoAdjustOnTheFloor = false;
        if (Cursor >= 0)
        {
            Damage = 0;
            searchTurn = Cursor == 0;
            cancelRequested = false;
            FollowPoint(CursorOrigin());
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

    // The initializer owns the launch point, including the slot fractions.
    protected override bool RestorePropertyOnSpawn(string name) =>
        name != nameof(Origin) && base.RestorePropertyOnSpawn(name);

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        ShowPose();
    }

    // $04:D00E writes both links while the shot still uses column 8.
    // The last receiver supplies the position on the next weapon visit.
    internal bool TryAttach(Enemy enemy)
    {
        if (mode != Mode.Shot || Damage <= 0 || MarkedToRemove || enemy.IsParasitized ||
            enemy.ParasiticBombReaction == BombReaction.Damage) return false;
        if (captive is not null) earlierCaptives.Add(captive);
        reaction = enemy.ParasiticBombReaction;
        captive = Engine.Entities.GetReferenceTo(enemy);
        enemy.Parasite = Engine.Entities.GetReferenceTo(this);
        contact = Contact.Link;
        return true;
    }

    private void MoveCaptives()
    {
        var point = Origin.RoundToFloor();
        void Follow(Enemy host)
        {
            if (host?.Parasite?.Target == this) host.Origin = point + (host.Origin - host.Origin.RoundToFloor());
        }
        Follow(Captive);
        foreach (var host in earlierCaptives) Follow(host.Target);
    }

    private void ResolveContact()
    {
        switch (contact)
        {
            case Contact.Link:
                // $01:9761 starts column $1E with the small box still in
                // place. Only the end of the wrapping script expands it.
                contact = Contact.None;
                Origin = Captive.Origin.RoundToFloor() + (Origin - Origin.RoundToFloor());
                MoveCaptives();
                Damage = 15;
                Begin(Mode.Wrap, 1);
                Engine.PlayNativeSound(OriginalGame.X3, 0x3B, "Parasitic Bomb", GetType().FullName);
                break;
            case Contact.Impact:
                // $01:9791 leaves a lethal unlinked shot eligible. A linked
                // carrier closes the gate here instead ($01:99EF).
                if (launcher is not null) Engine.EmitX3WeaponImpact(Origin, Layer);
                else if (captive is null) Engine.EmitX3SmallExplosion(Origin, GetType().FullName);
                else Damage = 0;
                contact = Contact.Release;
                // $01:AF38 releases a bee on the next visit.
                ticks = launcher is null ? 0 : 1;
                Visible = false;
                break;
            case Contact.Release:
                // $01:99FA keeps the record for one more dispatch.
                if (++ticks == 2) Kill();
                break;
            case Contact.Deflect:
                // $01:974E only restores travel. Both speeds survive.
                contact = Contact.None;
                break;
        }
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter == started || MarkedToRemove) return;
        if (PlayerOwner is not { Alive: true, Dying: false } ||
            contact != Contact.Release && (Cursor < 0 && !X3WeaponArea.Contains(Origin, Engine.Camera) ||
                captive is not null && Captive is not { Alive: true, MarkedToRemove: false }))
        {
            Kill();
            return;
        }
        if (contact != Contact.None)
        {
            ResolveContact();
            return;
        }
        animation.Advance(0x3F0000, Engine.ReadBomb);
        ShowPose();
        ticks++;
        switch (mode)
        {
            case Mode.Shot:
                Origin += new Vector(Velocity.X, 0);
                break;
            case Mode.Reflected:
                Velocity += (0, FixedSingle.FromSubpixels(32));
                Origin += Velocity;
                break;
            case Mode.Wrap:
                if ((animation.Flags & 128) == 0) break;
                Begin(Mode.Carry, 2);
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
                    MoveCaptives();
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
        if (contact != Contact.None || mode != Mode.Carry || reaction != BombReaction.Roll || MarkedToRemove || Captive == null) return;
        base.DoPhysics();
        MoveCaptives();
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

    private void FollowPoint(Vector point) =>
        Origin = point.RoundToFloor() + (Origin - Origin.RoundToFloor());

    // $01:AD92 passes the right to select a target to the next cursor
    // after four approach visits. The next slot can still run this frame.
    private void PassSearchTurn()
    {
        searchTurn = false;
        foreach (var entity in Engine.Entities)
            if (entity is X3ParasiticBombWeapon { Alive: true, MarkedToRemove: false } next &&
                next.PlayerOwner == PlayerOwner && next.Cursor == ((Cursor + 1) & 3))
            {
                next.searchTurn = true;
                break;
            }
    }

    private void RecoverCursor(int delay)
    {
        target = null;
        bee = null;
        Visible = false;
        mode = Mode.Cooldown;
        ticks = -delay;
    }

    private void UpdateCursor()
    {
        // $01:AF5D records cancellation. An occupied cursor still guides
        // the launched bee until its normal recovery visit.
        if (!PlayerOwner.PressingShot || PlayerOwner.TakingDamage || Engine.SelectedSpecialWeapon?.Id != BaseEngine.ParasiticBombWeaponId ||
            Engine.GetWeaponEnergy(BaseEngine.ParasiticBombWeaponId) == 0)
            cancelRequested = true;
        if (mode == Mode.Retiring)
        {
            Kill();
            return;
        }
        if (cancelRequested && mode is Mode.Cursor or Mode.Cooldown)
        {
            Visible = false;
            mode = Mode.Retiring;
            return;
        }
        if (mode == Mode.Cooldown)
        {
            if (ticks < 0) return;
            Visible = true;
            Begin(Mode.Cursor, 8);
        }
        if (mode == Mode.Cursor)
        {
            if (searchTurn)
            {
                FindTarget();
                if (ValidTarget)
                {
                    Aim(target.Target.Origin);
                    mode = Mode.Approach;
                    ticks = 0;
                }
            }
            FollowPoint(CursorOrigin());
            return;
        }
        if (!ValidTarget)
        {
            if (searchTurn && mode == Mode.Approach) PassSearchTurn();
            RecoverCursor(10);
            return;
        }
        var point = target.Target.Origin.RoundToFloor();
        if (mode == Mode.Approach)
        {
            if (ticks == 4) PassSearchTurn();
            var delta = point - Origin.RoundToFloor();
            if (delta.X.Abs < 5 || delta.Y.Abs < 5)
            {
                FollowPoint(point);
                Begin(Mode.Lock, 10);
                return;
            }
            if ((Engine.FrameCounter & 3) == 0) Aim(point);
            Origin += Velocity;
            return;
        }
        FollowPoint(point);
        if (mode == Mode.Waiting)
        {
            // A miss leaves the link untouched. With no child to report
            // an impact the cursor keeps following, never retrying the debit.
            if (bee is not null && bee.Target is not { Alive: true, MarkedToRemove: false, contact: Contact.None, mode: not Mode.Reflected })
                RecoverCursor(30);
            return;
        }
        // $01:AE0F selects the launch state. Allocation and the energy
        // debit are a separate dispatch at $01:AE1C.
        if (mode == Mode.Lock)
        {
            if (ticks >= 16) mode = Mode.Launch;
            return;
        }
        mode = Mode.Waiting;
        if (Engine.LaunchBombBee(PlayerOwner, this) is { } child)
        {
            bee = Engine.Entities.GetReferenceTo(child);
            if (WeaponSlots is { } slots)
                slots.Pool.WriteRetainedWord(Index, 0x39, child.NativeSlot.Address);
        }
    }

    private void UpdateBee()
    {
        var cursor = launcher?.Target;
        if (mode == Mode.Bee)
        {
            if (ticks == 10)
            {
                mode = Mode.Pursuit;
                if (cursor != null) Aim(cursor.Origin);
                return;
            }
            Velocity -= new Vector(FixedSingle.FromSubpixels(Direction == Direction.RIGHT ? 16 : -16), 0);
        }
        else
        {
            if (mode == Mode.Armed && ticks >= 120)
            {
                Engine.EmitX3SmallExplosion(Origin, GetType().FullName);
                Kill();
                return;
            }
            if (cursor is { Alive: true, MarkedToRemove: false, Visible: true, mode: Mode.Waiting })
            {
                // $01:AED6 checks the incoming point. Movement can first
                // enter the cursor this visit and only arm on the next.
                if (mode != Mode.Armed && X2BusterControl.Intersects(Hitbox, cursor.Hitbox))
                {
                    mode = Mode.Armed;
                    ticks = 0;
                    Damage = 5;
                }
                if ((Engine.FrameCounter & 3) == 0) Aim(cursor.Origin);
                Direction = Velocity.X < 0 ? Direction.LEFT : Direction.RIGHT;
            }
        }
        Origin += Velocity;
    }

    protected override FixedSingle GetBaseDamage() => X3BusterDamageData.Common(8);
    protected override Box GetHitbox() => NativeWeaponIndex switch
    {
        30 when mode == Mode.Carry => new((0, 0), (-16, -16), (16, 16)),
        17 when Cursor >= 0 => new((0, 0), (-8, -8), (8, 8)),
        17 => new((1, -2), (-8, -9), (8, 9)),
        _ => new((0, 0), (-13, -12), (13, 12))
    };
    protected override Box GetCollisionBox() => mode == Mode.Carry && Captive is { } e ? e.Hitbox - e.Origin : GetHitbox();
    public override bool CanHit(Enemy enemy) => Damage > 0 && !MarkedToRemove && !enemy.IsParasitized &&
        X2BusterControl.Intersects(Hitbox, enemy.Hitbox);
    protected override void OnStartTouch(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void OnTouching(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }

    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        if (enemy.Invincible || damage <= 0 || damage < enemy.Health) Damage = 0;
        if (contact != Contact.Link) contact = Contact.Impact;
    }

    public override void Reflect()
    {
        if (Damage <= 0) return;
        Damage = 0;
        PlayReflectionSound();
        if (NativeWeaponIndex == 8)
        {
            contact = Contact.Deflect;
            return;
        }
        if (Captive != null) { Kill(); return; }
        // $01:AF0D starts the deflected child from rest.
        Velocity = Vector.NULL_VECTOR;
        mode = Mode.Reflected;
    }

    protected override void OnDeath()
    {
        void Release(Enemy host)
        {
            if (host?.Parasite?.Target == this) host.ReleaseParasiticBomb();
        }
        foreach (var host in earlierCaptives) Release(host.Target);
        earlierCaptives.Clear();
        Release(Captive);
        captive = null;
        base.OnDeath();
    }
}
