using System;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X2)]
public sealed class X2MagnetMineWeapon : X2ScriptedWeapon
{
    [Precache] internal new static void Precache() => Engine.PrecacheMagnetMine();
    private X2MagnetMineControl control;
    public override byte NativeWeaponIndex => Charged ? (byte)22 : (byte)13;
    protected override string Sheet => BaseEngine.MagnetMineSheet;
    protected override string Family => BaseEngine.MagnetMineWeaponId;
    internal override bool OwnsFireRequest => !control.Released;
    internal override void OnMineChain() => control.Contact(X2WeaponResponse.MineChain);
    protected override FixedSingle GetBaseDamage() => 1;
    protected override Box GetHitbox() => control.Hitbox;

    protected override void Begin() =>
        control.Begin(Engine.MagnetMineArt, LaunchOrigin(Direction), Direction == Direction.RIGHT, Charged, CameraX, CameraY);

    protected override void Step()
    {
        var input = PlayerOwner.InputLocked ? Keys.NONE : PlayerOwner.Keys;
        control.Step(Engine.MagnetMineArt, CameraX, CameraY, Engine.FrameCounter,
            (input & Keys.UP) != 0, (input & Keys.DOWN) != 0, OverlapsPeer, Material, AttractProjectiles);
        if (!control.Alive)
        {
            Kill();
            return;
        }
        if (control.Cue != 0) Cue(control.Cue);
        if (control.Absorbed) Engine.CreditMagnetMineAbsorption();
        if (control.Chain)
            foreach (var peer in Engine.ActivePlayerWeapons(PlayerOwner))
                if (peer != this && peer is X2SpecialWeapon other && peer.Alive &&
                    X2MagnetMineControl.Overlaps(Hitbox, peer.Hitbox)) other.OnMineChain();
    }

    private bool OverlapsPeer(Vector at)
    {
        var bounds = at + control.Hitbox;
        foreach (var peer in Engine.ActivePlayerWeapons(PlayerOwner))
            if (peer != this && peer is X2SpecialWeapon && peer.Alive &&
                X2MagnetMineControl.Overlaps(bounds, peer.Hitbox)) return true;
        return false;
    }

    internal bool AttractProjectiles(bool canAbsorb)
    {
        // $08:E67A moves all eligible slots before $08:D81F can stop
        // on a single overlap. Keep slot order, including zero responses.
        Span<int> slots = stackalloc int[8];
        int count = 0;
        foreach (var entity in Engine.Entities)
        {
            if (entity is not Enemy { Alive: true, MarkedToRemove: false } enemy ||
                entity is not INativeProjectileContact { ProjectileGame: OriginalGame.X2, ExcludeFromShieldScan: false })
                continue;
            int at = count;
            while (at > 0 && Engine.Entities[slots[at - 1]].ControllerPriority > enemy.ControllerPriority)
            {
                if (at < slots.Length) slots[at] = slots[at - 1];
                at--;
            }
            if (at == slots.Length) continue;
            slots[at] = enemy.Index;
            if (count < slots.Length) count++;
        }
        bool consumed = false;
        for (int i = 0; i < count; i++)
        {
            var shot = (Enemy)Engine.Entities[slots[i]];
            var projectile = (INativeProjectileContact)shot;
            bool eligible = (projectile.ShieldResponse ?? (byte)System.Math.Clamp(shot.ContactDamage.Floor(), 0, 255)) != 0;
            if (eligible)
            {
                var delta = X2MagnetMineControl.Attraction(Origin, shot.Origin);
                shot.Origin += delta;
                projectile.OnWeaponDisplacement(delta);
            }
            if (!canAbsorb || !X2MagnetMineControl.Overlaps(Hitbox, shot.Hitbox)) continue;
            canAbsorb = false;
            if (!eligible) continue;
            projectile.OnShieldIntercepted();
            shot.Kill();
            consumed = true;
        }
        return consumed;
    }

    protected override void Present() =>
        Present(control.Origin, control.Velocity, control.Visible, control.CanDamage, control.Image);

    public override bool CanHit(Enemy enemy) => !(Charged && enemy is IEnemyProjectile) && base.CanHit(enemy);

    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        control.Contact(RegisterHit(enemy, damage));
    }

    public override void Reflect()
    {
        control.Contact(X2WeaponResponse.Reflected);
        base.Reflect();
    }
}
