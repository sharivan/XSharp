using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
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
        var definition = new EnemyDefinition(actor, new(EnemyMotion.Drop, Health: 10, Damage: 2), nativeAnimation: true)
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
    private bool nativeShell, failedShell, leaving;
    private EntityReference<DeVouxShell> shell;
    private int corePoseTicks, shellPoseTicks;
    private bool defeated;
    internal bool Retiring => failedShell || defeated || leaving;

    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    protected override bool AutomaticallyRetireOffscreen => false;

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    private bool TryCreateShell()
    {
        // $07:ECFE reserves projectile 13 even before the hanging trigger.
        if (!DeVouxShell.TryAttach(this, out shell)) return false;
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
        SetCurrentAnimationByName("Original", 2);
        Animating = false;
        return true;
    }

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
        shell = null;
        nativeShell = Engine.UseOriginalObjectSlots;
        leaving = defeated = false;
        corePoseTicks = shellPoseTicks = 0;
        Animating = false;
        if (!StartFalling) DeVouxEffect.Hang(this);
        failedShell = nativeShell && !TryCreateShell();
        if (failedShell)
        {
            Visible = false;
            return;
        }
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

    // Without native records the same actor still multiplexes both HP values.
    private void AttachShell(DeVouxState state)
    {
        State = state;
        if (nativeShell) return;
        coreHealth = Health;
        shellActive = true;
        Health = 9;
        ContactDamage = 6;
        HitResponse = HitResponse.ACCEPT;
        shellPoseTicks = 0;
        SetCurrentAnimationByName("Move", 0);
        Animating = false;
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
        if (Retiring)
        {
            // $07:EA40 selects silent removal, $07:ECCD selects destruction.
            if (defeated || (failedShell && State == DeVouxState.Shattering))
            {
                defeated = false;
                Break();
            }
            else RetireForProximity();
            return;
        }

        // $07:EA90 tests retention and submits the old position before motion.
        if (KillOnOffscreen && !X3ProjectileSlots.InDrawWindow(Origin, 64))
        {
            leaving = true;
            Visible = CheckTouchingEntities = false;
            HitResponse = HitResponse.IGNORE;
            ContactDamage = 0;
            return;
        }

        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        switch (State)
        {
            case DeVouxState.Hanging:
                FollowShell();
                if (Engine.Player is { } player && System.Math.Abs(player.Origin.X.Floor() - Origin.X.Floor()) < 128)
                {
                    hangingY = Origin.Y;
                    Timer = 30;
                    State = DeVouxState.Shaking;
                }
                break;

            case DeVouxState.Shaking:
                FollowShell();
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
                EmitX3DestructionBurst(-4, -4, 0x20, 0x0F);
                if (Timer == 0)
                {
                    Visible = false;
                    leaving = true;
                    return;
                }
                Visible = Visible && Timer % (Timer >= 32 ? 2 : Timer >= 16 ? 4 : 8) == 0;
                Timer--;
                break;

            case DeVouxState.Shattering:
                if (Timer != 0 && --Timer == 0)
                    Rebuild();
                break;
        }

        // $07:EAA8. A separate shell owns both contacts until it breaks.
        if (Retiring || MarkedToRemove || HitResponse == HitResponse.IGNORE) return;
        if (Visible)
        {
            X3EnemyContact.CheckPlayer(this, Hitbox);
            if (OwnsWeaponCollisionPass) CheckOriginalWeapons(stopAfterContact: true);
        }
        if (Retiring || MarkedToRemove) return;

        // Move and Attack store six copies per assembly. Original stores one.
        if (shellActive)
            SetCurrentAnimationByName("Move", 6 * DeVouxShell.AdvancePose(ref shellPoseTicks));
        else if (rebuildPhase != 0 && State == DeVouxState.Shattering)
        {
            // $3F:9ECE selector 02 advances once on the selection pass.
            int pose = (++corePoseTicks & 3) switch { 1 => 3, 3 => 4, _ => 2 };
            if (nativeShell) SetCurrentAnimationByName("Original", pose);
            else SetCurrentAnimationByName("Attack", (pose - 2) * 6);
        }
        Animating = false;
    }

    // $07:ED53 writes the integer words before shaking, but after movement
    // in falling and bouncing states. The shell retains its own fractions.
    private void FollowShell()
    {
        if (shell?.Target is not { MarkedToRemove: false } attached) return;
        attached.Origin = PixelOrigin + (attached.Origin - attached.PixelOrigin);
        attached.Direction = Direction;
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
        // $04:C0F7 runs both axes. +2F suppresses the four-pixel floor
        // probe until the first landing clears the flag at $04:C622.
        bool first = State == DeVouxState.Falling;
        int lookahead = first ? 0 : 4;
        var layout = Engine.World.ForegroundLayout;
        var box = GetCollisionBox();
        var hit = X3ProjectileTerrain.Probe(layout, Origin, Origin + Velocity, box, 0,
            risingOnEqualY: Velocity.Y < 0, floorLookahead: lookahead);
        bool wall = (hit.Flags & 3) != 0;
        if (wall)
            hit = X3ProjectileTerrain.Probe(layout, new Vector(hit.Position.X, Origin.Y), hit.Position,
                box, 0, risingOnEqualY: Velocity.Y < 0, floorLookahead: lookahead);
        Origin = hit.Position;
        FollowShell();
        if ((hit.Flags & 4) != 0)
        {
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
                return;
            }
            DeVouxEffect.Impact(this);
            if (first)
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
        else if (wall && !first)
        {
            Velocity = (-Velocity.X, Velocity.Y);
            Direction = Direction.Oposite();
        }
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        return X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (Health > 0) return;
        if (!shellActive)
        {
            // $07:EACD selects the defeat handler for the next dispatch.
            defeated = true;
            ContactDamage = 0;
            CheckTouchingEntities = false;
            HitResponse = HitResponse.IGNORE;
            return;
        }
        DeVouxFragment.EmitShell(this);
        // $08:C19B clears the shell flag, exposing the core. Excess damage
        // belongs to the shell and cannot carry through to the body.
        shellActive = false;
        Health = coreHealth;
        ExposeCore();
    }

    internal void ExposeCore()
    {
        shell = null;
        SetCurrentAnimationByName("Original", 2);
        Animating = false;
        HitResponse = HitResponse.ACCEPT;
        ContactDamage = Definition.Profile.Damage;
        State = DeVouxState.Shattering;
        Velocity = Vector.NULL_VECTOR;
        // $08:C19B clears the protection immediately. $08:C12D starts
        // the full countdown when the broken shell releases its slot.
        Timer = nativeShell ? 0 : 48;
        corePoseTicks = rebuildPhase = 0;
    }

    protected override bool OnBreak() => !defeated && base.OnBreak();

    protected override void OnBroke()
    {
        DeVouxFragment.EmitCore(this);
        base.OnBroke();
    }

    protected override void OnExplode() => Engine.EmitX3SmallExplosion(Origin, GetType().FullName);
    protected override void DropItems() => X3WeaponDrops.Roll(Engine, Origin, 0);

    internal void StartRebuild()
    {
        if (State == DeVouxState.Shattering && Timer == 0)
            Timer = 48;
    }

    private void Rebuild()
    {
        // $07:ECAB. The four objects approach from outside the viewport.
        switch (rebuildPhase++)
        {
            case 0:
                Timer = 32;
                break;
            case 1:
                DeVouxShard.SpawnAround(this);
                Timer = 80;
                break;
            default:
                if (nativeShell && !TryCreateShell())
                {
                    failedShell = true;
                    ContactDamage = 0;
                    HitResponse = HitResponse.IGNORE;
                    break;
                }
                AttachShell(DeVouxState.ChoosingDirection);
                break;
        }
    }
}
