using System;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Doppler III, $39:A2A8. The stage's dispenser is a weapon
/// receiver. Its item requests use a separate sixteen-record pool.</summary>
public sealed class WeaponDispenser : Enemy, IX3WeaponTarget, IX3RoomDoorLock
{
    private const string HitPalette = "WeaponDispenserHit";
    private enum Phase { Start, Watching, Breaking, Release }
    private Phase phase;
    private byte delay, small, large, remaining;
    private int stun;
    private bool armed, flash, checking;
    private bool ready;

    public override OriginalGame SoundGame => OriginalGame.X3;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override byte? OriginalObjectPalette => flash ? (byte)0 : (byte)6;
    protected override byte? OriginalObjectQueue => 6;
    protected override bool UsesSingleHitFlash => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    bool IX3WeaponTarget.Submitted => Visible;
    bool IX3WeaponTarget.ActiveForTargeting => phase == Phase.Watching && Visible && Health > 0 && stun == 0;
    bool IX3RoomDoorLock.BlocksRoomDoor => phase != Phase.Start && Engine.DopplerHubLocked;
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => new(-16, -32, 32, 64);

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheObjectBank("Objects/X3/WeaponDispenser.bin", [nameof(WeaponDispenser), HitPalette],
            20, 1, 0, 0, 64, 2, 32, typeof(WeaponDispenser).Assembly);
        Engine.PrecacheEntityAssets<SmallHealthRecover>();
        Engine.PrecacheEntityAssets<BigHealthRecover>();
        Engine.PrecacheEntityAssets<SmallAmmoRecover>();
        Engine.PrecacheEntityAssets<BigAmmoRecover>();
        Engine.PrecacheEntityAssets<LifeUp>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = nameof(WeaponDispenser);
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        Layer = 0;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        SetCurrentAnimationByName("Original", 0);
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        Visible = Animating = CheckTouchingEntities = false;
        HitResponse = HitResponse.ACCEPT;
        Health = 64;
        ContactDamage = 0;
        phase = Phase.Start;
        remaining = 0;
        stun = 0;
        armed = checking = ready = false;
        SetFlash(false);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (phase == Phase.Release)
        {
            Unplace();
            Kill();
            return;
        }
        if (phase == Phase.Start)
        {
            Engine.InitializeDopplerHubDoors();
            // $39:A2F5 replaces the placement's integer components.
            Origin += (880 - Origin.X.Floor(), 1151 - Origin.Y.Floor());
            Visible = X3ProjectileSlots.InDrawWindow(Origin);
            small = 8;
            large = 2;
            delay = 1;
            phase = Phase.Watching;
            return;
        }
        if (stun != 0)
        {
            if (X3EnemyDamage.AdvanceDrillStun(this, ref stun, out var submitted))
                phase = Phase.Release;
            Visible = submitted;
            return;
        }

        SetFlash(false);
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        byte clock = Engine.Player?.X3LogicCounter ?? unchecked((byte)Engine.FrameCounter);
        if (armed && (clock & 7) == 0) EmitMovingDefeatSmoke(false);
        if (phase == Phase.Breaking)
        {
            byte task = Engine.Player?.X3TaskCounter ?? unchecked((byte)Engine.FrameCounter);
            if ((task & 3) == 0) Burst();
            if ((task & 7) == 0) Burst();
            if (--remaining == 0) phase = Phase.Release;
            return;
        }

        // $39:A3F7 counts eligible visits, including the first normal scan.
        // During the 119 intervening calls the restricted row still receives
        // the first matching shot. Its return cannot request another item.
        ready = --delay == 0;
        if (ready) delay = 1;
        checking = true;
        if (Visible) CheckFirstX3Weapon();
        checking = false;
        if (!ready && (delay & 1) == 0) SetFlash(true);
        if (small != 0 && large != 0) return;

