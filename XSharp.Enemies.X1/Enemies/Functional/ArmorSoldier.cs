using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;

namespace XSharp.Enemies.X1;

/// <summary>X1 USA $83:C5AB..CE02: foot soldier, boarding, occupied armor and stolen-armor gunner.
/// The neutral vehicle lives in Objects.X1; the occupied enemy uses assembly 4F, not X's assembly 4A.</summary>
public class ArmorSoldier : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(ArmorSoldier), new(EnemyMotion.Stationary,
        Health: 3, Damage: 2), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    protected override byte NativeDamageCommand => Armored ? (byte)9 : base.NativeDamageCommand;
    public bool Armored { get; private set; }
    public byte NativeState => state;
    private byte state, timer, waitPhase, hurtTimer, deathTimer;
    private bool entering, forcedJump, dying;
    private short vx, vy, recoil;
    private EntityReference<RideArmor> vehicle;
    protected virtual bool StartsAsGunner => false;
    protected override bool UseX1StandardBusterDamage => true;

    [Precache] internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<RideArmor>();
        Engine.CallPrecacheAction<ArmorSoldierShot>();
        PrecacheGreen(Data);
    }
    internal static void PrecacheGreen(EnemyDefinition data) => Engine.PrecachePalette(data.Key + ".Green",
        NativeRideArmorData.GreenPalette.Select(c => new XSharp.Graphics.Color(c[0], c[1], c[2], c[3])).ToArray());
    protected override void InitializeOriginalControl()
    {
        entering = true; dying = forcedJump = false; timer = waitPhase = hurtTimer = deathTimer = 0;
        vx = vy = recoil = 0; vehicle = null; Armored = (Subtype & 0x80) != 0;
        state = Armored ? (byte)6 : StartsAsGunner ? (byte)0x14 : (byte)0;
        Health = Armored ? 16 : 3; ContactDamage = Armored ? 1 : 2;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = true;
        FaceToPlayer();
        if (Armored) Origin += (0, -16); // $C64B. Boarding later uses its own -8 correction.
        else if (!StartsAsGunner)
        {
            RideArmor armor = Engine.Entities.OfType<RideArmor>().FirstOrDefault(a => (a.Alive || a.Spawning) && !a.MarkedToRemove);
            if (armor != null)
            {
                // The native fixed slot already exists: this event starts occupied instead.
                Armored = true; Health = 16; ContactDamage = 1; state = 6; Origin += (0, -16);
            }
            else
            {
                armor = Engine.Entities.Create<RideArmor>(new { Origin, NativeEventPlacement = true });
                vehicle = armor; armor.Spawn();
            }
        }
        SetOriginalAnimation(Armored ? 0 : 0x18);
        if (Engine.CurrentStage == 8) PaletteName = Definition.Key + ".Green";
    }
    protected override void ThinkOriginalControl()
    {
        ThinkNativeState();
        // $CBB2 runs after the AI, so recoil must not freeze its timers/animation.
        if (!dying && recoil != 0)
        {
            recoil = (short)(recoil > 0 ? System.Math.Max(0, recoil - 0x40) : System.Math.Min(0, recoil + 0x40));
            Vector original = Velocity;
            MoveOriginal(recoil, Landed ? (short)0 : (short)-0x40);
            Velocity = original;
        }
    }
    private void ThinkNativeState()
    {
        if (dying)
        {
            if (--deathTimer == 0) { base.OnBroke(); Kill(); }
            return;
        }
        if (hurtTimer != 0) { hurtTimer--; Invincible = hurtTimer != 0; }
        bool first = entering; entering = false;
        bool ended = (OriginalAnimation.Flags & 128) != 0;
        var player = Engine.Player;
        if (player == null) return;
        int distance = (player.Origin.X - Origin.X).Abs.Floor();
        switch (state)
        {
            case 0: // $C6EC: alert delay, cancelled when X steals the fixed vehicle.
                if (VehicleTaken()) return;
                if (Health < 3) { Change(2); return; }
                if (first) { waitPhase = 0; SetOriginalAnimation(0x18); }
                if (waitPhase == 0 && distance < 96) { waitPhase = 1; timer = 60; }
                else if (waitPhase != 0 && --timer == 0) { Change(2); return; }
                AdvanceOriginalAnimation(); break;
            case 2: // $C746: jump into the vehicle, unless X got there first.
                if (VehicleTaken()) return;
                RideArmor armor = vehicle;
                if (armor == null || !armor.Alive || armor.MarkedToRemove) { Change(0x14); return; }
                if (first)
                {
                    Direction = armor.Origin.X < Origin.X ? Direction.LEFT : Direction.RIGHT;
                    vx = (short)(Direction.GetHorizontalSignal() * 0x100); vy = 0x500;
                    SetOriginalAnimation(0x1A);
                }
                if (!first && vy <= 0 && Landed)
                {
                    if (armor.ConsumeForEnemy())
                    {
                        Armored = true; Health = 16; ContactDamage = 1; Origin += (0, -8); Change(4);
                    }
                    else Change(0x14);
                    return;
                }
                AirMove(); break;
            case 4: // $C7B0: pilot settles into the cockpit.
                if (first) { Direction = Direction.Oposite(); SetOriginalAnimation(9); }
                if (ended && !first) { Change(6); return; }
                AdvanceOriginalAnimation(); break;
            case 6: // $C7D6: idle RNG byte wraps zero to 256 on DEC.
                if (first) { timer = (byte)(Engine.RNG.NextValue() & 0x3F); SetOriginalAnimation(0); }
                if (--timer == 0) { Change(0x0A); return; }
                if (!Landed) { vy = 0; Change(0x16); }
                break;
            case 8:
                if (first) SetOriginalAnimation(2);
                if (!first && ended) { Change(6); return; }
                PunchPlayer(); AdvanceOriginalAnimation(); break;
            case 0x0A: // $C82D: face/track, distant dash, shot reaction, close punch.
                if (first) SetOriginalAnimation(1);
                if (!Landed) { vy = 0; Change(0x16); return; }
                FaceToPlayer(); vx = (short)(Direction.GetHorizontalSignal() * 0x178);
                MoveOriginal(vx, 0);
                if (distance >= 112) { Change(0x10); return; }
                if (BlockedLeft || BlockedRight || ShotThreat(player))
                {
                    forcedJump = BlockedLeft || BlockedRight || Origin.Y - player.Origin.Y >= 24;
                    Change(0x0C); return;
                }
                if (distance < 53) { Change(8); return; }
                AdvanceOriginalAnimation();
                if ((OriginalAnimation.Flags & 3) != 0) PlayNativeSound((byte)(0x38 | (OriginalAnimation.Flags & 3)), "Armored footstep");
                break;
            case 0x0C:
                if (first)
                {
                    if (!forcedJump && (Engine.RNG.NextValue() & 1) == 0) vx = (short)-vx;
                    forcedJump = false; vy = 0x553; PlayNativeSound(0x38, "Armored jump"); SetOriginalAnimation(3);
                }
                if (vy < 0 || BlockedUp) { Change(0x16); return; }
                if (distance < 53) { Change(0x0E); return; }
                AirMove(); break;
            case 0x0E:
                if (first) SetOriginalAnimation(5);
                if (BlockedUp) vy = 0;
                if (Landed && !first) { Change(0x18); return; }
                if (!first && ended) { state = vy < 0 ? (byte)0x0C : (byte)0x16; return; }
                PunchPlayer(); AirMove(); AdvanceOriginalAnimation(); break;
            case 0x10:
                if (first) { vx = (short)(Direction.GetHorizontalSignal() * 0x400); timer = 64; PlayNativeSound(0x3B, "Armored dash"); SetOriginalAnimation(6); }
                if (--timer == 0) { Change(0x1A); return; }
                if (!Landed) { vy = 0; Change(0x16); return; }
                if (BlockedLeft || BlockedRight) { forcedJump = true; Change(0x0C); return; }
                if (distance < 80) { Change(0x12); return; }
                MoveOriginal(vx, 0); AdvanceOriginalAnimation(); break;
            case 0x12:
                if (first) SetOriginalAnimation(8);
                if (--timer == 0 || BlockedLeft || BlockedRight) { Change(0x1A); return; }
                if (!Landed) { vy = 0; Change(0x16); return; }
                PunchPlayer(); MoveOriginal(vx, 0); AdvanceOriginalAnimation(); break;
            case 0x14: // $C9E6: gunner waits 60 ticks between complete native shot scripts.
                if (first) { waitPhase = 0; SetOriginalAnimation(0x1B); FaceToPlayer(); }
                else if (waitPhase != 0)
                {
                    if (--timer != 0) return;
                    waitPhase = 0; SetOriginalAnimation(0x1B); FaceToPlayer();
                }
                if ((OriginalAnimation.Flags & 64) != 0) FireNativeShot();
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    timer = 60; waitPhase = 1; SetOriginalAnimation(0x18);
                }
                AdvanceOriginalAnimation(); break;
            case 0x16:
                if (first) SetOriginalAnimation(3);
                if (Landed) { Change(0x18); return; }
                AirMove(); break;
            case 0x18:
                if (first) { vx = vy = 0; PlayNativeSound(0x39, "Armored landing"); SetOriginalAnimation(4); }
                if (!first && ended) { Change(0x0A); return; }
                AdvanceOriginalAnimation(); break;
            case 0x1A:
                if (first) { vx = 0; SetOriginalAnimation(7); }
                if (!first && ended) { Change(0x0A); return; }
                AdvanceOriginalAnimation(); break;
        }
    }
    private bool VehicleTaken()
    {
        if (Engine.Player?.MountedVehicle is RideArmor) { Change(0x14); return true; }
        return false;
    }
    private bool ShotThreat(Player player) => Origin.Y - player.Origin.Y >= 24 ||
        player.Shooting && player.Direction != Direction;
    private void AirMove() { vy = (short)System.Math.Max(-0x580, vy - 0x40); MoveOriginal(vx, vy); }
    private void Change(byte next) { state = next; entering = true; }
    private void PunchPlayer()
    {
        if ((OriginalAnimation.Flags & 64) == 0 || Engine.Player is not {} player) return;
        var box = NativeRideArmorData.PunchBox((OriginalAnimation.Flags & 48) >> 4, Origin, Direction.GetHorizontalSignal());
        if (box.IsOverlaping(player.Hitbox))
        {
            var health = player.Health;
            Hurt(player, 3);
            if (player.Health < health) PlayNativeSound(0x3C, "Armored punch impact"); // $83CB94.
        }
    }
    private void FireNativeShot()
    {
        PlayNativeSound(0x21, "Foot gunner shot"); // $83CC56, before projectile allocation.
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8) return;
        ArmorSoldierShot shot = Engine.Entities.Create<ArmorSoldierShot>(new
        {
            Origin = Origin + (Direction.GetHorizontalSignal() * 19, -7), Facing = Direction
        });
        shot.Spawn();
    }
    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (!Armored || Health <= 0) return;
        hurtTimer = 6; Invincible = true;
        recoil = (short)(System.Math.Min(damage.Ceil(), 7) * 256 * (attacker.Origin.X < Origin.X ? 1 : -1));
        base.OnDamaged(attacker, damage);
    }
    protected override bool OnBreak()
    {
        if (!dying)
        {
            dying = true; deathTimer = Armored ? (byte)30 : (byte)1;
            Invincible = true; Visible = false; ContactDamage = 0;
        }
        return false; // The native death controller owns the delay and never releases another pilot.
    }
    public override FixedSingle GetGravity() => FixedSingle.FromSubpixels(0x40);
    protected override Box GetHitbox() => Armored ? new Box((1, -2), (-8, -36), (8, 36)) : new Box(-7, -20, 14, 40);
    protected override Box GetCollisionBox() => GetHitbox();
}

/// <summary>Enemy projectile 15, X1 USA $81:B379..B3D8. Assembly 4F selector 19 is the 8x8 orb.</summary>
internal sealed class ArmorSoldierShot : OriginalAnimatedEnemy
{
    public ArmorSoldierShot() { }
    public override EnemyDefinition Definition => ArmorSoldier.Data;
    public Direction Facing { get; set; }
    private byte remaining;
    [Precache] internal static void Precache() { }
    protected override void InitializeOriginalControl()
    {
        Direction = Facing; remaining = 42; Health = 1; ContactDamage = 1;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(0x19);
    }
    protected override void ThinkOriginalControl()
    {
        if (--remaining == 0) { Kill(); return; }
        MoveOriginal((short)(Direction.GetHorizontalSignal() * 0x300), 0); AdvanceOriginalAnimation();
    }
    protected override Box GetHitbox() => new(-4, -4, 8, 8);
    protected override void OnContactDamage(Player player) { base.OnContactDamage(player); Kill(); }
    protected override void OnTouching(Entity entity)
    {
        if (entity is RideArmor { Rider: not null } armor) { Hurt(armor, ContactDamage); Kill(); }
        base.OnTouching(entity);
    }
}
