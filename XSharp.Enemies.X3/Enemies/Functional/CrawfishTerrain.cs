using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>The stage-06 floor mechanisms are invisible enemy records.</summary>
public abstract class CrawfishTerrain : Enemy, IX3WeaponTarget
{
    public override OriginalGame SoundGame => OriginalGame.X3;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
    bool IX3WeaponTarget.ActiveForTargeting => false;
    bool IX3WeaponTarget.Submitted => AcceptsWeapon;
    protected virtual bool AcceptsWeapon => false;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
    }

    protected void ChangeFloor(Vector first, int width, int height, int map)
    {
        if (Engine.CurrentGame != OriginalGame.X3 || Engine.CurrentStage != 6) return;
        var layout = Engine.World.ForegroundLayout;
        var replacement = Engine.ResolveLevelMap("ForegroundTilemap", map);
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            var point = first + (16 * x, 16 * y) + Consts.WORLD_OFFSET;
            if (layout.GetSceneFrom(point) != null && !ReferenceEquals(layout.GetMapFrom(point), replacement))
                layout.SetMapLocal(point, replacement);
        }
    }

    protected void Release()
    {
        Unplace();
        Kill();
    }
}

/// <summary>$01:CD9B. The access test and release consume two separate visits.</summary>
public sealed class CrawfishVileGate : CrawfishTerrain
{
    private bool decided;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        decided = false;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnThink()
    {
        base.OnThink();
        if (decided)
        {
            Release();
            return;
        }
        decided = true;
        // $01:CDDB supplies the anchor of recipe 7 independently of the
        // activation marker. A package can have applied VileUnavailable already.
        if (!Engine.VileStageAccessible())
            ChangeFloor((0x0C68, 0x06C8), 4, 1, 0x97);
    }
}

/// <summary>$01:CDF5. A charged Triad Thunder field starts the delayed floor collapse.</summary>
public sealed class CrawfishFieldTarget : CrawfishTerrain
{
    private enum Phase { Start, Armed, Countdown, Release }
    private Phase phase;
    private int remaining;

    protected override bool AcceptsWeapon => phase == Phase.Armed && X3ProjectileSlots.InDrawWindow(Origin);
    protected override byte? OriginalObjectQueue => 12;
    protected override Box GetHitbox() => new(-24, -16, 48, 32);

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = 5;
        phase = Phase.Start;
        remaining = 0;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (AcceptsWeapon && damage > 0 && attacker is INativeWeaponAttack
            { WeaponGame: OriginalGame.X3, NativeWeaponIndex: 0x12 })
        {
            remaining = 180;
            phase = Phase.Countdown;
            damage = 1;
            return true;
        }

        // $06:E6FF, receiver 08. The neutral entries cannot activate the field.
        if (AcceptsWeapon && damage > 0 && attacker is Weapon weapon &&
            attacker is not INativeWeaponAttack { WeaponGame: OriginalGame.X3, NativeWeaponIndex: 8 or 12 or 17 or 21 or 30 })
        {
            weapon.ReflectionSoundGame = OriginalGame.X3;
            weapon.Reflect();
        }
        damage = 0;
        return false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        switch (phase)
        {
            case Phase.Start:
                phase = Phase.Armed;
                HitResponse = HitResponse.ACCEPT;
                Invincible = false;
                CheckTouchingEntities = true;
                return;
            case Phase.Armed:
                if (AcceptsWeapon) CheckFirstX3Weapon();
                return;
            case Phase.Release:
                Release();
                return;
        }

        // $01:CE67. Only the initial scan depends on the padded camera bounds.
        if (--remaining == 0)
        {
            ChangeFloor(PixelOrigin + (-16, -8), 3, 2, 0);
            phase = Phase.Release;
        }
        else if ((remaining & 15) == 0)
        {
            EmitRow(8);
            EmitRow(-15);
        }
    }

    private void EmitRow(int offset)
    {
        for (int x = -16; x <= 16; x += 16)
        {
            Engine.EmitX3SmallExplosion(PixelOrigin + (x, offset));
            // $02:DF10 issues the cue even when the request found no free slot.
            PlayNativeSound(0x23, "Crawfish floor burst");
        }
    }
}
