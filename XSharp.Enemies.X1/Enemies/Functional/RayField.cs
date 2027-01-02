using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Hoganmer;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X1;

public enum RayFieldPattern { Vertical, Horizontal, Cross, VerticalWithSecondary, Alternating, Unsupported }

/// <summary>X1 USA $87:B824..B91B: timed tripwire generator, not an aimed damaging turret.</summary>
public sealed class RayField : OriginalAnimatedEnemy, IX1LegacyPlacement
{
    public static EnemyDefinition Data { get; } = new(typeof(RayField), new(EnemyMotion.Stationary, Health: 1, Damage: 0, Speed: 0), nativeAnimation: true)
    {
        PrepareTexture = RayFieldPresentation.Prepare,
        PlacementParameters = (source, origin) => new
        {
            Origin = origin,
            Pattern = ((source & 14) >> 1) switch
            {
                0 => RayFieldPattern.Vertical,
                1 => RayFieldPattern.Horizontal,
                2 => RayFieldPattern.Cross,
                3 => RayFieldPattern.VerticalWithSecondary,
                4 => RayFieldPattern.Alternating,
                _ => RayFieldPattern.Unsupported
            },
            DelayedCharge = (source & 16) != 0,
            TriggersSpecialEvent = (source & 32) != 0
        }
    };

    public RayFieldPattern Pattern
    {
        get => GetConfigurationValue(nameof(Pattern), RayFieldPattern.Vertical);
        set => SetConfigurationValue(nameof(Pattern), value);
    }

    public bool DelayedCharge
    {
        get => GetConfigurationValue(nameof(DelayedCharge), false);
        set => SetConfigurationValue(nameof(DelayedCharge), value);
    }

    public bool TriggersSpecialEvent
    {
        get => GetConfigurationValue(nameof(TriggersSpecialEvent), false);
        set => SetConfigurationValue(nameof(TriggersSpecialEvent), value);
    }

    private void RestorePlacement() =>
        IX1LegacyPlacement.Restore(this, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    void ISerializableListener.OnDeserialized(Serializer serializer) => RestorePlacement();

    public override EnemyDefinition Definition => Data;
    private byte mode, timer, index, beamKind;
    private bool longCharge;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<RayFieldBeam>();
        Engine.PrecacheEntityAssets<Hoganmer>();
    }

    protected override void InitializeOriginalControl()
    {
        RestorePlacement();
        if ((uint) Pattern > (uint) RayFieldPattern.Alternating)
            throw new ArgumentOutOfRangeException(nameof(Pattern));
        index = (byte) Pattern;
        beamKind = index == 4 ? (byte) 1 : index;
        mode = 2;
        timer = DelayedCharge ? (byte) 20 : (byte) 1;
        longCharge = false;
        HitResponse = XSharp.Engine.Entities.Enemies.HitResponse.IGNORE;
        Invincible = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(Definition.Art.OriginalAnimation.Read(0x86D205 + index, true));
    }
    protected override void ThinkOriginalControl()
    {
        if (--timer != 0)
        {
            AdvanceOriginalAnimation();
            return;
        }
        switch (mode)
        {
            case 2:
                mode = 4;
                timer = longCharge ? (byte) 60 : (byte) 32;
                longCharge = false;
                SetOriginalAnimation(Definition.Art.OriginalAnimation.Read(0x86D20A + index, true));
                break;
            case 4:
                mode = 6;
                timer = 50;
                if (index == 4)
                    beamKind ^= 1;
                SetOriginalAnimation(Definition.Art.OriginalAnimation.Read(0x86D205 + index, true));
                var slots = EnemySlots();
                if (slots?.Pool.HasFree != false && Engine.Entities.Count < Consts.MAX_ENTITIES - 8 &&
                    Engine.Entities.TryCreate<RayFieldBeam>(out var created))
                {
                    var beam = created.Target;
                    beam.Origin = Origin;
                    beam.Kind = beamKind;
                    beam.ParentField = Engine.Entities.GetReferenceTo(this);
                    beam.Special = TriggersSpecialEvent;
                    beam.Spawn();
                    Reserve(slots, beam);
                }
                break;
            case 6:
                mode = 2;
                timer = DelayedCharge ? (byte) 20 : (byte) 1;
                AdvanceOriginalAnimation();
                break;
        }
    }

