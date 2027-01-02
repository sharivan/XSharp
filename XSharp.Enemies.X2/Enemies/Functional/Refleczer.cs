using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>Beam direction before the vertical mounting flip is applied.</summary>
public enum RefleczerAim
{
    Upward, Downward, Unsupported
}

/// <summary>X2 USA $2F:F653..F78B: mounted emitter with a script-controlled shot and 60-tick recovery.
/// The projectile adapter follows $2F:F797..F845, including its four-contact lifetime.</summary>
public sealed class Refleczer : OriginalAnimatedEnemy, IX2LegacyPlacement, INativeRecoilContact
{
    OriginalGame INativeRecoilContact.RecoilGame => OriginalGame.X2;
    bool INativeRecoilContact.DefersPlayerRecoil => true;
    bool INativeRecoilContact.UsesPreTerrainContact(Player player) => true;
    public override bool OwnsPlayerCollisionPass => Engine.UpdatePlayerPhysicsBeforeActors &&
        Engine.CurrentGame == OriginalGame.X2 && Engine.Player?.MountedVehicle == null;

    void ISerializableListener.OnDeserialized(Serializer serializer) =>
        IX2LegacyPlacement.Restore(this, serializer, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    public static EnemyDefinition Data { get; } = new(typeof(Refleczer),
        new(EnemyMotion.Stationary, EnemyAttack.Aimed, Health: 5, Damage: 2, Speed: 0), nativeAnimation: true)
    {
        // $2F:F65B selects one of two script pairs. The low two bits flip the mount.
        PlacementParameters = (source, origin) => new
        {
            Origin = origin,
            StartFacingRight = (source & 1) != 0,
            MountedUpsideDown = (source & 2) != 0,
            BaseAim = (source >> 2) switch
            {
                0 => RefleczerAim.Upward,
                1 => RefleczerAim.Downward,
                _ => RefleczerAim.Unsupported
            }
        }
    };

    public bool StartFacingRight
    {
        get => GetConfigurationValue(nameof(StartFacingRight), false);
        set => SetConfigurationValue(nameof(StartFacingRight), value);
    }
    public bool MountedUpsideDown
    {
        get => GetConfigurationValue(nameof(MountedUpsideDown), false);
        set => SetConfigurationValue(nameof(MountedUpsideDown), value);
    }
    public RefleczerAim BaseAim
    {
        get => GetConfigurationValue(nameof(BaseAim), RefleczerAim.Upward);
        set => SetConfigurationValue(nameof(BaseAim), value);
    }

    private int ScriptPair => BaseAim switch
    {
        RefleczerAim.Upward => 0,
        RefleczerAim.Downward => 1,
        _ => throw new ArgumentOutOfRangeException(nameof(BaseAim), "Unsupported Refleczer firing orientation.")
    };

    public override EnemyDefinition Definition => Data;
    public override bool ReflectCrystalHunter => true;
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X2CommonDamage.ClassThreeDamage(attacker, damage) ?? base.GetWeaponDamage(attacker, damage);

    private byte timer;
    private bool preparing;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<RefleczerBeam>();
        Engine.PrecacheEntityAssets<RefleczerTrail>();
    }

    protected override void InitializeOriginalControl()
    {
        timer = 1;
        preparing = false;
        Direction = StartFacingRight ? Direction.RIGHT : Direction.LEFT;
        UpsideDown = MountedUpsideDown;
        SetOriginalAnimation(ScriptPair + 10);
    }
    protected override void ThinkOriginalControl()
    {
        // $2F:F653 returns after setting +$34. The first countdown
        // and contact pass belong to the following visit at $2F:F69A.
        if (ControllerAge == 1)
            return;

        // $08:D865 tests the incoming integer position before terrain.
        // The following player dispatch initializes recoil without motion.
        if (OwnsPlayerCollisionPass && ContactDamage > 0 &&
            Engine.Player is { Alive: true, Dying: false, NoClip: false, CheckTouchingEntities: true } player)
        {
            var target = player.Hitbox + (player.RequestedPhysicsOrigin - player.Origin);
            if (Hitbox.RoundOriginToFloor().IsOverlaping(target.RoundOriginToFloor(), BoxSide.BORDERS, BoxSide.BORDERS))
                Hurt(player, ContactDamage);
        }
        if (!preparing)
        {
            if (--timer == 0)
            {
                SetOriginalAnimation(ScriptPair + 2);
                preparing = true;
            }
            return;
        }
        AdvanceOriginalAnimation();
        if ((OriginalAnimation.Flags & 128) == 0)
            return;
        IX2ProjectileSlotSource? pool = Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X2
            ? X2EnemyFactories.EnsureDispatcher(Engine) : null;
        if ((pool?.HasFreeProjectileSlot ?? true) && Engine.Entities.TryCreate<RefleczerBeam>(out var result))
        {
            var data = Definition.Art.OriginalAnimation;
            // $06:D563 and $06:D583 use four mirrored entries per base aim.
            int orientation = ScriptPair * 4 + (MountedUpsideDown ? 2 : 0) + (StartFacingRight ? 1 : 0);
            int index = orientation * 4, vector = data.Read(0x06D583 + orientation, true);
            short rawX = (short) data.Read(0x06F324 + vector, false), rawY = (short) data.Read(0x06F326 + vector, false);
            var beam = result.Target;
            if (pool != null && !pool.ReserveProjectile(beam, out beam.Slot))
                throw new InvalidOperationException("The checked Refleczer projectile slot became unavailable.");
            // $2F:F743 copies coordinate words. The child clears both subpixel bytes at $2F:F7B8.
            beam.Origin = PixelOrigin + ((short) data.Read(0x06D563 + index, false), (short) data.Read(0x06D565 + index, false));
            beam.NativeVelocityX = (short) (rawX + (rawX >> 1));
            beam.NativeVelocityY = (short) (rawY + (rawY >> 1));
            beam.Facing = Direction;
            beam.Flipped = UpsideDown;
            beam.Spawn();
        }
        PlayNativeSound(0x2F, "Refleczer beam shot"); // $2FF6FF, even if allocation fails.
        timer = 60;
        preparing = false;
        SetOriginalAnimation(ScriptPair + 10);
    }

