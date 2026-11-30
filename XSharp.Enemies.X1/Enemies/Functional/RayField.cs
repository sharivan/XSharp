using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 USA $87:B824..B91B: timed tripwire generator, not an aimed damaging turret.</summary>
public sealed class RayField : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(RayField), new(EnemyMotion.Stationary, Defense: EnemyDefense.Armored, Health: 1, Damage: 0, Speed: 0), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    private byte mode, timer, index, beamKind;
    private bool longCharge;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void InitializeOriginalControl()
    {
        index = (byte) ((Subtype & 15) >> 1);
        if (index > 4)
            throw new ArgumentOutOfRangeException(nameof(Subtype), "Ray Field native variants are 0,2,4,6,8.");
        beamKind = index == 4 ? (byte) 1 : index;
        mode = 2;
        timer = (Subtype & 16) != 0 ? (byte) 20 : (byte) 1;
        longCharge = false;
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
                if (Engine.Entities.Count < Consts.MAX_ENTITIES - 8)
                {
                    RayFieldBeam beam = Engine.Entities.Create<RayFieldBeam>();
                    beam.Origin = Origin;
                    beam.Kind = beamKind;
                    beam.ParentField = Engine.Entities.GetReferenceTo(this);
                    beam.Spawn();
                }
                break;
            case 6:
                mode = 2;
                timer = (Subtype & 16) != 0 ? (byte) 20 : (byte) 1;
                AdvanceOriginalAnimation();
                break;
        }
    }
    internal void Trip()
    {
        mode = 2;
        timer = 1;
        longCharge = true;
        if ((Subtype & 32) == 0)
            foreach (RayTrap trap in Engine.Entities.OfType<RayTrap>())
                if (trap.Alive && !trap.MarkedToRemove)
                    trap.Trigger();
        // Subtype bit 5 uses the native special-event spawn instead of traps; its event adapter remains pending.
    }
}

/// <summary>Original object 43. Eight-frame growth, fifty active frames and a non-damaging contact sensor.</summary>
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
    private byte growth, remaining;
    [Precache]
    internal static void Precache()
    {
    } // Parent already owns the shared sheet and palette.
    protected override void InitializeOriginalControl()
    {
        growth = 8;
        remaining = 50;
        Invincible = true;
        ContactDamage = 0;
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
        AdvanceOriginalAnimation();
    }
    protected override Box GetHitbox()
    {
        return Kind switch
        {
            0 => new(-3, -40, 6, 80),
            1 => new(-40, -3, 80, 6),
            _ => new(-40, -40, 80, 80)
        };
    }

    protected override void OnTouching(Entity entity)
    {
        if (growth != 0 || entity is not Player)
            return;
        if (Kind == 2 && !(Origin + new Box(-3, -40, 6, 80)).IsOverlaping(entity.Hitbox) &&
            !(Origin + new Box(-40, -3, 80, 6)).IsOverlaping(entity.Hitbox))
            return;
        RayField parent = ParentField;
        if (parent is { Alive: true })
            parent.Trip();
        Kill();
    }
}
