using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Functional Helit body with its original enemy-projectile 08 missile.
/// Native body movement, height-crossing firing and rotor helper remain pending.</summary>
public sealed class Helit : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Helit), new(EnemyMotion.Wave, EnemyAttack.Horizontal, EnemyDefense.Normal, Health: 5, Damage: 2, Speed: 1, Range: 192, Period: 80, Active: 40, JumpSpeed: 4, ShotSpeed: 3, Burst: 2), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<HelitMissile>();
    }
    protected override void Fire(Vector target)
    {
        PlayNativeSound(0x13, "Helit missile shot"); // $07AA0F/$07AA78; body timing is still approximate.
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return;
        HelitMissile shot = Engine.Entities.Create<HelitMissile>();
        // $07:ABEC..AC33 copies the subtype/facing and positions the missile ten pixels below its owner.
        shot.Origin = Origin + (0, 10);
        shot.Subtype = Subtype;
        shot.Facing = Direction;
        shot.Spawn();
    }
}

/// <summary>X3 USA $04:EEF5..F02D. The missile falls before turning in the high-bit
/// variant; normal missiles select lateral motion without a preceding movement tick.
/// Weapon damage tables, native slot limits and explosion helpers remain engine adapters.</summary>
internal sealed class HelitMissile : OriginalAnimatedEnemy
{
    public HelitMissile()
    {
    }
    public override EnemyDefinition Definition => Helit.Data;
    public Direction Facing
    {
        get; set;
    }
    // The original copies parent byte $35 separately from its event subtype.
    public byte HeightVariant
    {
        get; set;
    }
    private bool lateral;
    private byte lifetime;
    private short vx;
    [Precache]
    internal static void Precache()
    {
    }
    protected override void InitializeOriginalControl()
    {
        Health = ContactDamage = 3;
        Direction = Facing;
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = false;
        lateral = false;
        lifetime = 120;
        vx = 0;
        Velocity = (0, 1);
        SetOriginalAnimation(2);
    }
    protected override void ThinkOriginalControl()
    {
        if (lateral)
        {
            if (--lifetime == 0)
            {
                Kill();
                return;
            }
            MoveOriginal(vx, 0);
            CheckTerrainContact();
        }
        else
        {
            if ((Subtype & 0x80) != 0)
            {
                MoveOriginal(0, -0x100);
                CheckTerrainContact();
                if (MarkedToRemove)
                    return;
                // $04:EF9E..EFEF: unsigned native Y comparison, after this tick's descent.
                if (Engine.Player is not { } player || Origin.Y + (HeightVariant == 0 ? 0 : 24) < player.Origin.Y)
                {
                    AdvanceOriginalAnimation();
                    return;
                }
            }
            vx = (short) (Direction.GetHorizontalSignal() * (HeightVariant == 0 ? 0x260 : 0x240));
            lateral = true;
            Velocity = (FixedSingle.FromSubpixels(vx), 0);
        }
        AdvanceOriginalAnimation();
    }
    private void CheckTerrainContact()
    {
        if (Landed || BlockedUp || BlockedLeft || BlockedRight)
            Kill();
    }
    protected override Box GetHitbox()
    {
        return new(-6, -6, 12, 12); // $06:D1EF: center (0,0), half-extents (6,6).
    }

    protected override Box GetCollisionBox()
    {
        return GetHitbox();
    }

    protected override void OnContactDamage(Player player)
    {
        base.OnContactDamage(player);
        Kill();
    }
}
