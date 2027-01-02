using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

internal enum PressPart { Nozzle, Tether, Roller, Dispenser, Anchor, Quarter, Half, ThreeQuarters, Pipe1, Pipe2, Pipe3, Flood }

public sealed class PressDisposerPart : Enemy
{
    private EntityReference<PressDisposer> owner;
    private PressPart part;
    private NativeSpriteAnimation animation = new();
    private int selector = -1;
    // $13:C776 submits the ceiling dispenser before its cargo.
    protected override byte? OriginalObjectQueue => part == PressPart.Dispenser ? (byte)2 : base.OriginalObjectQueue;
    public override bool OwnsWeaponCollisionPass => true;

    [Precache]
    internal static void Precache() { }

    internal static void Attach(PressDisposer body, PressPart kind)
    {
        if (!Engine.Entities.TryCreate<PressDisposerPart>(out var reference)) return;
        var child = reference.Target;
        child.owner = Engine.Entities.GetReferenceTo(body);
        child.part = kind;
        if (kind == PressPart.Flood) child.SpriteSheetName = PressDisposer.FloodSheet;
        child.Origin = body.Origin;
        child.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PressDisposer.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        Visible = Animating = false;
        HitResponse = HitResponse.IGNORE;
        InitializeHealth(32);
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => part switch
    {
        PressPart.Nozzle => new(-13, -10, 26, 20),
        PressPart.Tether => new(-10, -14, 20, 28),
        PressPart.Roller => new(-8, -24, 16, 48),
        PressPart.Dispenser => new(-24, -14, 48, 28),
        _ => default
    };
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, Exploding: false, MarkedToRemove: false } body)
        {
            Kill();
            return;
        }

        var c = body.Control;
        Visible = false;
        HitResponse = HitResponse.IGNORE;
        switch (part)
        {
            case PressPart.Flood:
                if (body.SurfaceY == 0) return;
                PlaceWithoutCollision(body.Room + (0, body.SurfaceY));
                Visible = true;
                return;
            case PressPart.Nozzle:
                if (c.Nozzle == NozzlePhase.Broken) return;
                if (c.Nozzle == NozzlePhase.Breaking) EmitX3DestructionBurst(-8, 15, 7);
                Pose(body.Room + (c.NozzleX, c.NozzleY), 13);
                if (c.Phase != PressPhase.Filling && c.NozzleHealth > 0)
                {
                    HitResponse = HitResponse.ACCEPT;
                    CheckFirstX3Weapon();
                }
                break;
            case PressPart.Tether:
                if (c.Tether == TetherPhase.Hidden) return;
                Pose(body.Room + c.Tip + (0, c.Offset), c.Tether switch
                {
                    TetherPhase.Opening => 2,
                    TetherPhase.Closing => c.TipAge < 9 ? 22 : 21,
                    _ => 3
                });
                HitResponse = HitResponse.REFLECT;
                CheckFirstX3Weapon();
                break;
            case PressPart.Roller:
                Pose(body.Room + (248, 168), 1);
                if (c.Phase != PressPhase.Filling && !c.Flooded &&
                    Engine.Player is { Alive: true, IsCaptured: false } player &&
                    X3BusterControl.Intersects(Hitbox, player.Hitbox)) Hurt(player, 32);
                break;
            case PressPart.Dispenser:
                Pose(body.Room + (c.DispenserX, 8), 0);
                break;
            case >= PressPart.Anchor and <= PressPart.ThreeQuarters:
                // $05:B159, four links follow the hook at 0, 1/4, 1/2 and 3/4 speed.
                if (c.Tether is not (TetherPhase.Extending or TetherPhase.Retracting)) return;
                var anchor = new Vector(221, 43);
                Pose(body.Room + anchor + (c.Tip - anchor) * (part - PressPart.Anchor) / 4, 12);
                break;
            default:
                // $32:F73A and $06:CEB5. The pipe collapses into the housing on recoil.
                if (c.Nozzle is not (NozzlePhase.Outward or NozzlePhase.Inward or NozzlePhase.BetweenShots)) return;
                int link = part - PressPart.Pipe1;
                int shift = link == 2 ? 0 : (c.NozzleX - 162) >> (1 + link);
                Pose(body.Room + (176 + 7 * link + shift, 56 + c.Offset - shift), 12);
                break;
        }
    }

    private void Pose(Vector origin, int next)
    {
        PlaceWithoutCollision(origin);
        if (selector == next) animation.Advance(0x3F0000, PressDisposer.Read);
        else animation.Set(PressDisposer.Scripts, selector = next, PressDisposer.Read);
        SetCurrentAnimationByName("Original", animation.Frame);
        Visible = true;
        Animating = false;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage) =>
        !IgnoreShots && (ReflectShots || PressDisposer.AcceptDamage(attacker, ref damage)) &&
            base.OnTakeDamage(attacker, ref damage);

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && NeonTiger.Column(attacker) is byte column ? PressDisposerControl.Damage(column) :
            base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage) =>
        owner.Target.Control.DamageNozzle(damage.Floor());
}
