using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Event 08. The moving pivot drives the hub and blade, with no separate shot.</summary>
public sealed partial class ChopRegister : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(ChopRegister),
        new(EnemyMotion.Stationary, Health: 32, Damage: 2), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override bool ReflectCrystalHunter => true;
    public override int ControllerAge => Motion?.Age ?? 0;
    internal ChopRegisterMotion Motion { get; private set; }

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        ChopWireframe.Prepare();
        X2RowOneDrop.Precache(Engine);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        // $29:85F1 enables the CX4 BG3 surface above the room tiles.
        Layer = 1;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        HitResponse = HitResponse.IGNORE;
        feedbackTicks = 0;
        Motion = new(Origin);
        Sync();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }

    protected override void UpdateController()
    {
        if (feedbackTicks != 0) feedbackTicks--;
        int counter = unchecked((int) Engine.FrameCounter);
        Vector player = Engine.Player?.PixelOrigin ?? Vector.NULL_VECTOR;
        if (Motion.Advance(player, counter, Engine.RNG.NextValue))
            PlayNativeSound(0x74, "Chop Register slash");
        if (Motion.Phase == ChopPhase.Dying)
        {
            AdvanceDeath(counter);
            return;
        }
        if (Motion.Phase == ChopPhase.Loading)
        {
            HitResponse = HitResponse.ACCEPT;
            KillOnOffscreen = false;
            EnterRoom();
        }
        else if (Motion.Phase == ChopPhase.Resting)
            ReleaseInput();
        Sync();
    }

    private void Sync()
    {
        Origin = Motion.Anchor;
        Velocity = Motion.Velocity;
        Visible = Motion.Scale != 0;
        Direction = Motion.Tip.X < 0 ? Direction.RIGHT : Direction.LEFT;
        UpsideDown = Motion.Tip.Y > 0;
        SetCurrentAnimationByName("Original", Motion.Frame);
        Animating = false;
    }

    protected override Box GetHitbox()
    {
        // The engine mirrors/flips this broad phase. The actual contact samples
        // below stay in world space and must not be transformed a second time.
        var tip = Motion?.Tip ?? Vector.NULL_VECTOR;
        int width = System.Math.Abs(tip.X.Floor()), height = System.Math.Abs(tip.Y.Floor());
        return new Box(-6, -6 - height, width + 12, height + 12);
    }

    public override int HitboxPartCount => Motion == null ? 1 : 7;

    public override Box GetHitboxPart(int index)
    {
        return Motion == null ? base.GetHitboxPart(index) : Motion.Part(index);
    }

    protected override void OnContactDamage(Player player)
    {
        if (Motion.Phase is not (ChopPhase.Waiting or ChopPhase.Dying) && Motion.TouchesBlade(player.Hitbox))
            base.OnContactDamage(player);
    }

    // $08:DA9B indexes rows via $06:F3A4. Row 0 reflects every weapon.
    // Row 6 ($06:F4EE) is the hub, with a specific reflection for Crystal Hunter.
    internal static byte HubResponse(byte index) => index switch
    {
        4 => 16,
        7 => 128,
        18 or 31 or 32 or 34 => 4,
        3 or 5 or 6 or 9 or 12 or 21 or 24 or 27 or 29 or 30 or 33 => 2,
        36 => 7,
        37 => 127,
        _ => 1
    };

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots)
            return false;
        if (attacker is Weapon or INativeWeaponAttack)
        {
            var zone = Motion.Zone(attacker.Hitbox);
            if (zone == ChopZone.None)
                return false;
            byte? response = attacker is INativeWeaponAttack
                { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true, NativeWeaponIndex: < 38 } attack
                ? HubResponse(attack.NativeWeaponIndex) : null;
            if (zone == ChopZone.Blade || response == 128)
            {
                HitResponse = HitResponse.REFLECT;
                try { return base.OnTakeDamage(attacker, ref damage); }
                finally { HitResponse = HitResponse.ACCEPT; }
            }
            if (response.HasValue)
                damage = response.Value;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override bool OnBreak()
    {
        if (Motion == null || Motion.Phase == ChopPhase.Waiting)
            return base.OnBreak();
        if (Motion.Phase == ChopPhase.Dying)
            return Motion.Timer == 0;
        Motion.StartDeath();
        feedbackTicks = 0;
        Velocity = Vector.NULL_VECTOR;
        if (Health > 0)
            InitializeHealth(0);
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        return false;
    }

    private void AdvanceDeath(int counter)
    {
        // $83A1 -> $08:E10B. Cue precedes the two independent offset draws.
        Visible = (counter & 2) == 0;
        if ((counter & 15) == 0)
            PlayNativeSound((Engine.RNG.NextValue() & 1) == 0 ? (byte) 0x23 : (byte) 0x26,
                "Chop Register destruction");
        if ((counter & 7) == 0)
        {
            Vector offset = (Engine.RNG.NextValue() & 32, Engine.RNG.NextValue() & 32);
            if (Engine.Entities.Count < Consts.MAX_ENTITIES)
                Engine.SpawnExplosion(Motion.Center + offset, ExplosionEffectSound.NONE, SoundGame);
        }
        if (Motion.Timer == 0)
        {
            ReleaseRoom();
            Break();
        }
    }

    protected override void OnExplode()
    {
        if (Motion?.Phase != ChopPhase.Dying)
            base.OnExplode();
    }

    protected override void DropItems()
    {
        // $29:83F5 rolls only after the last effect and room restoration.
        // +$05/+$08 hold the projected center, not the pivot at +$37/+$3A.
        if (Motion?.Phase == ChopPhase.Dying)
            X2RowOneDrop.Spawn(Engine, Motion.Center);
        else
            base.DropItems();
    }

    protected override void DoPhysics()
    {
    }
}
