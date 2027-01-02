using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X1)]
public sealed class X1HomingTorpedoWeapon : X1SpecialWeapon
{
    [Precache] internal new static void Precache() => Engine.PrecacheHomingTorpedo();
    private X1HomingTorpedoControl control;
    private EntityReference<Enemy> target;
    private bool impact;
    private Vector contact;
    public override byte NativeWeaponIndex => Charged ? (byte)16 : (byte)7;
    protected override string Sheet => BaseEngine.HomingTorpedoSheet;
    protected override string Family => BaseEngine.HomingTorpedoWeaponId;

    protected override void Begin()
    {
        // $83:8F58/$83:9A10 clear +$11 bit 6. The selector already encodes the heading.
        MirrorAnimationFromDirection = false;
        control.Begin(Engine.HomingTorpedoProgram, Origin, Direction == Direction.RIGHT, Charged, unchecked((sbyte)Subtype));
        impact = false;
        Acquire();
        if (Charged && Subtype == 0)
        {
            // $83:9B56 stops on the first failed allocation. Never undo
            // existing missiles or charge the player again for a child.
            foreach (sbyte spread in X1HomingTorpedoControl.Spread)
                if (!Engine.SpawnX1Projectile<X1HomingTorpedoWeapon>(PlayerOwner, Family,
                    Origin.RoundToFloor(), Direction, true, unchecked((byte)spread))) break;
        }
        Fly();
    }

    private static bool Tracked(Enemy actor) =>
        actor is { Alive: true, MarkedToRemove: false, IgnoreShots: false } && actor.Health > 0;

    private void Acquire()
    {
        Enemy nearest = null;
        int distance = ushort.MaxValue, order = int.MaxValue;
        foreach (var entity in Engine.Entities)
        {
            if (entity is not Enemy actor || !Tracked(actor) || actor.Spawning || !actor.Visible ||
                // $83:9067 rejects row zero only during acquisition. $83:90AF
                // keeps an established lock when the active receiver changes.
                actor.X1WeaponResponseRow is 0 || actor is IEnemyProjectile ||
                !Engine.X1WeaponView.Contains(actor.Origin)) continue;
            int slot = actor.CameraEventSlotAddress;
            if (slot == 0) slot = 0x10000 + actor.Index;
            else if (slot is < 0x0E68 or >= 0x1228) continue;
            int dx = unchecked((short)(actor.Origin.X.Floor() - control.Origin.X.Floor()));
            int dy = unchecked((short)(actor.Origin.Y.Floor() - control.Origin.Y.Floor()));
            int candidate = X1Targeting.Distance(dx, dy);
            if (candidate > distance || candidate == distance && slot >= order) continue;
            (nearest, distance, order) = (actor, candidate, slot);
        }
        target = nearest == null ? null : Engine.Entities.GetReferenceTo(nearest);
    }

    private void Fly()
    {
        bool locked = target is not null;
        if (control.Steering)
        {
            // $83:90AF only rechecks activity, HP and the scan block.
            // It clears the stale lock and waits until the next search.
            if (!locked) Acquire();
            else if (!Tracked(target.Target)) target = null;
        }
        control.Step(Engine.HomingTorpedoProgram, Engine.X1WeaponView, locked, target?.Target?.Origin);
        if (control.Trail) X1TorpedoExhaust.Emit(control.TrailOrigin, Layer);
        if (!control.Alive) Kill();
    }

    protected override void Advance()
    {
        if (!impact)
        {
            Fly();
            return;
        }
        if (Charged)
        {
            Engine.PlayNativeSound(OriginalGame.X1, 0x23, Family, "Torpedo impact");
            Engine.SpawnX1ImpactExplosion(contact);
        }
        else X1LemonImpact.Emit(contact, (ushort)NativeSlot.Address);
        Kill();
    }

    protected override void Present() =>
        Present(control.Origin, control.Velocity, control.Alive, control.Alive && !impact, control.Image);

    protected override Box GetHitbox() => new((0,0), (-7,-7), (7,7));

    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        Impact(IsLethalResponse(enemy, damage));
    }

    public override void Reflect() => Impact(false);

    private void Impact(bool lethal)
    {
        contact = Origin.RoundToFloor();
        impact = true;
        if (!lethal) Damage = 0;
    }
}