    protected override Box GetHitbox()
    {
        // $06:D54F, $08:D865. The native contact check only mirrors X.
        // Compensate for Sprite.Hitbox flipping Y on ceiling placements.
        return new(-9, UpsideDown ? -10 : -8, 18, 18);
    }

    protected override Box GetCollisionBox()
    {
        // $06:D554. Sprite.CollisionBox mirrors the one-pixel X offset.
        return new(-8, -9, 18, 18);
    }
}

internal sealed class RefleczerBeam : OriginalAnimatedEnemy
{
    public RefleczerBeam()
    {
    }
    public override EnemyDefinition Definition => Refleczer.Data;
    public short NativeVelocityX
    {
        get; set;
    }
    public short NativeVelocityY
    {
        get; set;
    }
    public Direction Facing
    {
        get; set;
    }
    public bool Flipped
    {
        get; set;
    }
    private bool active;
    [NamedSnapshotOnly] private bool outsideDrawWindow, retiring;
    private byte contacts;
    [NamedSnapshotOnly] internal SnesObjectSlot Slot;
    [NamedSnapshotOnly] private byte trailTimer;
    [NamedSnapshotOnly] private byte localTrails;

    // $2F:F7A4 clears the contact counter and the motion fractions. The
    // outstanding count at +$35 can survive an earlier projectile's death.
    internal byte Outstanding => Slot.Address == 0 ? localTrails :
        X2EnemyFactories.EnsureDispatcher(Engine).ReadTrailCount(this);

    internal void ReleaseLocalTrail() => localTrails--;
    [Precache]
    internal static void Precache()
    {
    } // Shares the emitter's precached resources.
    protected override void InitializeOriginalControl()
    {
        active = outsideDrawWindow = retiring = false;
        contacts = localTrails = 0;
        trailTimer = 2;
        Health = 1;
        ContactDamage = 0;
        Invincible = true;
        HitResponse = XSharp.Engine.Entities.Enemies.HitResponse.IGNORE;
        Direction = Facing;
        UpsideDown = Flipped;
        SetOriginalAnimation(5);
    }
    protected override void ThinkOriginalControl()
    {
        // The pending spawn already skips the release visit. $2F:F7A4
        // displays script 5 on the first projectile visit. $F7CB starts
        // ticking it on the next one.
        if (Engine.UpdatePlayerPhysicsBeforeActors && ControllerAge == 1)
            return;
        if (retiring)
        {
            Kill();
            return;
        }
        if (!active)
        {
            AdvanceOriginalAnimation();
            if ((OriginalAnimation.Flags & 128) != 0)
            {
                active = true;
                ContactDamage = 1;
                SetOriginalAnimation(4);
                CheckDrawWindow();
            }
            return;
        }
        // $2F:F7E9 consumes the preceding $00:D859 result before
        // integration, damage or a new trail request.
        if (outsideDrawWindow)
        {
            retiring = true;
            ContactDamage = 0;
            return;
        }
        short x = NativeVelocityX, y = NativeVelocityY;
        // $2F:F801 integrates before the child request and tests terrain
        // afterwards. The effect keeps the uncorrected, integer origin.
        var position = Origin + (FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(-y));
        MoveOriginal(x, y);
        EmitTrail(position.RoundToFloor());
        CheckDrawWindow();
        bool vertical = y > 0 && BlockedUp || y < 0 && Landed;
        bool horizontal = x < 0 && BlockedLeft || x > 0 && BlockedRight;
        if (!vertical && !horizontal)
            return;
        if (++contacts == 4)
        {
            Kill();
            return;
        }
        if (vertical)
            NativeVelocityY = (short) -y;
        else
            NativeVelocityX = (short) -x;
        // X2 USA $2F:F83F..F845: the fourth contact removes the beam before this cue.
        PlayNativeSound(0x2E, "Refleczer beam reflection");
    }

    private void CheckDrawWindow()
    {
        if (!Engine.UpdatePlayerPhysicsBeforeActors || Engine.Camera is not { } camera) return;
        Visible = X2ActorCulling.IsInsideDrawWindow(Origin.X.Floor(), Origin.Y.Floor(),
            camera.Left.Floor(), camera.Top.Floor());
        outsideDrawWindow = !Visible;
    }

    private void EmitTrail(Vector position)
    {
        if (trailTimer == 0) trailTimer = 2;
        if (--trailTimer != 0) return;
        trailTimer = 2;
        if (Outstanding == 6) return;
        var pool = Slot.Address == 0 ? null : SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        if (pool?.Pool.HasFree == false || !Engine.Entities.TryCreate<RefleczerTrail>(out var result)) return;
        var trail = result.Target;
        SnesObjectSlot slot = default;
        if (pool != null && !pool.TryReserveUntilDeath(trail, out slot))
            throw new InvalidOperationException("The checked Refleczer effect slot became unavailable.");
        if (Slot.Address == 0) localTrails++;
        else X2EnemyFactories.EnsureDispatcher(Engine).AddTrail(this);
        trail.Initialize(this, position, slot);
        trail.Spawn();
    }
    protected override Box GetHitbox()
    {
        return new(-2, -2, 4, 4);
    }

    protected override Box GetCollisionBox()
    {
        // $08:CD5E uses the second rectangle at $06:D55E, separate from the damage box.
        return new(-4, -4, 8, 8);
    }
}
