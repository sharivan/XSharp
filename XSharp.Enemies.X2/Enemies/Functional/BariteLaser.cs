using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>X2 USA $07:DEC1..E0A0: wall attachment, vertical targeting,
/// preparation, three laser releases and recovery. Mounted lasers use an explicit parent reference.</summary>
public sealed class BariteLaser : OriginalAnimatedEnemy, IX2LegacyPlacement
{
    void ISerializableListener.OnDeserialized(Serializer serializer) =>
        IX2LegacyPlacement.Restore(this, serializer, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    public static EnemyDefinition Data { get; } = new(typeof(BariteLaser), new(EnemyMotion.Stationary, EnemyAttack.Beam, Health: 4, Damage: 2, Speed: 0), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new
        {
            Origin = origin,
            StartsRight = (source & 0x40) != 0,
            FixedHeight = (source & 0x01) != 0,
            CarrierMounted = (source & 0x80) != 0
        }
    };

    public override EnemyDefinition Definition => Data;
    [field: NamedSnapshotOnly]
    public bool StartsRight { get; set; }
    [field: NamedSnapshotOnly]
    public bool FixedHeight { get; set; }
    [field: NamedSnapshotOnly]
    public bool CarrierMounted { get; set; }
    public override bool ReflectCrystalHunter => true; // $07:DED0 retains common initialization's row3.
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X2CommonDamage.MountedBodyDamage(attacker, damage) ?? base.GetWeaponDamage(attacker, damage);

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    public EntityReference<ContentEnemy> Carrier
    {
        get; set;
    }
    public byte CarrierInitialDelay { get; set; } = 120;
    private byte phase, timer;
    private bool attaching, carrierFiring;
    private short vy;
    protected override void InitializeOriginalControl()
    {
        attaching = !CarrierMounted;
        carrierFiring = false;
        phase = 0;
        timer = 0;
        vy = 0;
        Direction = StartsRight ? Direction.RIGHT : Direction.LEFT;
        if (attaching)
            SetOriginalAnimation(1);
        else
        {
            phase = 10;
            timer = CarrierInitialDelay;
            SetOriginalAnimation(2);
        }
    }
    private CollisionData Sample(int x, int y) => (CollisionData)CollisionAt((x, y));

    protected override void ThinkOriginalControl()
    {
        if (attaching)
        {
            // $07:DF24 uses $08:CD5E after the one-pixel approach.
            // $06:CD8A+5 describes the terrain probes independently of
            // the damage rectangle. A mount can already be inside a wall.
            int sign = Direction.GetHorizontalSignal();
            var probes = new X2TerrainSweep(-sign, 0, 6, 9, 4);
            Velocity = (-sign, 0);
            Origin = probes.Resolve(Origin, Origin + Velocity, 0, Sample, out byte contacts);
            if ((contacts & 3) != 0)
            {
                attaching = false;
                Restart();
            }
            return;
        }
        if (phase == 10)
        {
            ContentEnemy carrier = Carrier;
            if (carrier is not { Alive: true } || carrier.MarkedToRemove)
            {
                Kill();
                return;
            }
            Origin = (Origin.X, carrier.Origin.Y);
            if (!carrierFiring)
            {
                if (--timer == 0)
                {
                    carrierFiring = true;
                    SetOriginalAnimation(8);
                }
            }
            else
            {
                if ((OriginalAnimation.Flags & 64) != 0)
                    FireLasers();
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    carrierFiring = false;
                    timer = 120;
                }
                AdvanceOriginalAnimation();
            }
            return;
        }
        switch (phase)
        {
            case 0:
                vy = Engine.Player is { } player && player.Origin.Y >= Origin.Y ? (short) -0x100 : (short) 0x100;
                phase = 2;
                timer = 24;
                SetOriginalAnimation(1);
                return;
            case 2:
                int x = StartsRight ? -16 : 16, y = vy < 0 ? 20 : -20;
                if (CollisionAt(Origin + (x, y)) < 0x33 || --timer == 0)
                {
                    phase = 4;
                    timer = 10;
                    return;
                }
                AdvanceOriginalAnimation();
                MoveOriginal(0, vy);
                return;
            case 4:
                if (--timer == 0)
                {
                    phase = 6;
                    SetOriginalAnimation(3);
                }
                return;
            case 6:
                if ((OriginalAnimation.Flags & 64) != 0)
                    FireLasers();
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    phase = 8;
                    timer = 60;
                }
                AdvanceOriginalAnimation();
                return;
            case 8:
                if (--timer == 0)
                    Restart();
                return;
        }
    }
    private void Restart()
    {
        phase = 0;
        if (FixedHeight)
        {
            phase = 4;
            timer = 60;
        }
    }
    private void FireLasers()
    {
        for (byte kind = 2; ; kind--)
        {
            if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
                return;
            BariteLaserBeam beam = Engine.Entities.Create<BariteLaserBeam>();
            beam.Origin = Origin;
            beam.Kind = kind;
            beam.Facing = Direction;
            beam.Spawn();
            if (kind == 0)
                return;
        }
    }
    protected override Box GetHitbox()
    {
        return Shape(Definition, 0x06CD8A);
    }

    internal static Box Shape(EnemyDefinition definition, int pointer)
    {
        var data = definition.Art.OriginalAnimation;
        int x = (sbyte) data.Read(pointer, true), y = (sbyte) data.Read(pointer + 1, true);
        int width = data.Read(pointer + 2, true), height = data.Read(pointer + 3, true);
        // Entity.Hitbox mirrors this left-facing local box once for right mounts.
        return new Box(x - width, y - height, width * 2, height * 2);
    }
}

/// <summary>X2 enemy-projectile 11, $02:DE81..DF4E: growth, three native directions and sixty active ticks.</summary>
internal sealed class BariteLaserBeam : OriginalAnimatedEnemy
{
    public BariteLaserBeam()
    {
    }
    public override EnemyDefinition Definition => BariteLaser.Data;
    public byte Kind
    {
        get; set;
    }
    public Direction Facing
    {
        get; set;
    }
    private short vx, vy;
    private byte remaining;
    private bool active;
    [Precache]
    internal static void Precache()
    {
    }
    protected override void InitializeOriginalControl()
    {
        Direction = Facing;
        Health = 2;
        ContactDamage = 0;
        Invincible = true;
        active = false;
        remaining = 60;
        vx = vy = 0;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(4);
    }
    protected override void ThinkOriginalControl()
    {
        if (!active)
        {
            if ((OriginalAnimation.Flags & 128) == 0)
            {
                AdvanceOriginalAnimation();
                return;
            }
            active = true;
            Invincible = false;
            ContactDamage = 2;
            var data = Definition.Art.OriginalAnimation;
            int x = (sbyte) data.Read(0x06DFFC + Kind * 2, true), y = (sbyte) data.Read(0x06DFFD + Kind * 2, true);
            Origin += new Vector(Direction == Direction.RIGHT ? -x : x, y);
            int angle = data.Read((Direction == Direction.RIGHT ? 0x06E005 : 0x06E002) + Kind, true);
            vx = (short) data.Read(0x06F324 + angle * 4, false);
            vy = (short) data.Read(0x06F326 + angle * 4, false);
            // $02:DF31 stores both components now. The first movement call is in the next state.
            Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
            SetOriginalAnimation(Kind + 9);
            return;
        }
        if (--remaining == 0)
        {
            Kill();
            return;
        }
        MoveOriginal(vx, vy);
        Visible = remaining >= 20 || (remaining & 1) != 0;
    }
    protected override Box GetHitbox()
    {
        return BariteLaser.Shape(Definition, 0x06DFF8);
    }
}
