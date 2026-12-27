using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

public enum SergesTankPartKind { Support, Hull, Cannon, Tread, Cabin }

/// <summary>One allocated record. The pilot drives these parts in pass order,
/// including invisible collision receivers behind the moving background.</summary>
public sealed class SergesTankPart : Enemy, IPlayerSolidContactSource
{
    private EntityReference<SergesTank>? owner;
    public SergesTank? Owner => owner?.Target;
    public SergesTankPartKind Kind { get; private set; }
    public int Ordinal { get; private set; }
    public ushort NativeSlot { get; private set; }
    public SergesTankSupportControl? Support { get; private set; }
    public int Sweep { get; private set; }
    private int wait, command = -1, age;
    private Vector fraction;
    private Direction contact, wall;

    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X2;

    [Precache]
    internal static void Precache() { }

    internal void Attach(SergesTank tank, int part)
    {
        owner = Engine.Entities.GetReferenceTo(tank);
        (Kind, Ordinal) = part switch
        {
            < 4 => (SergesTankPartKind.Support, part),
            4 => (SergesTankPartKind.Hull, 0),
            <= 8 => (SergesTankPartKind.Cannon, part - 5),
            9 or 10 => (SergesTankPartKind.Tread, part - 9),
            12 => (SergesTankPartKind.Cabin, 0),
            _ => throw new ArgumentOutOfRangeException(nameof(part))
        };
        Origin = tank.Origin;
    }