        PatchColumn(-8, [0x1E6, 0x1F6, 0x1E8, 0x1F8]);
        PatchColumn(8, [0x1E7, 0x1F7, 0x1E9, 0x1F9]);
        phase = Phase.Breaking;
        remaining = 40;
    }

    private void SetFlash(bool active)
    {
        flash = active;
        PaletteName = flash ? HitPalette : nameof(WeaponDispenser);
    }

    private void PatchColumn(int x, ReadOnlySpan<ushort> maps)
    {
        if (Engine.CurrentGame != OriginalGame.X3 || Engine.CurrentStage != 12) return;
        var layout = Engine.World.ForegroundLayout;
        for (int y = 0; y < maps.Length; y++)
        {
            var point = Origin.RoundToFloor() + (x, (y - 1) * 16) + Consts.WORLD_OFFSET;
            if (layout.GetSceneFrom(point) != null)
                layout.SetMapLocal(point, Engine.ResolveLevelMap("ForegroundTilemap", maps[y]));
        }
    }

    private void Burst()
    {
        // $06:EE08. The random draw precedes allocation, in contrast
        // with the two offsets of the independently clocked moving smoke.
        int i = Engine.RNG.NextValue() & 7;
        int x = i is 0 or 1 or 6 or 7 ? 14 : 8;
        Engine.EmitX3SmallExplosion(Origin.RoundToFloor() + ((i & 1) == 0 ? -x : x, 16 * (i >> 1) - 24));
    }

    // The ordinary damage routine can zero +27 before either reserve
    // empties. The controller remains allocated and no longer takes hits.
    protected override bool OnBreak() => false;

    private static bool TryColumn(Sprite attacker, out byte column)
    {
        // A visiting Buster's charged ID belongs to its own game.
        // In X3, e.g. column 2 would incorrectly dispense an extra life.
        column = attacker switch
        {
            INativeWeaponAttack { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true } native => native.NativeWeaponIndex,
            BusterWeapon { BusterKind: PlayerWeaponKind.Lemon } shot => (byte)(shot.IsDashBuster ? 6 : 0),
            BusterWeapon { BusterKind: PlayerWeaponKind.SemiCharged } => 1,
            BusterWeapon { BusterKind: PlayerWeaponKind.Charged } => 3,
            _ => byte.MaxValue
        };
        return column < X3EnemyDamageData.Receiver02.Length;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && TryColumn(attacker, out byte column)
            ? X3EnemyDamageData.Receiver02[column] : base.GetWeaponDamage(attacker, damage);

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!checking || damage <= 0 || !TryColumn(attacker, out byte column))
            return false;
        if (X3EnemyDamageData.Receiver02[column] == 0) return false;
        if (ready) return base.OnTakeDamage(attacker, ref damage);

        // $04:CF91 can enter the short stun even on the restricted
        // receiver. That visit still spends one recharge tick.
        if (column is 14 or 23) stun = 17;
        if (attacker is Weapon weapon)
        {
            if (X3EnemyDamageData.Receiver01[column] == 0x80)
            {
                weapon.ReflectionSoundGame = OriginalGame.X3;
                weapon.Reflect();
            }
            else NotifyBlockedWeapon(weapon);
        }
        damage = 0;
        return false;
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0 || !checking || !ready || !TryColumn(attacker, out byte column)) return;
        armed = true;
        delay = 120;
        SetFlash(true);
        stun = column switch { 4 => 69, 14 or 23 => 17, _ => 0 };
        X3DispenserReward reward;
        if (column is 2 or 4 or 5)
        {
            large = 0;
            reward = X3DispenserReward.Life;
        }
        else
        {
            int roll = Engine.RNG.NextValue() & 15;
            reward = column is 0 or 1 or 6 or 10
                ? roll switch
                {
                    < 3 => X3DispenserReward.SmallAmmo,
                    < 8 => X3DispenserReward.SmallHealth,
                    < 12 => X3DispenserReward.BigAmmo,
                    _ => X3DispenserReward.BigHealth
                }
                : roll < 12 ? X3DispenserReward.BigHealth : X3DispenserReward.BigAmmo;
            if (reward is X3DispenserReward.SmallAmmo or X3DispenserReward.SmallHealth) small--;
            else large--;
        }
        var target = Engine.Player?.Origin ?? Origin;
        bool right = LaunchRight(target.X.Floor() - Origin.X.Floor(), target.Y.Floor() - Origin.Y.Floor());
        Item.DispenseX3(Engine, Origin.RoundToFloor() - (0, 32), reward, right);
    }

    // $04:D308..D393 returns its direction in low A. The caller compares
    // a word, so the final slope accumulator still contributes its high byte.
    internal static bool LaunchRight(int dx, int dy)
    {
        int x = System.Math.Abs((int)unchecked((short)dx));
        int y = System.Math.Abs((int)unchecked((short)dy));
        int longer = System.Math.Max(x, y);
        int threshold = (System.Math.Min(x, y) * 8) & 65535;
        int slope = longer;
        int step = 0;
        while (slope < threshold && step < 4)
        {
            slope = (slope + 2 * longer) & 65535;
            step++;
        }
        bool east = y >= x && step == 0 ? dy <= 0 : dx >= 0;
        int high = slope & 0xFF00;
        return unchecked((short)(high - (east ? 16 : 0))) < 0;
    }
}
