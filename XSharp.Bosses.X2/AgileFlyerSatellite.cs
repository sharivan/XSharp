using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

public enum AgileSatellitePhase { Preparing, Waiting, Flying, Breaking, Release }

/// <summary>$29:B5A3. A $5D actor waits for the marked projectile to
/// publish a position and velocity. It is a separate weapon receiver.</summary>
public sealed class AgileFlyerSatellite : Enemy
{
    private EntityReference<AgileFlyer>? owner;
    private Vector fraction;
    private int cycle, startup, horizontal, vertical;

    public AgileFlyer? Owner => owner?.Target;
    public ushort NativeSlot { get; private set; }
    public AgileSatellitePhase Phase { get; private set; }
    public int FlightStep { get; private set; }
    protected override byte? OriginalObjectQueue => 2;
    public override byte? OriginalObjectPriority => FlightStep < 4 ? (byte)2 : (byte)3;
    public override byte? OriginalObjectPalette => 4;
    protected override int? ObjectSubmissionIndex => NativeSlot == 0 ? null : NativeSlot;
    public int ScaleFrame { get; private set; }
    public int BurstTimer { get; private set; }
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X2;

    [Precache]
    internal static void Precache() { }

    internal bool Reserve(AgileFlyer body)
    {
        if (!X2FortressSlots.ReserveActor(Engine, this, out var slot)) return false;
        NativeSlot = slot.Address;
        owner = Engine.Entities.GetReferenceTo(body);
        fraction = slot.ApplyFractions(Vector.NULL_VECTOR);
        Origin = body.PixelOrigin + fraction;
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        if (Engine.GetSpriteSheetByName(AgileFlyerArt.Satellite) == null) return;
        SpriteSheetName = AgileFlyerArt.Satellite;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        HitResponse = HitResponse.IGNORE;
        InitializeHealth(1);
        ContactDamage = 6;
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => new(-24, -24, 48, 48);
    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Phase != AgileSatellitePhase.Flying || FlightStep < 4) return false;
        // The only reflecting entry of row $0C is column zero. All
        // other positive contacts are lethal to this one-HP receiver.
        if (attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true,
            WeaponGame: OriginalGame.X2, NativeWeaponIndex: 0 })
        {
            if (attacker is Weapon weapon)
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    internal void Visit(AgileFlyer body, Player player)
    {
        if (MarkedToRemove || (!Alive && !Spawning)) return;
        var control = body.Control;
        if (control.Phase != AgileFlyerPhase.Active)
        {
            Kill();
            return;
        }
        switch (Phase)
        {
            case AgileSatellitePhase.Preparing:
                if (++startup == 4)
                {
                    control.Handshake = 1;
                    Phase = AgileSatellitePhase.Waiting;
                }
                cycle = (cycle + 1) % 3;
                return;
            case AgileSatellitePhase.Waiting:
                if (control.Handshake != 0) return;
                horizontal = control.PublishedSpeed << 8;
                PlaceWithoutCollision(new Vector(control.PublishedX + (horizontal < 0 ? -8 : 8),
                    control.PublishedY) + fraction);
                Velocity = (control.PublishedSpeed, 0);
                Phase = AgileSatellitePhase.Flying;
                return;
            case AgileSatellitePhase.Flying:
                Fly(body, player);
                cycle = (cycle + 1) % 3;
                if (CurrentAnimation != null) SetCurrentAnimationByName("Original", ScaleFrame);
                Visible = CurrentAnimation != null;
                Animating = false;
                return;
            case AgileSatellitePhase.Breaking:
                Visible = false;
                AgileFlyerBurst.Request(body, PixelOrigin);
                if (--BurstTimer == 0) Phase = AgileSatellitePhase.Release;
                return;
            case AgileSatellitePhase.Release:
                control.Handshake = -1;
                Kill();
                return;
        }
    }

    private void Fly(AgileFlyer body, Player player)
    {
        bool approach = FlightStep < 4;
        horizontal += (horizontal < 0 ? -16 : 16) * (approach ? -1 : 1);
        if (!approach) vertical += 16;
        Velocity = (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(vertical));
        PlaceWithoutCollision(Origin + Velocity);
        switch (FlightStep)
        {
            case 0:
                if (cycle == 0 && ++ScaleFrame == 8) FlightStep = 2;
                return;
            case 2:
                if (cycle == 0)
                {
                    body.StartShock();
                    body.PlayCue(0x73);
                    FlightStep = 4;
                    // $29:B684 sets the OBJ priority bits without changing +$12.
                    Layer = 1;
                    HitResponse = HitResponse.ACCEPT;
                }
                return;
            case 4:
                if (cycle == 0 && ++ScaleFrame == 11) FlightStep = 6;
                break;
            case 6:
                if (AgileFlyerShot.Outside(Origin))
                {
                    Phase = AgileSatellitePhase.Release;
                    return;
                }
                break;
        }

        int previous = player.Health.Floor();
        var target = player.MountedVehicle ?? player;
        if (!player.NoClip && IntersectsHitboxes(target)) Hurt(target, 6);
        if (player.Health.Floor() >= previous)
        {
            CheckOriginalWeapons(stopAfterContact: true);
            if (Health > 0) return;
        }
        HitResponse = HitResponse.IGNORE;
        Phase = AgileSatellitePhase.Breaking;
        BurstTimer = 45;
    }
}

/// <summary>$1818 effect $10/$2A. Consume a sound draw even when
/// allocation fails. Position draws belong to the successful path.</summary>
public sealed class AgileFlyerBurst : Sprite
{
    private int age;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    [Precache]
    internal static void Precache() { }

    internal static void Request(AgileFlyer body, Vector origin)
    {
        ReadOnlySpan<byte> sounds = [36, 37, 38, 39, 40, 41, 35, 41];
        body.PlayCue(sounds[MagnaCentipede.Draw() & 7]);
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<AgileFlyerBurst>(out var created)) return;
        var effect = created.Target;
        if (!pool.TryReserveUntilDeath(effect, out var slot))
            throw new InvalidOperationException("The checked Agile Flyer effect slot became unavailable.");
        effect.Origin = slot.ApplyFractions(origin + (Offset(), Offset()));
        effect.Spawn();
    }

    private static int Offset()
    {
        int draw = MagnaCentipede.Draw();
        int amount = draw >> 1 & 31;
        return (draw & 1) == 0 ? amount : -amount;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        if (Engine.GetSpriteSheetByName(AgileFlyerArt.Split) == null) return;
        SpriteSheetName = AgileFlyerArt.Split;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = Direction.LEFT;
        KillOnOffscreen = Animating = Visible = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        age = 0;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void OnThink()
    {
        base.OnThink();
        if (age >= 11) { Kill(); return; }
        int pose = age++ switch { < 4 => 17, < 7 => 18, < 9 => 19, 9 => 20, _ => 21 };
        if (CurrentAnimation != null) SetCurrentAnimationByName("Original", pose);
        Visible = CurrentAnimation != null;
        Animating = false;
    }
}