    internal bool Reserve()
    {
        SnesObjectSlot slot;
        if (Kind == SergesTankPartKind.Support)
        {
            var slots = SnesObjectPoolController.GetOrCreate(Engine, 0x1518, 48, 16);
            if (!slots.TryReserveUntilDeath(this, out slot)) return false;
            Support = new(Ordinal, slot.ApplyFractions(Vector.NULL_VECTOR));
            Origin = Support.Position;
        }
        else if (!X2FortressSlots.ReserveActor(Engine, this, out slot)) return false;
        NativeSlot = slot.Address;
        fraction = slot.ApplyFractions(Vector.NULL_VECTOR);
        if (Kind == SergesTankPartKind.Hull)
        {
            Owner!.Control.SetHullFraction(fraction.X.RawValue >> 8);
            fraction = (0, fraction.Y);
        }
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = SergesTankArt.Equipment;
        SetAnimationNames(SergesTankArt.Sequence);
        InitialAnimationName = SergesTankArt.Sequence;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        Visible = Animating = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        InitializeHealth(Kind switch { SergesTankPartKind.Cannon => 32, SergesTankPartKind.Hull => 127, _ => 4 });
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => Kind switch
    {
        SergesTankPartKind.Cannon => new(-10, -10, 20, 20),
        SergesTankPartKind.Cabin => new(-17, -14, 34, 28),
        SergesTankPartKind.Hull => Owner?.Control.Signal == 3 ? new(-8, -80, 32, 160) : new(-24, -80, 48, 160),
        SergesTankPartKind.Support => new(-16, -10, 32, 20),
        _ => Box.EMPTY_BOX
    };

    public PlayerSolidContact GetPlayerSolidContact(Player player) => new(contact, wall)
    {
        CarriesUp = contact == Direction.DOWN && Velocity.Y < 0
    };

    public void AddResolvedSolids(Player player, EntitySet<Sprite> solids)
    {
        if (CollisionData == CollisionData.SOLID && Engine.UpdatePlayerPhysicsBeforeActors)
            solids.Add(this);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Health <= 0) return false;
        if (AcceptShots && SergesTankContact.Response(0x1D, attacker) == 0x80)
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

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && SergesTankContact.Response(0x1D, attacker) is byte code
            ? code : base.GetWeaponDamage(attacker, damage);

    private void Present(int script, int elapsed)
    {
        Visible = true;
        SetCurrentAnimationByName(SergesTankArt.Sequence, SergesTankArt.Pose(script, elapsed));
        Animating = false;
    }

    internal void AdvanceSupport(SergesTank tank, Player player)
    {
        if (!Alive || MarkedToRemove || Support is not { } movement) return;
        var previous = movement.State;
        bool carrying = previous != SergesTankSupportState.Falling;
        CollisionData = carrying ? CollisionData.SOLID : CollisionData.NONE;
        contact = wall = Direction.NONE;
        if (carrying)
        {
            contact = X2MovingSolid.Probe(player, Origin, 16, 10, out var correction, out wall);
            if (contact != Direction.NONE) player.Origin += correction;
        }
        var c = tank.Control;
        movement.Advance(c.HullX, c.Signal, c.Health != 0);
        if (movement.State == SergesTankSupportState.Retired)
        {
            Explosion(movement.Position.RoundToFloor());
            Kill();
            return;
        }
        var next = movement.Position;
        var delta = next.RoundToFloor() - PixelOrigin;
        Velocity = next - Origin;
        PlaceWithoutCollision(next);
        if (contact == Direction.DOWN)
        {
            player.Origin += delta;
            if (previous != SergesTankSupportState.Approach) tank.PinCamera();
        }
        Present(10, movement.Age);
    }

    internal void AdvanceBody(SergesTank tank, Player player)
    {
        if (!Alive || MarkedToRemove) return;
        var c = tank.Control;
        Vector hull = new(c.HullX, c.HullY);
        switch (Kind)
        {
            case SergesTankPartKind.Hull:
                PlaceWithoutCollision(new Vector(FixedSingle.FromSubpixels(c.HullX256), c.HullY) + fraction);
                if (c.Signal == 0) break;
                if (c.Signal == 3)
                {
                    // $06:DB8B is a wide, low rider strip, independent of the damage receiver.
                    contact = X2MovingSolid.Probe(player, hull + (0, 84), 53, 8, out var correction, out wall);
                    if (contact != Direction.NONE) player.Origin += correction;
                }
                if (c.PilotLanded)
                {
                    HitResponse = HitResponse.IGNORE;
                    ContactDamage = 0;
                    break;
                }
                HitResponse = HitResponse.REFLECT;
                Receive(player);
                break;
            case SergesTankPartKind.Cannon:
                AdvanceCannon(tank, player);
                break;
            case SergesTankPartKind.Tread:
                if (c.PilotLanded)
                {
                    Kill();
                    break;
                }
                PlaceWithoutCollision(hull + (6, 90) + fraction);
                if (c.TreadsMoving) age++;
                Present(19 + Ordinal, age);
                break;
            case SergesTankPartKind.Cabin:
                PlaceWithoutCollision(tank.PixelOrigin + fraction);
                if (command != c.CabinCommand)
                {
                    command = c.CabinCommand;
                    age = 0;
                }
                Present(command switch { 0 => 3, 2 => 4, 4 => 0, 6 => 1, 8 => 2, _ => 26 }, ++age);
                HitResponse = HitResponse.REFLECT;
                Receive(player);
                break;
        }
    }

    private void Receive(Player player)
    {
        ContactDamage = 4;
        if (IntersectsHitboxes(player)) Hurt(player, ContactDamage);
        CheckOriginalWeapons();
    }

    private void AdvanceCannon(SergesTank tank, Player player)
    {
        var c = tank.Control;
        int x = c.HullX - 48;
        if (wait > 0)
        {
            wait--;
            return;
        }
        if (Sweep > 0)
        {
            PlaceWithoutCollision((x, Origin.Y));
            if (--Sweep == 0)
            {
                for (int i = 0; i < 5; i++) Pair(x, 424 - i * 32);
                c.FinishSweep();
                Kill();
            }
            else if ((Sweep & 7) == 0)
            {
                SergesTankFragment.Scatter(tank, PixelOrigin, [0x2C, 0x2D, 0x2E]);
                Pair(x, Origin.Y.Floor());
                PlaceWithoutCollision(Origin - (0, 16));
            }
            return;
        }
        if (Health <= 0)
        {
            // The hit visit can still act on an already-published request.
            // The break dispatcher is separate and edits the gun page once.
            HitResponse = HitResponse.IGNORE;
            ContactDamage = 0;
            Explosion(PixelOrigin);
            SergesTankFragment.Scatter(tank, PixelOrigin, [0x27, 0x27, 0x27, 0x27, 0x27, 0x27]);
            SergesTankArt.Patch(Engine, Ordinal);
            bool last = c.Remaining == 1;
            c.BreakGun(Ordinal);
            if (!last)
            {
                Kill();
                return;
            }
            PlaceWithoutCollision((x, 416));
            Sweep = 72;
            wait = 30;
            return;
        }
        PlaceWithoutCollision(new Vector(x, c.HullY - 56 + 40 * Ordinal) + fraction);
        HitResponse = c.Signal == 0 ? HitResponse.REFLECT : HitResponse.ACCEPT;
        Receive(player);
        if (c.ConsumeRequest(Ordinal) && SergesTankShot.Launch(tank, Ordinal * 2, PixelOrigin))
            tank.PlayCue((byte)(0x70 + Ordinal));
    }

    private static void Pair(int x, int y)
    {
        Explosion((x, y));
        Explosion((x + 16, y));
    }

    internal static void Explosion(Vector point) =>
        Engine.SpawnExplosion(point, ExplosionEffectSound.NONE, OriginalGame.X2);
}