    private static SnesObjectPoolController? EnemySlots() =>
        Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15) : null;

    private static void Reserve(SnesObjectPoolController? slots, Entity child)
    {
        if (slots == null) return;
        if (slots.TryReserveUntilDeath(child, out var slot))
            child.Origin = slot.ApplyFractions(child.Origin);
        else child.Kill();
    }

    internal void Trip(RayFieldBeam? beam = null)
    {
        mode = 2;
        timer = 1;
        longCharge = true;
        if (!(beam?.Special ?? TriggersSpecialEvent))
        {
            foreach (RayTrap trap in Engine.Entities.OfType<RayTrap>())
                if (trap.Alive && !trap.MarkedToRemove)
                    trap.Trigger();
            return;
        }

        // $87:B9C7..BA43. Count other occupied ID $01 records, including
        // pending births. A dormant camera placement owns no live slot.
        if (Engine.Entities.OfType<Hoganmer>().Any(h => (h.Alive || h.Spawning) && !h.MarkedToRemove))
            return;
        var slots = EnemySlots();
        if (slots?.Pool.HasFree == false || Engine.Entities.Count >= Consts.MAX_ENTITIES - 8 ||
            !Engine.Entities.TryCreate<Hoganmer>(out var created))
            return;
        var child = created.Target;
        child.Origin = (beam?.Origin ?? Origin).RoundToFloor() + (48, -64);
        child.Spawn();
        Reserve(slots, child);
    }
}

/// <summary>Original object 43. Eight-frame growth, 49 contact probes before expiry and a non-damaging contact sensor.</summary>
internal sealed class RayFieldBeam : OriginalAnimatedEnemy
{
    public RayFieldBeam()
    {
    }
    public override EnemyDefinition Definition => RayField.Data;
    public EntityReference<RayField> ParentField
    {
        get; set;
    }
    public byte Kind
    {
        get; set;
    }
    [field: NamedSnapshotOnly] internal bool? Special { get; set; }
    private byte growth, remaining;
    [Precache]
    internal static void Precache()
    {
    } // Parent already owns the shared sheet and palette.
    protected override void InitializeOriginalControl()
    {
        growth = 8;
        remaining = 50;
        HitResponse = XSharp.Engine.Entities.Enemies.HitResponse.IGNORE;
        Invincible = true;
        ContactDamage = 0;
        CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(Definition.Art.OriginalAnimation.Read(0x86D21E + Kind, true));
    }
    protected override void ThinkOriginalControl()
    {
        if (growth != 0)
        {
            growth--;
            AdvanceOriginalAnimation();
            return;
        }
        if (--remaining == 0)
        {
            Kill();
            return;
        }
        // $87:B982 decrements the lifetime before probing the player. A new
        // overlap can trip the field immediately, including on the final probe.
        if (Engine.Player is { Alive: true, NoClip: false } player && IntersectsBeam(player.Hitbox))
        {
            RayField parent = ParentField;
            if (parent is { Alive: true, MarkedToRemove: false })
                parent.Trip(this);
            Kill();
            return;
        }
        AdvanceOriginalAnimation();
    }

    private static readonly Box VerticalStrip = new(-3, -40, 6, 80);
    private static readonly Box HorizontalStrip = new(-40, -3, 80, 6);

    protected override Box GetHitbox()
    {
        return Kind switch
        {
            1 => HorizontalStrip,
            2 => new(-40, -40, 80, 80),
            _ => VerticalStrip
        };
    }

    private bool IntersectsBeam(Box target)
    {
        // $87:B948 and $87:B988 select both strips only for kind 2.
        // Kind 3 also stores a secondary pointer but never probes it.
        target = target.RoundOriginToFloor();
        // $84:9C0E keeps carry when separation equals the sum of
        // half-extents on either axis. Ordinary box overlap is half-open.
        var center = PixelOrigin;
        bool Touches(Box strip) => target.Left <= center.X + strip.Right && target.Right >= center.X + strip.Left &&
            target.Top <= center.Y + strip.Bottom && target.Bottom >= center.Y + strip.Top;
        return Kind switch
        {
            1 => Touches(HorizontalStrip),
            2 => Touches(HorizontalStrip) || Touches(VerticalStrip),
            _ => Touches(VerticalStrip)
        };
    }
}
