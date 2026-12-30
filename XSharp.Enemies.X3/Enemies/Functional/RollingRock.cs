using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

public enum RockRelease { Left, Right, Drop, Inactive }

/// <summary>Placed X3 event $33. The foreground owns the rock until the last warning tick.</summary>
public sealed class RollingRock : Enemy, IX3WeaponTarget
{
    private enum Phase { Waiting, Warning, Rolling, Dropping, Falling, Blinking }
    private Phase phase;
    private Vector placement;
    private short speedX, speedY; // Signed 8.8. Positive Y points up in the original.
    private sbyte drag;
    private bool gravity, submitted, right, grounded, pendingDeath, hasSpinFrames;
    private int remaining, spinAge;

    public RockRelease Release { get; set; }
    public override OriginalGame SoundGame => OriginalGame.X3;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool Landed => grounded && speedY <= 0;
    bool IX3WeaponTarget.Submitted => submitted;
    bool IX3WeaponTarget.ActiveForTargeting => submitted && phase != Phase.Blinking && !pendingDeath;
    private bool Embedded => phase is Phase.Waiting or Phase.Warning;

    // $3F:A240 selectors 01, 02 and 05. Only image 1 is in the supplied sheet.
    public int RockFrame => phase is Phase.Waiting or Phase.Warning or Phase.Dropping
        ? 1 : 1 + ((right ? spinAge / 12 : -(spinAge / 12)) & 7);

    [Precache]
    internal static void Precache()
    {
        Engine.CallPrecacheAction<GansekiCarrierRock>();
        Engine.CallPrecacheAction<X3MovementTrail>();
        Engine.CallPrecacheAction<RockChip>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = nameof(GansekiCarrierRock);
        SetAnimationNames("Rock");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        placement = Origin;
        phase = Phase.Waiting;
        remaining = spinAge = 0;
        speedX = speedY = drag = 0;
        gravity = submitted = grounded = right = pendingDeath = false;
        Velocity = Vector.NULL_VECTOR;
        Health = 32;
        ContactDamage = 4;
        HitResponse = HitResponse.ACCEPT;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = Visible = Animating = false;
        hasSpinFrames = SpriteSheet?.GetFrameSequence("Rock") is { Count: >= 8 };
    }

    protected override Box GetHitbox() => new(-23, -23, 46, 46);
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        if (Release == RockRelease.Inactive) return;
        if (pendingDeath)
        {
            pendingDeath = false;
            Break();
            return;
        }
        if (phase == Phase.Blinking)
        {
            Blink();
            return;
        }

        // $02:E30D submits before movement. Priority $0C keeps the embedded sprite hidden.
        submitted = X3ProjectileSlots.InDrawWindow(Origin);
        Visible = submitted && !Embedded;
        if (System.Math.Abs(Origin.X.Floor() - placement.X.Floor()) >= 592 ||
            System.Math.Abs(Origin.Y.Floor() - placement.Y.Floor()) >= 592)
        {
            RetireForProximity();
            return;
        }

