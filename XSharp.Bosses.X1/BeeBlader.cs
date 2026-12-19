using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

public sealed class BeeBlader : Engine.Entities.Enemies.Minibosses.BeeBlader.BeeBlader, ICameraUpdateObserver
{
    internal static readonly EnemyDefinition Data = new(typeof(BeeBlader),
        new(EnemyMotion.Fly, Health: 32, Damage: 4), nativeAnimation: true);
    [Property] public int DeckCenterX { get; set; }
    [Property] public int DeckSurfaceY { get; set; }
    [Property] public int LandingSurfaceY { get; set; } = 592;

    [Output("OnDeckBreak")] public event EntityEvent DeckBreak;
    [Output("OnDeckLand")] public event EntityEvent DeckLand;
    public delegate void WreckEvent(BeeBlader source, [XSharp.Engine.IO.OutputValue] int remainingRecoil);
    [Output("OnWreckSettle")] public event WreckEvent WreckSettle;
    internal BeeBladerMotion Motion { get; private set; }
    private EntityReference<BeeBladerDeck> deck;
    private FixedSingle previousLeft, previousRight, publishedLeft, publishedRight;
    private bool ownsLock;
    private int breakDelay;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<BeeBladerShot>();
        Engine.PrecacheEntityAssets<BeeBladerDeck>();
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
        if (Engine.Content.GetDefaultActorType(OriginalGame.X1, 0x27) is { } child)
            Engine.PrecacheEntityAssets(child);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    public override bool CanSpawnFromProximity() => base.CanSpawnFromProximity() &&
        (Engine.Player == null || Engine.Player.Origin.X.Floor() <= Origin.X.Floor());

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Animating = false;
        Invincible = true;
        ContactDamage = 0;
        Health = 32;
        Motion = new(Origin.X.RawValue >> 8);
        breakDelay = 0;
        deck = null;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (Engine.Player is { } player && player.Origin.X.Floor() > (Motion.X >> 8))
        {
            RetireForProximity();
            return;
        }
        Present();
        var bounds = Engine.CameraConstraintsBox;
        previousLeft = publishedLeft = bounds.Left;
        previousRight = publishedRight = bounds.Right;
        ownsLock = true;
    }

    protected override Box GetHitbox() => Motion?.Phase == BeeBladerPhase.Wreck
        ? new(-50, -31, 100, 46) : new(-44, -21, 90, 50);

    internal static bool UsesX1Timing => Engine.CurrentGame == OriginalGame.X1 &&
        Engine.PlayerProfile.SourceGame == OriginalGame.X1 && Engine.UpdatePlayerPhysicsBeforeActors;
    public override bool OwnsWeaponCollisionPass => UsesX1Timing;

    protected override void OnContactDamage(Player player)
    {
        if (!UsesX1Timing)
            base.OnContactDamage(player);
    }

    private int ResolveDamage()
    {
        // Rev 1 $82:BC51 checks the player, then active weapons at the new position.
        Origin = (FixedSingle.FromSubpixels(Motion.X), FixedSingle.FromSubpixels(Motion.Y));
        if (Engine.Player is { Alive: true, MarkedToRemove: false, NoClip: false } player &&
            X2BusterControl.Intersects(Hitbox, player.Hitbox))
            base.OnContactDamage(player);
        CheckOriginalWeapons();
        return Motion.Health - Health.Floor();
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: < 30 } attack
            ? X1EnemyDamageData.Standard[attack.NativeWeaponIndex] : base.GetWeaponDamage(attacker, damage);

    // Zero HP starts the crash. Keep the actor and lock until the second landing.
    protected override bool OnBreak() => false;
    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Player is not { } player || MarkedToRemove)
            return;
        var m = Motion;
        if (m.Phase != BeeBladerPhase.Wreck && player.Origin.X - Origin.X >= 512)
        {
            RetireForProximity();
            return;
        }
        if (breakDelay > 0 && --breakDelay == 0)
            DeckBreak?.Invoke(this);

        var muzzle = Origin.RoundToFloor();
        int deployed = m.Phase == BeeBladerPhase.Deploy && (m.Step == 0 || m.Timer == 1)
            ? Engine.Entities.OfType<ContentEnemy>().Count(e => e.Alive && e.SoundGame == OriginalGame.X1 && e.Definition.Art.EventId == 0x27)
            : 0;
        bool native = UsesX1Timing;
        int clock = native ? player.X1LogicPhase : (int)Engine.FrameCounter;
        // Explosions are possible only on even ticks, when recoil cannot change X.
        if (native && m.Phase == BeeBladerPhase.Wreck &&
            m.WreckExplosion(clock, player.X1EightTickBoundary, Engine.RNG.NextValue) is { } effect)
        {
            PlayNativeSound(effect.Sound, "Bee Blader wreck explosion");
            Engine.SpawnX1ImpactExplosion((effect.X, effect.Y));
        }
        var action = m.Advance(player.Origin.X.Floor(), clock,
            m.Health - Health.Floor(), m.Choosing ? Engine.RNG.NextValue() : 0,
            deployed, DeckSurfaceY, LandingSurfaceY, resolveDamage: native ? ResolveDamage : null);
        Present();
        // $82:BCCD checks the downward speed before either bounce replaces it.
        if ((m.Step >= 2 && m.Upward < 0 || action is BeeBladerAction.BreakDeck or BeeBladerAction.Bounce or BeeBladerAction.Finish) &&
            m.Health == 0 && player.Alive && !player.Dying && !player.GodMode && !player.NoClip &&
            player.Landed && (Origin.RoundToFloor() + new Box(-40, 2, 80, 16)).IsOverlaping(player.Hitbox.RoundOriginToFloor()))
            player.Die();
        switch (action)
        {
            case BeeBladerAction.Round:
                PlayNativeSound(0x1D, "Bee Blader burst");
                BeeBladerShot.Fire(this, muzzle + (-52, 28), false);
                break;
            case BeeBladerAction.Missile:
                PlayNativeSound(0x1E, "Bee Blader missile");
                BeeBladerShot.Fire(this, muzzle + (-24, 11), true);
                break;
            case BeeBladerAction.Deploy:
                if (Engine.Entities.Count < Consts.MAX_ENTITIES - 1 &&
                    Engine.Content.TryCreate(OriginalGame.X1, 0x27, Engine, 0, muzzle + (29, 27), out var child) && child != null)
                {
                    child.Unplace();
                    child.Spawn();
                }
                break;
            case BeeBladerAction.Fall:
                PlayNativeSound(0x21, "Bee Blader crash");
                break;
            case BeeBladerAction.BreakDeck:
                PlayNativeSound(0x22, "Bee Blader impact");
                if (native)
                    Engine.BeginBeeBladerImpactShake(landing: false);
                breakDelay = 2;
                if (Engine.Entities.Count < Consts.MAX_ENTITIES)
                {
                    deck = Engine.Entities.Create<BeeBladerDeck>();
                    deck.Target.Launch(this, (DeckCenterX, DeckSurfaceY + 24));
                }
                else
                    DeckLand?.Invoke(this);
                break;
            case BeeBladerAction.Finish:
                // The authored patch assumes all 32 HP of recoil have been spent.
                WreckSettle?.Invoke(this, m.Recoil);
                Kill();
                break;
        }
        if (!native && m.Phase == BeeBladerPhase.Wreck && m.Step >= 2 && !MarkedToRemove &&
            (clock & (m.Step == 2 ? 3 : 7)) == 0 &&
            Engine.Entities.Count < Consts.MAX_ENTITIES)
            Engine.SpawnExplosion(Origin + ((Engine.RNG.NextValue() & 63) - 32, (Engine.RNG.NextValue() & 31) - 16),
                XSharp.Engine.Entities.Effects.ExplosionEffectSound.NONE);
    }

    internal void LandDeck()
    {
        if (UsesX1Timing)
            Engine.BeginBeeBladerImpactShake(landing: true);
        PlayNativeSound(0x25, "Bee Blader deck landing");
        DeckLand?.Invoke(this);
    }

    private void Present()
    {
        var m = Motion;
        Origin = (FixedSingle.FromSubpixels(m.X), FixedSingle.FromSubpixels(m.Y));
        Velocity = (0, FixedSingle.FromSubpixels(-m.Upward));
        Invincible = m.Phase is BeeBladerPhase.Waiting or BeeBladerPhase.Descent or BeeBladerPhase.Wreck;
        ContactDamage = Invincible ? 0 : 4;
        SetCurrentAnimationByName("Original", m.Image);
        Animating = false;
    }

    public void OnCameraUpdated()
    {
        if (!OwnsBounds() || MarkedToRemove)
            return;
        var camera = Engine.Camera;
        int left = camera.Left.Floor();
        var nextLeft = System.Math.Min(Motion.LockLeft, left + 2);
        var nextRight = System.Math.Max(Motion.LockLeft, left - 2) + camera.Width;
        if (nextLeft != publishedLeft || nextRight != publishedRight)
            SetBounds(nextLeft, nextRight);
    }

    private bool OwnsBounds()
    {
        var box = Engine.CameraConstraintsBox;
        return ownsLock = ownsLock && box.Left == publishedLeft && box.Right == publishedRight;
    }

    private void SetBounds(FixedSingle left, FixedSingle right)
    {
        var box = Engine.CameraConstraintsBox;
        Engine.SetCameraConstraints(Engine.CameraConstraintsOrigin, Engine.CameraConstraints.ToArray(),
            new CameraConstraintRequest(left, right, box.Top, box.Bottom, CameraConstraintEdges.All));
        publishedLeft = left;
        publishedRight = right;
    }

    protected override void OnDeath()
    {
        if (OwnsBounds())
            SetBounds(previousLeft, previousRight);
        ownsLock = false;
        deck?.Target?.Kill();
        base.OnDeath();
    }
}
