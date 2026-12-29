using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using XSharp.Serialization;

namespace XSharp.Enemies.X1;

/// <summary>X1 USA $83:C5AB..CE02: foot soldier, boarding, occupied armor and stolen-armor gunner.
/// The neutral vehicle lives in Objects.X1; the occupied enemy uses assembly 4F, not X's assembly 4A.</summary>
public class ArmorSoldier : OriginalAnimatedEnemy, IX1LegacyPlacement
{
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(ArmorSoldier), new(EnemyMotion.Stationary,
        Health: 3, Damage: 2), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new { Origin = origin, StartsArmored = (source & 0x80) != 0 }
    };

    public bool StartsArmored
    {
        get => GetConfigurationValue(nameof(StartsArmored), false);
        set => SetConfigurationValue(nameof(StartsArmored), value);
    }

    private void RestorePlacement() =>
        IX1LegacyPlacement.Restore(this, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    void ISerializableListener.OnDeserialized(Serializer serializer) => RestorePlacement();

    public override EnemyDefinition Definition => Data;
    protected override byte NativeDamageCommand => Armored ? (byte) 9 : base.NativeDamageCommand;
    public bool Armored
    {
        get; private set;
    }
    public byte NativeState
    {
        get; private set;
    }
    private byte timer, waitPhase, hurtTimer, deathTimer;
    private bool entering, forcedJump, dying, deathInitialized;
    private short vx, vy, recoil;
    private EntityReference<RideArmor> vehicle;
    [NamedSnapshotOnly] private byte terrainContact, airborne;
    public override bool OwnsWeaponCollisionPass => SpawnOnCameraColumn && Engine.UpdatePlayerPhysicsBeforeActors;
    public override bool UsesInclusiveWeaponContact => true;
    public override byte? X1WeaponResponseRow => hurtTimer == 0 ? (byte) 3 : (byte) 5;
    protected virtual bool StartsAsGunner => false;
    protected override bool UseX1StandardBusterDamage => true;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<RideArmor>();
        Engine.CallPrecacheAction<ArmorSoldierShot>();
        Engine.CallPrecacheAction<ArmorSoldierDebris>();
        Engine.CallPrecacheAction<ArmorSoldierExplosion>();
        PrecacheGreen(Data);
    }
    internal static void PrecacheGreen(EnemyDefinition data)
    {
        Engine.PrecachePalette(data.Key + ".Green",
        NativeRideArmorData.GreenPalette.Select(c => new XSharp.Graphics.Color(c[0], c[1], c[2], c[3])).ToArray());
    }

    protected override void InitializeOriginalControl()
    {
        RestorePlacement();
        entering = true;
        dying = forcedJump = deathInitialized = false;
        timer = waitPhase = hurtTimer = deathTimer = 0;
        terrainContact = airborne = 0;
        vx = vy = recoil = 0;
        vehicle = null;
        Armored = StartsArmored;
        NativeState = Armored ? (byte) 6 : StartsAsGunner ? (byte) 0x14 : (byte) 0;
        Health = Armored ? 16 : 3;
        ContactDamage = Armored ? 1 : 2;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = true;
        FaceToPlayer();
        if (Armored)
            Origin += (0, -16); // $C64B. Boarding later uses its own -8 correction.
        else if (!StartsAsGunner)
        {
            RideArmor armor = Engine.Entities.OfType<RideArmor>().FirstOrDefault(a => (a.Alive || a.Spawning) && !a.MarkedToRemove);
            if (armor != null)
            {
                // The native fixed slot already exists: this event starts occupied instead.
                Armored = true;
                Health = 16;
                ContactDamage = 1;
                NativeState = 6;
                Origin += (0, -16);
            }
            else
            {
                armor = Engine.Entities.Create<RideArmor>(new
                {
                    Origin,
                    NativeEventPlacement = true
                });
                vehicle = armor;
                armor.Spawn();
            }
        }
        SetOriginalAnimation(Armored ? 0 : 0x18);
        if (Engine.CurrentStage == 8)
            PaletteName = Definition.Key + ".Green";
    }
    protected override void ThinkOriginalControl()
    {
        var previous = Origin;
        bool scan = OwnsWeaponCollisionPass;
        if (!scan && !dying)
            AdvanceResponse();

        ThinkNativeState();
        if (dying || MarkedToRemove)
            return;

        // $83:C676 reads one projectile after the action, before recoil and terrain.
        if (scan)
        {
            CheckOriginalWeapons();
            if (dying || MarkedToRemove)
                return;
        }

        bool armed = scan && hurtTimer == 6;
        if (scan)
            AdvanceResponse();
        if (!armed && recoil != 0)
        {
            recoil = (short) (recoil > 0 ? System.Math.Max(0, recoil - 0x40) : System.Math.Min(0, recoil + 0x40));
            if (scan)
                Origin += (FixedSingle.FromSubpixels(recoil), FixedSingle.FromSubpixels(0x40));
            else
            {
                Vector original = Velocity;
                MoveOriginal(recoil, Landed ? (short) 0 : (short) -0x40);
                Velocity = original;
            }
        }
        if (scan)
            ResolveTerrain(previous);
    }

    private void AdvanceResponse()
    {
        if (hurtTimer != 0 && --hurtTimer == 0)
            Invincible = false;
    }

    private bool OnFloor => OwnsWeaponCollisionPass ? (terrainContact & 4) != 0 : Landed;
    private bool AtCeiling => OwnsWeaponCollisionPass ? (terrainContact & 8) != 0 : BlockedUp;
    private bool AtWall => OwnsWeaponCollisionPass ? (terrainContact & 3) != 0 : BlockedLeft || BlockedRight;

    private void MoveSoldier(short horizontal, short upward)
    {
        if (!OwnsWeaponCollisionPass)
        {
            MoveOriginal(horizontal, upward);
            return;
        }
        Velocity = (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
        Origin += Velocity;
    }

    private void ResolveTerrain(Vector previous)
    {
        // $86:CF31 and $86:CF3B have independent terrain and combat extents.
        var terrain = X1EnemyTerrain.Resolve(Origin, unchecked((ushort) previous.X.Floor()),
            unchecked((ushort) previous.Y.Floor()), vy, 0x40, airborne, Direction == Direction.RIGHT,
            Armored ? new(0, 1, 15, 32, 10) : new(0, -2, 7, 20, 8),
            point => CollisionAt(new Vector(point.X, point.Y)));
        terrainContact = terrain.Contact;
        airborne = terrain.Airborne;
        Origin = terrain.Origin;
    }

    private void ThinkNativeState()
    {
        if (dying)
        {
            if (!deathInitialized)
            {
                deathInitialized = true;
                if (Armored)
                    SpawnDestructionDebris();
                return; // $83CAC6: initialization never decrements the delay.
            }
            if (--deathTimer == 0)
            {
                base.OnBroke();
                Kill();
                return;
            }
            if (Armored && (Engine.FrameCounter & 7) == 0)
            {
                byte command = (byte) (0x93 + (Engine.RNG.NextValue() & 3));
                int x = -16 + (Engine.RNG.NextValue() & 31);
                int y = -32 + (Engine.RNG.NextValue() & 63);
                PlayNativeSound(command, "Armor Soldier destruction burst");
                CreateDestructionBurst(new Vector(Origin.X.Floor() + x, Origin.Y.Floor() + y));
            }
            return;
        }
        bool first = entering;
        entering = false;
        bool ended = (OriginalAnimation.Flags & 128) != 0;
        var player = Engine.Player;
        if (player == null)
            return;
        int distance = (player.Origin.X - Origin.X).Abs.Floor();
        switch (NativeState)
        {
            case 0: // $C6EC: alert delay, cancelled when X steals the fixed vehicle.
                if (VehicleTaken())
                    return;
                if (Health < 3)
                {
                    Change(2);
                    return;
                }
                if (first)
                {
                    waitPhase = 0;
                    SetOriginalAnimation(0x18);
                }
                // $C704 tests an unsigned word after adding 96 to the signed pixel offset.
                int offset = player.Origin.X.Floor() - Origin.X.Floor();
                if (waitPhase == 0 && unchecked((ushort) (offset + 96)) < 192)
                {
                    waitPhase = 1;
                    timer = 60;
                }
                else if (waitPhase != 0 && --timer == 0)
                {
                    Change(2);
                    return;
                }
                AdvanceOriginalAnimation();
                break;
            case 2: // $C746: check for a rider only on landing ($C77D).
                RideArmor armor = vehicle;
                if (armor == null || !armor.Alive || armor.MarkedToRemove)
                {
                    Change(0x14);
                    return;
                }
                if (first)
                {
                    Direction = armor.Origin.X.Floor() < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;
                    vx = (short) (Direction.GetHorizontalSignal() * 0x100);
                    vy = 0x500;
                    SetOriginalAnimation(0x1A);
                }
                if (!first && vy <= 0 && OnFloor)
                {
                    if (VehicleTaken())
                        return;
                    if (armor.ConsumeForEnemy())
                    {
                        Armored = true;
                        Health = 16;
                        ContactDamage = 1;
                        Origin += (0, -8);
                        Change(4);
                    }
                    else
                        Change(0x14);
                    return;
                }
                AirMove();
                break;
            case 4: // $C7B0: pilot settles into the cockpit.
                if (first)
                {
                    Direction = Direction.Oposite();
                    SetOriginalAnimation(9);
                }
                if (ended && !first)
                {
                    Change(6);
                    return;
                }
                AdvanceOriginalAnimation();
                break;
            case 6: // $C7D6: idle RNG byte wraps zero to 256 on DEC.
                if (first)
                {
                    timer = (byte) (Engine.RNG.NextValue() & 0x3F);
                    SetOriginalAnimation(0);
                }
                if (--timer == 0)
                {
                    Change(0x0A);
                    return;
                }
                if (!OnFloor)
                {
                    vy = 0;
                    Change(0x16);
                }
                break;
            case 8:
                if (first)
                    SetOriginalAnimation(2);
                if (!first && ended)
                {
                    Change(6);
                    return;
                }
                PunchPlayer();
                AdvanceOriginalAnimation();
                break;
            case 0x0A: // $C82D: face/track, distant dash, shot reaction, close punch.
                if (first)
                    SetOriginalAnimation(1);
                if (!OnFloor)
                {
                    vy = 0;
                    Change(0x16);
                    return;
                }
                FaceToPlayer();
                vx = (short) (Direction.GetHorizontalSignal() * 0x178);
                MoveSoldier(vx, 0);
                if (distance >= 112)
                {
                    Change(0x10);
                    return;
                }
                if (AtWall || ShotThreat(player))
                {
                    forcedJump = AtWall || Origin.Y - player.Origin.Y >= 24;
                    Change(0x0C);
                    return;
                }
                if (distance < 53)
                {
                    Change(8);
                    return;
                }
                AdvanceOriginalAnimation();
                if ((OriginalAnimation.Flags & 3) != 0)
                    PlayNativeSound((byte) (0x38 | (OriginalAnimation.Flags & 3)), "Armored footstep");
                break;
            case 0x0C:
                if (first)
                {
                    if (!forcedJump && (Engine.RNG.NextValue() & 1) == 0)
                        vx = (short) -vx;
                    forcedJump = false;
                    vy = 0x553;
                    PlayNativeSound(0x38, "Armored jump");
                    SetOriginalAnimation(3);
                }
                if (vy < 0 || AtCeiling)
                {
                    Change(0x16);
                    return;
                }
                if (distance < 53)
                {
                    Change(0x0E);
                    return;
                }
                AirMove();
                break;
            case 0x0E:
                if (first)
                    SetOriginalAnimation(5);
                if (AtCeiling)
                    vy = 0;
                if (OnFloor && !first)
                {
                    Change(0x18);
                    return;
                }
                if (!first && ended)
                {
                    NativeState = vy < 0 ? (byte) 0x0C : (byte) 0x16;
                    return;
                }
                PunchPlayer();
                AirMove();
                AdvanceOriginalAnimation();
                break;
            case 0x10:
                if (first)
                {
                    vx = (short) (Direction.GetHorizontalSignal() * 0x400);
                    timer = 64;
                    PlayNativeSound(0x3B, "Armored dash");
                    SetOriginalAnimation(6);
                }
                if (--timer == 0)
                {
                    Change(0x1A);
                    return;
                }
                if (!OnFloor)
                {
                    vy = 0;
                    Change(0x16);
                    return;
                }
                if (AtWall)
                {
                    forcedJump = true;
                    Change(0x0C);
                    return;
                }
                if (distance < 80)
                {
                    Change(0x12);
                    return;
                }
                MoveSoldier(vx, 0);
                AdvanceOriginalAnimation();
                break;
            case 0x12:
                if (first)
                    SetOriginalAnimation(8);
                if (--timer == 0 || AtWall)
                {
                    Change(0x1A);
                    return;
                }
                if (!OnFloor)
                {
                    vy = 0;
                    Change(0x16);
                    return;
                }
                PunchPlayer();
                MoveSoldier(vx, 0);
                AdvanceOriginalAnimation();
                break;
            case 0x14: // $C9E6: gunner waits 60 ticks between complete native shot scripts.
                if (first)
                {
                    waitPhase = 0;
                    SetOriginalAnimation(0x1B);
                    Direction = player.Origin.X.Floor() < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;
                }
                else if (waitPhase != 0)
                {
                    if (--timer != 0)
                        return;
                    waitPhase = 0;
                    SetOriginalAnimation(0x1B);
                    Direction = player.Origin.X.Floor() < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;
                }
                if ((OriginalAnimation.Flags & 64) != 0)
                    FireNativeShot();
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    timer = 60;
                    waitPhase = 1;
                    SetOriginalAnimation(0x18);
                }
                AdvanceOriginalAnimation();
                break;
            case 0x16:
                if (first)
                    SetOriginalAnimation(3);
                if (OnFloor)
                {
                    Change(0x18);
                    return;
                }
                AirMove();
                break;
            case 0x18:
                if (first)
                {
                    vx = vy = 0;
                    PlayNativeSound(0x39, "Armored landing");
                    SetOriginalAnimation(4);
                }
                if (!first && ended)
                {
                    Change(0x0A);
                    return;
                }
                AdvanceOriginalAnimation();
                break;
            case 0x1A:
                if (first)
                {
                    vx = 0;
                    SetOriginalAnimation(7);
                }
                if (!first && ended)
                {
                    Change(0x0A);
                    return;
                }
                AdvanceOriginalAnimation();
                break;
        }
    }
    private bool VehicleTaken()
    {
        if (Engine.Player?.MountedVehicle is RideArmor)
        {
            Change(0x14);
            return true;
        }
        return false;
    }
    private bool ShotThreat(Player player)
    {
        return Origin.Y - player.Origin.Y >= 24 ||
        player.Shooting && player.Direction != Direction;
    }

    private void AirMove()
    {
        vy = (short) System.Math.Max(-0x580, vy - 0x40);
        MoveSoldier(vx, vy);
    }
    private void Change(byte next)
    {
        NativeState = next;
        entering = true;
    }
    private void PunchPlayer()
    {
        if ((OriginalAnimation.Flags & 64) == 0 || Engine.Player is not { } player)
            return;
        var box = NativeRideArmorData.PunchBox((OriginalAnimation.Flags & 48) >> 4, Origin, Direction.GetHorizontalSignal());
        // Mounted pilots are invulnerable; native enemy collision targets their vehicle.
        Sprite victim = player.MountedVehicle ?? player;
        if (box.IsOverlaping(victim.Hitbox))
        {
            var health = victim.Health;
            Hurt(victim, 3);
            if (victim.Health < health)
                PlayNativeSound(0x3C, "Armored punch impact"); // $83CB94.
        }
    }
    private void FireNativeShot()
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return;
        ArmorSoldierShot shot = Engine.Entities.Create<ArmorSoldierShot>(new
        {
            Origin = new Vector(Origin.X.Floor() + Direction.GetHorizontalSignal() * 19, Origin.Y.Floor() - 7),
            Facing = Direction
        });
        shot.Spawn();
    }
    /// <summary>Presentation hook for the original scattered death bursts.</summary>
    protected virtual void CreateDestructionBurst(Vector origin)
    {
        CreateNativeExplosion(origin, false);
    }

    protected override void OnExplode()
    {
        CreateNativeExplosion(Origin, true);
    }

    private void CreateNativeExplosion(Vector origin, bool sound)
    {
        bool nativePlayed = sound && Engine.PlayCommonSound(XSharp.Engine.Players.CommonAudioAction.EnemyExplosion, SoundGame, "Armor Soldier final explosion", GetType().FullName);
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        ArmorSoldierExplosion effect = Engine.Entities.Create<ArmorSoldierExplosion>(new
        {
            Origin = new Vector(origin.X.Floor(), origin.Y.Floor()),
            PlayExplosionSound = sound
        });
        if (sound)
            effect.SetPreparedSound(nativePlayed);
        effect.Spawn();
    }

    private void SpawnDestructionDebris()
    {
        PlayNativeSound(0x21, "Armor Soldier mechanical breakup"); // $83CC52, not the gunner's shot.
        EmitGroup(8, 10, false); // $CC52: ten fragments, selectors 0E..17.
        EmitGroup(18, 2, false); // $CC46: body halves, selectors 1C/1D.
        EmitGroup(14, 8, true); // $CCBD: eight chips, repeating selectors 14..17.
        void EmitGroup(int start, int count, bool chips)
        {
            for (int i = 0; i < count; i++)
            {
                if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
                    break;
                var velocity = NativeRideArmorData.DebrisVelocity(chips, Engine.RNG.NextValue(), Engine.RNG.NextValue());
                ArmorSoldierDebris piece = Engine.Entities.Create<ArmorSoldierDebris>();
                piece.Origin = (Origin.X.Floor(), Origin.Y.Floor());
                piece.Facing = Direction;
                piece.Selector = chips ? 0x14 + ((count - 1 - i) & 3) : start + i >= 18 ? start + i + 10 : start + i + 6;
                piece.NativeVelocityX = velocity.X;
                piece.NativeVelocityY = velocity.Y;
                piece.SourcePalette = PaletteName;
                piece.Spawn();
            }
        }
    }

    protected override bool ResolveOriginalWeapons(Weapon[] shots, bool stopAfterContact) =>
        !dying && Health > 0 && HitFirstX1WeaponPart(shots, 0);

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: < 30 } attack)
        {
            // $86:EF9B returns zero on hits during recoil, except the fatal column.
            if (hurtTimer != 0 && attack.NativeWeaponIndex != 27)
                return 0;
            return X1EnemyDamageData.Standard[attack.NativeWeaponIndex];
        }
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (hurtTimer == 0 || !Invincible || dying || attacker is not INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: 27 })
            return base.OnTakeDamage(attacker, ref damage);
        Invincible = false;
        bool hit = base.OnTakeDamage(attacker, ref damage);
        Invincible = true;
        return hit;
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (!Armored || Health <= 0 || damage <= 0)
            return;
        hurtTimer = 6;
        Invincible = true;
        int sign = attacker.Origin.X < Origin.X ? 1 : -1;
        if (attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1 })
            sign = attacker.Velocity.X != 0 ? attacker.Velocity.X > 0 ? 1 : -1
                : attacker.PixelOrigin.X < PixelOrigin.X ? 1 : -1;
        recoil = (short) (System.Math.Min(damage.Ceil(), 7) * 256 * sign);
        base.OnDamaged(attacker, damage);
    }

    protected override bool OnBreak()
    {
        if (!dying)
        {
            dying = true;
            deathTimer = Armored ? (byte) 30 : (byte) 1;
            Invincible = true;
            Visible = false;
            ContactDamage = 0;
        }
        return false; // The native death controller owns the delay and never releases another pilot.
    }
    public override FixedSingle GetGravity()
    {
        return FixedSingle.FromSubpixels(0x40);
    }

    protected override Box GetHitbox()
    {
        return Armored ? new Box((1, -2), (-8, -36), (8, 36)) : new Box(-7, -20, 14, 40);
    }

    protected override Box GetCollisionBox()
    {
        return GetHitbox();
    }
}

