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
public sealed class Blecker : ContentEnemy, IPlayerSolidContactSource
{
    public static EnemyDefinition Data { get; } = new(typeof(Blecker),
        new(EnemyMotion.Drop, EnemyAttack.Aimed, Health: 18, Damage: 2, Speed: 0, Period: 60, Solid: true),
        nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override byte? OriginalObjectPalette => objectPalette;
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
    [XSharp.Serialization.NamedSnapshotOnly] private byte objectPalette = 7;
    [XSharp.Serialization.NamedSnapshotOnly] private Direction contact;
    [XSharp.Serialization.NamedSnapshotOnly] private Direction wall;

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
        // $03:A65E saves the loaded attributes once. Load set 8 puts
        // the same $E2 colors in row 6 ($2A:B922) instead of row 7.
        objectPalette = Engine.ObjectTile == 8 ? (byte)6 : (byte)7;
        Reload = cadence = animationTicks = 0;
        contact = wall = Direction.NONE;
        Velocity = Vector.NULL_VECTOR;
        Direction = Direction.LEFT;
        HitResponse = HitResponse.IGNORE;
        Pose(3);
    }

    protected override void OnBroke()
    {
        // $03:A7A0 enters $00:DB5C and leaves the event consumed.
        // Offscreen retirement ($03:A7A4 -> $00:DB4B) rearms the row.
        Unplace();
        base.OnBroke();
    }

    private void Pose(int frame)
    {
        BodyFrame = frame;
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }

    public PlayerSolidContact GetPlayerSolidContact(Player player) => new(contact, wall);

    void IPlayerSolidContactSource.AddResolvedSolids(Player player, EntitySet<Sprite> solids)
    {
        // In the player-first dispatcher the block tests the integrated
        // position. Keep the ordinary solid for other sprites.
        if (Engine.UpdatePlayerPhysicsBeforeActors && Phase is BleckerPhase.Suspended or BleckerPhase.Releasing)
            solids.Add(this);
    }

    private void ResolveSuspendedContact()
    {
        var player = Engine.Player;
        contact = X2MovingSolid.Probe(player, Origin, 16, 16, out var correction, out _);
        if (contact != Direction.NONE)
            player.Origin += correction;

        // $03:A82C substitutes $D036 for $D022 even on an ordinary miss.
        // Only the overlap and its sign matter. No second correction.
        if (X2MovingSolid.Probe(player, Origin, 24, 16, out _, out _) != Direction.NONE)
            wall = player.Origin.X.Floor() > Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;
    }

    protected override void UpdateController()
    {
        contact = wall = Direction.NONE;
        bool alarm = releasePending || AlarmActive || BleckerSpotlight.AlarmRaised(Engine);
        releasePending = false;
        switch (Phase)
        {
            case BleckerPhase.Suspended:
                ResolveSuspendedContact();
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
                AdvanceFall();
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

    private void AdvanceFall()
    {
        Velocity = (0, Velocity.Y + FixedSingle.FromSubpixels(64));
        if (NoClip || !CheckCollisionWithWorld)
        {
            base.DoPhysics();
            return;
        }

        // $03:A707 integrates first. $08:CD5E starts with the center of
        // the $D022 terrain box, then probes its two horizontal edges.
        // A ceiling correction changes the integer Y but keeps the impulse.
        Vector moved = Origin + Velocity;
        int y = moved.Y.Floor();
        bool upward = Velocity.Y < 0;
        // +$2F stays clear, extending all three floor probes by four.
        int probeY = y + (upward ? -16 : 20);
        ReadOnlySpan<int> offsets = [0, -16, 16];
        foreach (int offset in offsets)
        {
            Vector probe = (moved.X.Floor() + offset, probeY);
            var collision = Engine.World.ForegroundLayout.GetMapFrom(probe + Consts.WORLD_OFFSET)?.CollisionData;
            if (collision is null or CollisionData.NONE)
                continue;
            if (collision != CollisionData.SOLID)
            {
                // Retain the general sweep for custom slopes and materials.
                base.DoPhysics();
                return;
            }

            // $08:D0DC and $08:D242 both preserve the subpixel fraction.
            PlaceWithoutCollision(moved);
            Origin += (0, (probeY & ~15) + (upward ? 32 : -17) - y);
            if (!upward)
            {
                OnLanded();
                WasLanded = true;
            }
            return;
        }
        PlaceWithoutCollision(moved);
    }

    public override bool Landed => Phase is BleckerPhase.Opening or BleckerPhase.Firing || base.Landed;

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
        var row = X2CommonDamage.ClassThree;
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