        switch (phase)
        {
            case Phase.Waiting:
                if (Engine.Player is { } player &&
                    (InRange(player.Origin.X, Origin.X) || InRange(player.Origin.Y, Origin.Y)))
                {
                    remaining = 24;
                    phase = Phase.Warning;
                }
                break;
            case Phase.Warning:
                Warn();
                break;
            default:
                Advance();
                break;
        }
        Velocity = (FixedSingle.FromSubpixels(speedX), FixedSingle.FromSubpixels(-speedY));
        if (hasSpinFrames)
            CurrentAnimation.CurrentFrame = RockFrame - 1;
        if (!submitted || phase == Phase.Blinking) return;
        CheckFirstX3Weapon();
        if (!pendingDeath) X3EnemyContact.CheckPlayer(this, Hitbox);
    }

    private static bool InRange(FixedSingle player, FixedSingle rock) =>
        player.Floor() - rock.Floor() is >= -112 and < 112;

    // $06:C54A. Each request draws its own offset before checking the small-effect pool.
    private static (int X, int Y) Offset(int index) => index switch
    {
        0 => (24, 0), 1 => (-24, 0), 2 => (0, 24), 3 => (0, -24),
        4 => (13, 6), 5 => (20, 20), 6 => (-20, -20), 7 => (20, -20),
        8 => (-20, 20), 9 => (11, 4), 10 => (-9, -4), 11 => (5, -6),
        12 => (0, 24), 13 => (-9, 8), 14 => (3, 1), _ => (19, 1)
    };

    private void Warn()
    {
        if ((remaining & 3) == 0)
        {
            var smoke = Offset(Engine.RNG.NextValue() & 15);
            X3MovementTrail.Emit(this, smoke.X, smoke.Y, stationary: true);
            int index = Engine.RNG.NextValue() & 15;
            var chip = Offset(index);
            RockChip.Emit(this, PixelOrigin + (chip.X, chip.Y), index & 3);
        }
        if (--remaining != 0) return;

        // Stage 07 patch 0 is three vertical strips, unlike the row patches of event $34.
        HangingRock.PatchRow(PixelOrigin + (-16, -16), 0x2C, 0x2C, 0x2C);
        HangingRock.PatchRow(PixelOrigin + (-16, 0), 0x2D, 0x2D, 0x2D);
        HangingRock.PatchRow(PixelOrigin + (-16, 16), 0x2D, 0x2D, 0x2D);
        if (Release == RockRelease.Drop)
        {
            phase = Phase.Dropping;
            gravity = true;
        }
        else
        {
            StartRolling(Release == RockRelease.Right);
            speedX = (short) (right ? 16 : -16);
        }
    }

    private void Advance()
    {
        if (phase != Phase.Dropping) spinAge++;
        speedX = (short) (speedX - drag);
        if (gravity) speedY -= 32;
        var delta = new Vector(FixedSingle.FromSubpixels(speedX), FixedSingle.FromSubpixels(-speedY));
        var hit = X3ProjectileTerrain.ProbeBothAxes(Engine.World.ForegroundLayout, Origin, delta, GetHitbox(), 0);
        Origin = hit.Position;
        grounded = (hit.Flags & 4) != 0;
        bool wall = (hit.Flags & 3) != 0;

        // $02:E408 prefers the wall on a corner. $02:E367 prefers the floor.
        if (wall && (phase == Phase.Rolling || phase == Phase.Falling && !grounded))
        {
            PlayNativeSound(0x49, "Rolling rock wall impact");
            Engine.BeginX3ImpactShake(horizontal: true);
            if (drag != 0) drag = (sbyte) ~drag;
            speedX = (short) ~speedX;
            X3MovementTrail.Emit(this, speedX < 0 ? 24 : -24, 0, stationary: true);
            right = !right;
            spinAge = 0;
            return;
        }
        if (!grounded)
        {
            if (phase == Phase.Rolling)
            {
                phase = Phase.Falling;
                gravity = true;
                speedX = drag = 0;
                speedY = -128;
            }
            else if (phase == Phase.Falling)
            {
                if (speedY < -0x400) speedY = -0x400;
                if (speedX >= 0x280) speedX = 0x280;
            }
            return;
        }

        PlayNativeSound(0x49, "Rolling rock floor contact");
        if (Material(0) == 0x3F)
        {
            phase = Phase.Blinking;
            remaining = 64;
            gravity = false;
            speedY = 0;
            ContactDamage = 0;
            HitResponse = HitResponse.IGNORE;
            return;
        }
        if (phase == Phase.Rolling)
        {
            if (speedX >= 0x280 || speedX < -0x280)
            {
                speedX = (short) (speedX < 0 ? -0x280 : 0x280);
                drag = 0;
            }
            return;
        }
        Engine.BeginX3ImpactShake(horizontal: false);
        speedY = 0;
        if (phase == Phase.Dropping)
        {
            gravity = false;
            StartRolling(ChooseDirection());
        }
        else phase = Phase.Rolling;
        RockFragment.Emit(this, randomOrientation: true);
    }

    private int Material(int x) => (int) (Engine.World.ForegroundLayout
        .GetMapFrom(PixelOrigin + (x, 26) + Consts.WORLD_OFFSET)?.CollisionData ?? 0) & 0x7F;

    private bool ChooseDirection()
    {
        if (Material(-11) is >= 5 and <= 8) return false;
        if (Material(17) is >= 9 and <= 12) return true;
        var player = Engine.Player?.Origin ?? Origin;
        return NativeAim32.SelectX1((ushort) Origin.X.Floor(), (ushort) Origin.Y.Floor(),
            (ushort) player.X.Floor(), (ushort) player.Y.Floor()) < 16;
    }

    private void StartRolling(bool toRight)
    {
        right = toRight;
        spinAge = 0;
        drag = (sbyte) (right ? -5 : 5);
        phase = Phase.Rolling;
    }

    private void Blink()
    {
        if (remaining == 0)
        {
            Kill();
            return;
        }
        Visible = RockFragment.Blink(this, remaining);
        submitted = Visible;
        remaining--;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (Embedded && X3EnemyDamage.TryReceiver0D(attacker, damage, out _)) return 0;
        return X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!Embedded) return base.OnTakeDamage(attacker, ref damage);
        if (X3EnemyDamage.TryReceiver0D(attacker, damage, out bool reflect) && attacker is Weapon shot)
        {
            if (reflect)
            {
                shot.ReflectionSoundGame = SoundGame;
                shot.Reflect();
            }
            else NotifyBlockedWeapon(shot);
        }
        damage = 0;
        return false;
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (damage <= 0 || Health > 0) return;
        pendingDeath = true;
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
    }

    protected override bool OnBreak() => !pendingDeath && base.OnBreak();
    protected override void OnExplode() => RockFragment.Emit(this, randomOrientation: true);
    protected override void DropItems() { }
}
