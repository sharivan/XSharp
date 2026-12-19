using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

public enum DeVouxState
{
    Hanging, Shaking, Falling, Bouncing, ChoosingDirection, OnSpikes, Shattering
}

/// <summary>X3 USA event 29, $07:E9EF. Ice and Iwan share the dispatch and differ in stage art.</summary>
public abstract class DeVoux : ContentEnemy
{
    protected static EnemyDefinition CreateDefinition(Type actor)
    {
        var definition = new EnemyDefinition(actor, new(EnemyMotion.Drop, Health: 10, Damage: 2))
        {
            PlacementParameters = (variant, origin) => new { Origin = origin, StartFalling = (variant & 0x80) != 0 }
        };
        // The supplied assembly set already contains the small shell pieces.
        definition.Art.Shot = [5];
        return definition;
    }

    public sealed override bool UsesGenericController => false;
    public bool StartFalling { get; set; }
    public DeVouxState State { get; private set; }
    public int Timer { get; private set; }
    public override int ControllerAge => age;

    private int age, acceleration, rebuildPhase;
    private FixedSingle hangingY, coreHealth;
    private bool shellActive;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = Timer = rebuildPhase = acceleration = 0;
        hangingY = Origin.Y;
        Velocity = Vector.NULL_VECTOR;
        State = DeVouxState.Hanging;
        shellActive = false;
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
        if (StartFalling)
        {
            AttachShell(DeVouxState.Falling);
            Velocity = (0, 4);
            acceleration = 32;
        }
    }

    protected override void OnPostSpawn()
    {
        Vector velocity = Velocity;
        base.OnPostSpawn();
        Velocity = velocity;
    }

    // $08:C098 and $08:C149. Only the attached shell receives hits, and
    // only once released. Keep the core's separate HP across each rebuild.
    private void AttachShell(DeVouxState state)
    {
        coreHealth = Health;
        shellActive = true;
        State = state;
        Health = 9;
        ContactDamage = 6;
        HitResponse = HitResponse.ACCEPT;
        CurrentAnimationName = "Move";
    }

    protected override Box GetHitbox() => shellActive ? new(-16, -16, 32, 32) : new(-13, -10, 26, 26);
    protected override Box GetCollisionBox() => new(-13, -10, 26, 26);
    public override FixedSingle GetGravity() => 0;
    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) => Velocity;
    protected override bool ClearHorizontalVelocityOnBlockedMotion => false;
    protected override void DoPhysics() { }

    protected override void UpdateController()
    {
        age++;
        switch (State)
        {
            case DeVouxState.Hanging:
                if (Engine.Player is { } player && System.Math.Abs(player.Origin.X.Floor() - Origin.X.Floor()) < 128)
                {
                    hangingY = Origin.Y;
                    Timer = 30;
                    State = DeVouxState.Shaking;
                }
                break;

            case DeVouxState.Shaking:
                if (--Timer != 0)
                {
                    // $07:EB49 toggles bit 1 of the integer Y byte, preserving the fraction.
                    Origin += (0, (Origin.Y.Floor() & 2) == 0 ? 2 : -2);
                    break;
                }
                Origin = (Origin.X, hangingY);
                AttachShell(DeVouxState.Falling);
                acceleration = 64;
                break;

            case DeVouxState.Falling:
            case DeVouxState.Bouncing:
                AdvanceBall();
                break;

            case DeVouxState.ChoosingDirection:
                // $07:EC35 compares $04:D308 against 16. The two vertical
                // sectors in $06:B42C include equality at 8:1.
                var target = Engine.Player?.Origin ?? Origin;
                int dx = target.X.Floor() - Origin.X.Floor();
                int dy = target.Y.Floor() - Origin.Y.Floor();
                bool right = System.Math.Abs(dy) >= 8 * System.Math.Abs(dx) ? dy <= 0 : dx >= 0;
                Direction = right ? Direction.RIGHT : Direction.LEFT;
                Velocity = (FixedSingle.FromSubpixels(right ? 128 : -128), 0);
                acceleration = 32;
                State = DeVouxState.Bouncing;
                break;

            case DeVouxState.OnSpikes:
                // $07:EC62 dispatches once more at zero before retiring without a drop.
                if (Timer == 0)
                {
                    Kill();
                    break;
                }
                Visible = Timer % (Timer >= 32 ? 2 : Timer >= 16 ? 4 : 8) == 0;
                Timer--;
                break;

            case DeVouxState.Shattering:
                if (--Timer == 0)
                    Rebuild();
                break;
        }
    }

    private void AdvanceBall()
    {
        // $07:EB60/$07:EBC6 clamp only after exceeding 4 px. $02:D7C2
        // applies acceleration before displacement, including at exact equality.
        if (Velocity.Y > 4)
        {
            Velocity = (Velocity.X, 4);
            acceleration = 0;
        }
        Velocity += (0, FixedSingle.FromSubpixels(acceleration));
        base.DoPhysics();
        if (Landed)
        {
            bool first = State == DeVouxState.Falling;
            var point = Origin + (0, 19) + Consts.WORLD_OFFSET;
            int tile = (byte)(Engine.World.ForegroundLayout.GetMapFrom(point)?.CollisionData ?? 0) & 0x7F;
            if (first || tile != 0x3F)
                PlayNativeSound(0x49, "De Voux impact");
            if (tile == 0x3F)
            {
                State = DeVouxState.OnSpikes;
                Timer = 120;
                HitResponse = HitResponse.IGNORE;
                ContactDamage = 0;
                Velocity = Vector.NULL_VECTOR;
            }
            else if (first)
            {
                State = DeVouxState.ChoosingDirection;
                Velocity = Vector.NULL_VECTOR;
                acceleration = 0;
            }
            else
            {
                Velocity = (Velocity.X, FixedSingle.FromSubpixels(-896));
                acceleration = 32;
            }
        }
        else if (State == DeVouxState.Bouncing &&
                 (Velocity.X < 0 && BlockedLeft || Velocity.X > 0 && BlockedRight))
        {
            Velocity = (-Velocity.X, Velocity.Y);
            Direction = Direction.Oposite();
        }
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X3, NativeWeaponIndex: var column }
            && column < X3EnemyDamageData.Receiver02.Length)
            return X3EnemyDamageData.Receiver02[column];
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (Health > 0 || !shellActive)
            return;
        // $08:C19B clears the shell flag, exposing the core. Excess damage
        // belongs to the shell and cannot carry through to the body.
        shellActive = false;
        Health = coreHealth;
        ContactDamage = Definition.Profile.Damage;
        State = DeVouxState.Shattering;
        Velocity = Vector.NULL_VECTOR;
        Timer = 48;
        rebuildPhase = 0;
    }

    private void Rebuild()
    {
        // $07:ECAB. The four objects approach from outside the viewport.
        switch (rebuildPhase++)
        {
            case 0:
                CurrentAnimationName = "Attack";
                Timer = 32;
                break;
            case 1:
                DeVouxShard.SpawnAround(this);
                Timer = 80;
                break;
            default:
                AttachShell(DeVouxState.ChoosingDirection);
                break;
        }
    }
}