/// <summary>Enemy projectile 15, X1 USA $81:B379..B3D8. Assembly 4F selector 19 is the 8x8 orb.</summary>
internal sealed class ArmorSoldierShot : OriginalAnimatedEnemy
{
    public ArmorSoldierShot()
    {
    }
    public override EnemyDefinition Definition => ArmorSoldier.Data;
    public Direction Facing
    {
        get; set;
    }
    private byte remaining;
    [Precache]
    internal static void Precache()
    {
    }
    protected override void InitializeOriginalControl()
    {
        Direction = Facing;
        Velocity = new Vector(Direction.GetHorizontalSignal() * 3, 0);
        remaining = 42;
        Health = 1;
        ContactDamage = 1;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(0x19);
    }
    protected override void ThinkOriginalControl()
    {
        if (--remaining == 0)
        {
            Kill();
            return;
        }
        MoveOriginal((short) (Direction.GetHorizontalSignal() * 0x300), 0);
    }
    protected override Box GetHitbox()
    {
        return new(-5, -4, 10, 8); // $86:C2CD
    }

    protected override void OnContactDamage(Player player)
    {
        base.OnContactDamage(player);
        Kill();
    }
    protected override void OnTouching(Entity entity)
    {
        if (entity is RideArmor { Rider: not null } armor)
        {
            Hurt(armor, ContactDamage);
            Kill();
        }
        base.OnTouching(entity);
    }
}
