using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public readonly record struct CannonDriverOriginalState(bool Active, bool Dying, byte HeavyCount, byte LightCount,
    byte HeavyStep, byte HeavySelector, byte LightSelector, byte MovementSelector, byte DeathTimer);

/// <summary>Both stationary deployments have a heavy cannon and an inactive light cannon.</summary>
public enum CannonDriverDeployment : byte
{
    Introductory,
    Stationary,
    AlternateStationary,
    Unsupported
}

/// <summary>Only the stationary deployments use the active control. The introduction needs its scene bridge.</summary>
public sealed class CannonDriver : ContentEnemy, IX2LegacyPlacement
{
    void ISerializableListener.OnDeserialized(Serializer serializer) =>
        IX2LegacyPlacement.Restore(this, serializer, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    public static EnemyDefinition Data { get; } = new(typeof(CannonDriver),
        new(EnemyMotion.Stationary, EnemyAttack.None, EnemyDefense.Normal, Health: 10, Damage: 2, Speed: 0), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new { Origin = origin, Deployment = DecodeDeployment(source) }
    };

    // $03:8D02 indexes three selector records at $06:C29D. Do not alias unknown placements.
    internal static CannonDriverDeployment DecodeDeployment(ushort source) => source switch
    {
        0 => CannonDriverDeployment.Introductory,
        1 => CannonDriverDeployment.Stationary,
        2 => CannonDriverDeployment.AlternateStationary,
        _ => CannonDriverDeployment.Unsupported
    };

    public CannonDriverDeployment Deployment
    {
        get => GetConfigurationValue(nameof(Deployment), CannonDriverDeployment.Introductory);
        set => SetConfigurationValue(nameof(Deployment), value);
    }
    public override EnemyDefinition Definition => Data;
    public override bool ReflectCrystalHunter => true; // $06:F4CF, row3 column07 =80.
    public override bool UsesGenericController =>
        Deployment is not (CannonDriverDeployment.Stationary or CannonDriverDeployment.AlternateStationary);
    [NotSerializable] private CannonDriverControl? control;
    [NotSerializable] private bool checkingWeapons;
    private CannonDriverControl? Control => control ??= Engine.Entities.OfType<CannonDriverControl>()
        .FirstOrDefault(c => !c.MarkedToRemove && c.Body?.Target == this);
    public override int ControllerAge => (int) FrameCounter;
    public override int ControllerPriority => 100 + (Control?.Slot.Address is > 0 ? (Control.Slot.Address - 0xD18) / 64 : 0);
    public CannonDriverOriginalState OriginalState => Control is { Motion: { } m } c
        ? new(true, c.Death != null, m.HeavyCount, m.LightCount, m.HeavyStep, m.HeavySelector, m.LightSelector, m.MovementSelector, c.Death?.Timer ?? 0) : default;
    // $03:8DBC starts the introduction at 10 HP. The stationary control at $03:8ED6 sets 40 HP.
    protected override EnemyProfile SelectProfile() =>
        UsesGenericController ? Data.Profile : Data.Profile with { Health = 40 };

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<CannonDriverFragment>();
        Engine.PrecacheEntityAssets<CannonDriverTrail>();
        Engine.PrecacheEntityAssets<CannonDriverHeavyProjectile>();
        Engine.PrecacheEntityAssets<X2EnemyExplosion>();
        Engine.PrecacheEntityAssets<X2ActorDispatcher>();
        Engine.PrecacheEntityAssets<CannonDriverLightProjectile>();
        Engine.PrecacheEntityAssets<CannonDriverControl>();
        Engine.PrecacheEntityAssets<SmallHealthRecover>();
        Engine.PrecacheEntityAssets<BigHealthRecover>();
        Engine.PrecacheEntityAssets<CannonDriverAmbient>();
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }
    protected override void OnSpawn()
    {
        control = null;
        base.OnSpawn();
        if (UsesGenericController)
            return;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false;
        control = Engine.Entities.Create<CannonDriverControl>().Target;
        if (!control.Initialize(this))
        {
            control.Kill();
            Kill();
            return;
        }
        // DA22 does not own HP27. The active control writes40 on its first
        // update; native compatibility retains the slot's prior byte until then.
        if (control.Slot.Address != 0)
            InitializeHealth(X2EnemyFactories.EnsureDispatcher(Engine).ReadCannonDriverRetainedHealth(this) & 127);
        control.Spawn();
        Sync();
        Visible = false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (Control != null)
        {
            Sync();
            Visible = false;
        }
    }
    protected override void UpdateController()
    {
        if (FrameCounter == 0 || Control is not { Motion: { } m } c)
            return;
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        if (c.Death is { } death)
        {
            death.Advance(dispatcher.CurrentLogicCounter, Engine.RNG.NextValue, dispatcher.SpawnSilentExplosion,
                cue => Engine.PlayCommonSound(XSharp.Engine.Players.CommonAudioAction.EnemyExplosion, SoundGame,
                    "Cannon Driver destruction burst", GetType().FullName, cue));
            Visible = death.RequestsDraw && InsideDrawWindow();
            ContactDamage = 0;
            if (death.Finished)
                Break();
            return;
        }
        m.Advance(launch => launch.Id == 1 ? dispatcher.SpawnCannonDriverHeavy(launch, m.Facing, c) : dispatcher.SpawnCannonDriverLight(launch, m.Facing, c),
            cue => PlayNativeSound(cue, cue == 1 ? "Cannon Driver light cannon" : "Cannon Driver heavy cannon"),
            dispatcher.CurrentLogicCounter, Engine.Player?.PixelOrigin ?? Origin);
        if (m.ResetsHealth)
            Health = 40;
        Sync();
        if (c.PreviouslyDrawn)
        {
            checkingWeapons = true;
            try
            {
                foreach (var weapon in Engine.Entities.OfType<Weapon>())
                    if (weapon.Alive && !weapon.MarkedToRemove && weapon.Shooter == Engine.Player && weapon.CanHit(this))
                    {
                        weapon.Hit(this);
                        break;
                    }
            }
            finally { checkingWeapons = false; }
            if (c.Death != null)
            {
                Visible = false;
                return;
            }
            if (Engine.Player is { Alive: true } player && Hitbox.RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor()))
                Hurt(player, ContactDamage);
        }
        if (X2ActorCulling.IsOutsideCamera(Origin.X.Floor(), Origin.Y.Floor(), Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
        {
            c.BeginDeath(culled: true);
            Visible = false;
            ContactDamage = 0;
            return;
        }
        Visible = c.PreviouslyDrawn = InsideDrawWindow();
    }
    private bool InsideDrawWindow()
    {
        return X2ActorCulling.IsInsideLargeDrawWindow(Origin.X.Floor(), Origin.Y.Floor(), Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
    }

    private void Sync()
    {
        var m = Control!.Motion;
        Origin = m.Origin;
        Velocity = (FixedSingle.FromSubpixels(m.Horizontal), 0);
        Direction = m.Facing;
        SetCurrentAnimationByName("Original", m.Animation.Frame);
        Animating = false;
    }
    // Weapon emission belongs exclusively to the reviewed native control.
    protected override void Fire(Vector target)
    {
    }
    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!UsesGenericController && (Control?.Death != null || attacker is Weapon && !checkingWeapons))
            return false;
        byte? response = NativeDamage(attacker);
        if (!UsesGenericController && response == 0x80)
        {
            if (attacker is Weapon w)
            {
                w.ReflectionSoundGame = SoundGame;
                w.Reflect();
            }
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }
    private static byte? NativeDamage(Sprite attacker)
    {
        return attacker is INativeWeaponAttack
        { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2, NativeWeaponIndex: < 38 } native
        ? (byte) Data.Art.OriginalAnimation.Read(0x06F4C8 + native.NativeWeaponIndex, true) : null;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        return !UsesGenericController && NativeDamage(attacker) is byte value && value < 128 ? value : base.GetWeaponDamage(attacker, damage);
    }

    protected override bool OnBreak()
    {
        if (UsesGenericController || Control == null)
            return base.OnBreak();
        if (Control.Death?.Finished == true)
            return true;
        if (Control.Death != null)
            return false;
        Control.BeginDeath();
        if (Health != 0)
            Health = 0;
        Visible = false;
        ContactDamage = 0;
        return false;
    }
    protected override void OnExplode()
    {
        if (UsesGenericController)
            base.OnExplode();
    }
    protected override void DropItems()
    {
        if (UsesGenericController)
        {
            base.DropItems();
            return;
        }
        // Source row4 consumes one random value even when no item is selected.
        switch (CannonDriverDrop.Select((byte) Engine.RNG.NextValue()))
        {
            case CannonDriverDropKind.SmallHealth:
                Engine.DropSmallHealthRecover(PixelOrigin, Consts.ITEM_DURATION_FRAMES);
                break;
            case CannonDriverDropKind.BigHealth:
                Engine.DropBigHealthRecover(PixelOrigin, Consts.ITEM_DURATION_FRAMES);
                break;
        }
    }
    protected override Box GetHitbox()
    {
        return UsesGenericController ? base.GetHitbox() : new(-19, -40, 28, 66);
    }

    protected override void DoPhysics()
    {
    }
    protected override void OnDeath()
    {
        if (Control != null)
        {
            var dispatcher = Engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault();
            if (dispatcher != null)
            {
                if (Control.Slot.Address != 0)
                    dispatcher.StoreCannonDriverRetainedHealth(this, Control.CulledHealth ?? unchecked((byte) (int) Health));
                dispatcher.ReleaseEnemySlot(this);
            }
            Control.Kill();
        }
        base.OnDeath();
    }
}
