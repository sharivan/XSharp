using System;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.Bosses.Sigma;

/// <summary>The three receivers selected by the final room in X1, $86:EF37.</summary>
public abstract class SigmaRoomBoss : Boss
{
    protected abstract ReadOnlySpan<byte> Resistance { get; }
    protected virtual bool ReflectDuringCooldown => false;

    protected override byte? BusterResponse(byte column) =>
        column < Resistance.Length ? Resistance[column] : base.BusterResponse(column);

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1 } shot &&
            shot.NativeWeaponIndex < Resistance.Length)
        {
            int value = Resistance[shot.NativeWeaponIndex];
            return value == 0x80 ? 0 : value;
        }
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || HealthFilling || Exploding) return false;
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1 } shot &&
            shot.NativeWeaponIndex < Resistance.Length && (Resistance[shot.NativeWeaponIndex] == 0x80 || ReflectDuringCooldown && Invincible))
        {
            if (attacker is Weapon weapon)
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected void HoldForTransition()
    {
        HealthHUD.Visible = false;
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
        Engine.Player.InputLocked = true;
        Engine.Player.Invincible = true;
        Engine.Player.StopMoving();
        Engine.StopBossBattleOST();
    }

    protected override void OnStartBattle()
    {
        HitResponse = HitResponse.ACCEPT;
        Invincible = false;
        base.OnStartBattle();
    }

    internal bool Launch(string sheet, string pose, Vector position, int vx, int vy, int wait,
        int lifetime, int damage, int radius, string palette = null)
    {
        int active = 0;
        foreach (var entity in Engine.Entities)
            if (entity is SigmaRoomShot { Alive: true, MarkedToRemove: false }) active++;
        if (Engine.UseOriginalObjectSlots && active >= 8) return false;
        SigmaRoomShot shot = Engine.Entities.Create<SigmaRoomShot>(new
        {
            OwnerBoss = Engine.Entities.GetReferenceTo(this), Origin = position, SourceSheet = sheet, Pose = pose,
            SourcePalette = palette, Travel = new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy)),
            Delay = wait, Lifetime = lifetime, Amount = damage, Radius = radius
        });
        shot?.Spawn();
        return shot != null;
    }
}

public sealed class SigmaRoomShot : Enemy
{
    public EntityReference<SigmaRoomBoss> OwnerBoss { get; set; }
    public string SourceSheet { get; set; }
    public string Pose { get; set; }
    public string SourcePalette { get; set; }
    public Vector Travel { get; set; }
    public int Delay { get; set; }
    public int Lifetime { get; set; }
    public int Amount { get; set; }
    public int Radius { get; set; }

    protected override void OnCreated()
    {
        base.OnCreated();
        SpawnFacedToPlayer = false;
        SpriteSheetName = SourceSheet;
        PaletteName = SourcePalette;
        SetAnimationNames(Pose);
        InitialAnimationName = Pose;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Invincible = true;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = Amount;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Velocity = Vector.NULL_VECTOR;
    }

    public override FixedSingle GetGravity() => 0;
    protected override Box GetHitbox() => new(-Radius, -Radius, 2 * Radius, 2 * Radius);

    protected override void OnThink()
    {
        base.OnThink();
        if (OwnerBoss?.Target is not { Alive: true, MarkedToRemove: false } boss || boss.Health <= 0 ||
            --Lifetime < 0 || Origin.X < -24 || Origin.X > 280 || Origin.Y > 240 || Origin.Y < -32)
        {
            Kill();
            return;
        }
        if (Delay > 0) Delay--;
        else Velocity = Travel;
    }
}
