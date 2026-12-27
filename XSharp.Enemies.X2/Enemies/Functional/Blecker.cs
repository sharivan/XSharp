using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

public enum BleckerPhase
{
    Suspended, Releasing, Falling, Opening, Firing
}

/// <summary>X2 event 37, assembly 53. The room alarm releases the solid block and accelerates later reloads.</summary>
public sealed class Blecker : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Blecker),
        new(EnemyMotion.Drop, EnemyAttack.Aimed, Health: 18, Damage: 2, Speed: 0, Period: 60, Solid: true),
        nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override byte? OriginalObjectPalette => 7;
    public override bool UsesGenericController => false;
    public override int ControllerAge => (int) FrameCounter;

    public BleckerPhase Phase { get; private set; }
    public int BodyFrame { get; private set; }
    public int Reload { get; private set; }

    // The searchlight writes $1F57 independently of the enemy. A pulse lasts one
    // controller update. A stage can also hold the alarm high across updates.
    public bool AlarmActive { get; set; }
    private bool releasePending;
    private int cadence, animationTicks;

    public void SignalRelease() => releasePending = true;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Overlay-5B");
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Phase = BleckerPhase.Suspended;
        Reload = cadence = animationTicks = 0;
        Velocity = Vector.NULL_VECTOR;
        Direction = Direction.LEFT;
        HitResponse = HitResponse.IGNORE;
        Pose(3);
    }

    private void Pose(int frame)
    {
        BodyFrame = frame;
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }

    protected override void UpdateController()
    {
        bool alarm = releasePending || AlarmActive || BleckerSpotlight.AlarmRaised(Engine);
        releasePending = false;
        switch (Phase)
        {
            case BleckerPhase.Suspended:
                if (alarm)
                    Phase = BleckerPhase.Releasing;
                break;

            case BleckerPhase.Releasing:
                // $03:A6EB stores the launch velocity without advancing the body.
                CollisionData = CollisionData.NONE;
                HitResponse = HitResponse.ACCEPT;
                Phase = BleckerPhase.Falling;
                Velocity = (0, -2);
                break;

            case BleckerPhase.Falling:
                Velocity = (0, Velocity.Y + FixedSingle.FromSubpixels(64));
                base.DoPhysics();
                break;

            case BleckerPhase.Opening:
                AdvanceOpening();
                break;

            case BleckerPhase.Firing:
                if (alarm && cadence < 3)
                    cadence++;
                if (Reload == 0)
                {
                    // $06:D040. The reload update does not tick the animation.
                    Reload = 60 - 10 * cadence;
                    break;
                }
                animationTicks = (animationTicks + 1) % 12;
                Pose((11 + animationTicks / 2) % 14);
                if (--Reload == 0 && Engine.Player is { } player)
                    Fire(player.PixelOrigin);
                break;
        }
    }

    protected override void OnLanded()
    {
        base.OnLanded();
        if (Phase != BleckerPhase.Falling)
            return;

        PlayNativeSound(0x33, "Blecker landing impact");
        Phase = BleckerPhase.Opening;
        animationTicks = 0;
        Pose(3);
    }

    private void AdvanceOpening()
    {
        // Assembly 53 script 1. Selecting its terminal marker immediately
        // switches to script 2, so the marker's own duration is never spent.
        int t = ++animationTicks;
        if (t < 37)
        {
            Pose(t < 14 ? 3 : t < 29 ? 4 + (t - 14) / 3 : t < 33 ? 9 : 10);
            return;
        }
        Phase = BleckerPhase.Firing;
        animationTicks = 0;
        Pose(11);
    }

    protected override void OnContactDamage(Player player)
    {
        if (Phase is not (BleckerPhase.Suspended or BleckerPhase.Releasing))
            base.OnContactDamage(player);
    }

    // $06:D022 is both the suspended receiver and the terrain probe used
    // during the fall. $06:D02C replaces the receiver at bottom contact.
    protected override Box GetHitbox() => Phase is BleckerPhase.Opening or BleckerPhase.Firing
        ? new(-15, -12, 30, 28) : new(-16, -16, 32, 32);
    protected override Box GetCollisionBox() => new(-16, -16, 32, 32);
    public override FixedSingle GetGravity() => 0;
    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) => Velocity;
    protected override void DoPhysics() { }

    public override bool ReflectCrystalHunter => true;

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        // $00:DA22 initializes receiver row 3 ($06:F4C8). Crystal Hunter
        // reflection is handled separately by Enemy.OnTakeDamage.
        ReadOnlySpan<byte> row =
        [
            3, 5, 10, 8, 48, 4, 5, 128, 2, 15, 25, 4, 5, 5, 5, 48, 3, 5, 30,
            50, 1, 1, 5, 1, 15, 16, 32, 15, 5, 10, 15, 30, 30, 10, 30, 1, 7, 127
        ];
        if (attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2 } native
            && native.NativeWeaponIndex < row.Length && row[native.NativeWeaponIndex] < 128)
            return (FixedSingle) row[native.NativeWeaponIndex];
        return base.GetWeaponDamage(attacker, damage);
    }

    // Projectile 1B selects $06:D03B at $03:A7D3. Its centered contact
    // radii are six pixels even though each visible spin frame is 16x16.
    protected override Box GetProjectileHitbox(EnemyFrame frame) => new(-6, -6, 12, 12);

    protected override void Fire(Vector target)
    {
        PlayNativeSound(0x7C, "Blecker projectile shot", context: "Overlay-5B");
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return;

        Vector muzzle = PixelOrigin + (0, -20);
        int angle = NativeAim32.Select((ushort) muzzle.X.Floor(), (ushort) muzzle.Y.Floor(),
            (ushort) target.X.Floor(), (ushort) target.Y.Floor(), DecodeOctant);
        // PostSpawn reapplies creation parameters. Set persistent contact and
        // the 45-tick lifetime here so the aimed profile cannot reset them.
        EnemyShot shot = Engine.Entities.Create<EnemyShot>(new
        {
            Origin = muzzle,
            LaunchVelocity = new Vector(FixedSingle.FromSubpixels(Component(angle)), FixedSingle.FromSubpixels(-Component(angle + 8))),
            Source = Engine.Entities.GetReferenceTo<ContentEnemy>(this),
            Acceleration = (FixedSingle) 0,
            Returning = false,
            Beam = true
        });
        shot.Configure(this);
        shot.PostThinkEvent += AnimateShot;
        shot.Spawn();
    }

    // $06:B04F expands each four-step octant into clockwise headings from up.
    private static byte DecodeOctant(int index)
    {
        int angle = index & 7;
        if ((index & 8) != 0)
            angle = 8 - angle;
        if ((index & 16) != 0)
            angle = 16 - angle;
        return (byte) (((index & 32) != 0 ? -angle : angle) & 31);
    }

    private static int Component(int angle)
    {
        // First quadrant of $06:F324. $03:A817 adds an arithmetic half to
        // the signed component, so negative odd speeds round toward -infinity.
        ReadOnlySpan<short> quadrant = [0, 99, 195, 284, 361, 425, 472, 501, 512];
        int phase = angle & 15;
        int speed = quadrant[phase > 8 ? 16 - phase : phase];
        if ((angle & 16) != 0)
            speed = -speed;
        return speed + (speed >> 1);
    }

    private static void AnimateShot(Entity entity)
    {
        var shot = (EnemyShot) entity;
        if (shot.MarkedToRemove)
            return;
        // Script 3 visits each shot frame for one tick. The shared sequence
        // repeats its entries, so use the first index of each frame group.
        int stride = shot.SpriteSheet.GetFrameSequence("Shot").Count / Data.Art.Shot.Length;
        int age = (int) shot.FrameCounter;
        shot.SetCurrentAnimationByName("Shot", (age & 3) * stride);
        shot.Animating = false;
        shot.Visible = 45 - age >= 20 || (Engine.FrameCounter & 1) != 0;
    }
}
