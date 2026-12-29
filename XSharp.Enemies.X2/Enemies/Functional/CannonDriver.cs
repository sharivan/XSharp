using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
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

/// <summary>The opening deployment waits for the bike. Stationary deployments operate independently.</summary>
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
    public bool FollowIntroBike
    {
        get => GetConfigurationValue(nameof(FollowIntroBike), false);
        internal set => SetConfigurationValue(nameof(FollowIntroBike), value);
    }
    public override EnemyDefinition Definition => Data;
    public override bool ReflectCrystalHunter => true; // $06:F4CF, row3 column07 =80.
    public override bool UsesGenericController =>
        Deployment is not (CannonDriverDeployment.Stationary or CannonDriverDeployment.AlternateStationary) &&
        !(Deployment == CannonDriverDeployment.Introductory && FollowIntroBike);
    [NotSerializable] private CannonDriverControl? control;
    [NotSerializable] private bool checkingWeapons;
    private CannonDriverControl? Control => control ??= Engine.Entities.OfType<CannonDriverControl>()
        .FirstOrDefault(c => !c.MarkedToRemove && c.Body?.Target == this);
    public override int ControllerAge => (int) FrameCounter;
    public override int ControllerPriority => 100 + (Control?.Slot.Address is > 0 ? (Control.Slot.Address - 0xD18) / 64 : 0);
    public CannonDriverOriginalState OriginalState => Control is { Intro: { } intro } scene
        ? new(true, scene.Death != null, intro.HeavyCount, 0, intro.Step, 0, 0, 0, scene.Death?.Timer ?? 0)
        : Control is { Motion: { } m } c
        ? new(true, c.Death != null, m.HeavyCount, m.LightCount, m.HeavyStep, m.HeavySelector, m.LightSelector, m.MovementSelector, c.Death?.Timer ?? 0) : default;
    // $03:8DBC starts the introduction at 10 HP. The stationary control at $03:8ED6 sets 40 HP.
    protected override EnemyProfile SelectProfile() =>
        UsesGenericController || Deployment == CannonDriverDeployment.Introductory ? Data.Profile : Data.Profile with { Health = 40 };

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
        Engine.PrecacheEntityAssets<X2IntroBike>();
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
        // DA22 does not own HP27. The control writes 10 or 40 on its first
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
        if (FrameCounter == 0 || Control is not { } c)
            return;
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        if (c.Death is { } death)
        {
            c.Shake?.Advance();
            death.Advance(dispatcher.CurrentLogicCounter, Engine.RNG.NextValue, dispatcher.SpawnSilentExplosion,
                cue => Engine.PlayCommonSound(XSharp.Engine.Players.CommonAudioAction.EnemyExplosion, SoundGame,
                    "Cannon Driver destruction burst", GetType().FullName, cue));
            Visible = death.RequestsDraw && InsideDrawWindow();
            ContactDamage = 0;
            if (death.Finished)
                Break();
            return;
        }
        if (c.Intro is { } intro)
            AdvanceIntro(dispatcher, c, intro);
        else
        {
            var m = c.Motion;
            m.Advance(launch => launch.Id == 1 ? dispatcher.SpawnCannonDriverHeavy(launch, m.Facing, c) : dispatcher.SpawnCannonDriverLight(launch, m.Facing, c),
                cue => PlayNativeSound(cue, cue == 1 ? "Cannon Driver light cannon" : "Cannon Driver heavy cannon"),
                dispatcher.CurrentLogicCounter, Engine.Player?.PixelOrigin ?? Origin);
            if (m.ResetsHealth)
                Health = 40;
        }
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
    private void AdvanceIntro(X2ActorDispatcher dispatcher, CannonDriverControl owner, CannonDriverIntroMotion intro)
    {
        if (intro.ClearsResourceFlags)
            PaletteName = Data.Key;
        CannonDriverAmbient? ambient = null;
        intro.AdvanceOnTerrain(dispatcher.CurrentLogicCounter, dispatcher.IntroBikeReleased,
            part => dispatcher.SpawnCannonDriverFragment(intro.Origin, Direction.LEFT, part),
            () => (ambient = dispatcher.ReserveCannonDriverAmbient()) != null, Engine.RNG.NextValue,
            p => ambient!.Emit(p), dispatcher.SpawnSilentExplosion, ReadIntroTerrain,
            launch => dispatcher.SpawnCannonDriverHeavy(launch, Direction.LEFT, owner),
            cue =>
            {
                if (cue == 0x24)
                    PlayNativeSound(cue, "Cannon Driver heavy cannon");
                else
                    Engine.PlayCommonSound(XSharp.Engine.Players.CommonAudioAction.EnemyExplosion, SoundGame,
                        "Cannon Driver launch burst", GetType().FullName, cue);
            });
        if (intro.InitializesHealthAndCollider)
            Health = 10;
        if (intro.ClearsResourceFlags)
            PaletteName = "flashingPalette";
        // $03:8E57 starts the vertical clock. $00:E135 decrements it before sampling.
        if (intro.RequestsShake)
            owner.Shake!.Begin(30, 3, 1);
        owner.Shake!.Advance();
    }

    private byte ReadIntroTerrain(Vector point)
    {
        // The opening uses empty space and flat blocks. Keep edited maps on the same bounded path.
        var tile = Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET);
        return tile?.CollisionData.IsSolidBlock() == true ? (byte) CollisionData.SOLID : (byte) 0;
    }

    private bool InsideDrawWindow()
    {
        return X2ActorCulling.IsInsideLargeDrawWindow(Origin.X.Floor(), Origin.Y.Floor(), Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
    }

    private void Sync()
    {
        if (Control!.Intro is { } intro)
        {
            Origin = intro.Origin;
            Velocity = (FixedSingle.FromSubpixels(intro.Horizontal), FixedSingle.FromSubpixels(-intro.Upward));
            Direction = Direction.LEFT;
            SetCurrentAnimationByName("Original", intro.Animation.Frame);
            Animating = false;
            return;
        }
        var m = Control.Motion;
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
        if (UsesGenericController)
            return base.GetHitbox();
        return Deployment == CannonDriverDeployment.Introductory ? new(-28, -32, 32, 32) : new(-19, -40, 28, 66);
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
