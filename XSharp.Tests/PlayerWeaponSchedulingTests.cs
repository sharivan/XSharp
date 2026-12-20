using Moq;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

public sealed partial class PlayerWeaponSchedulingTests : IDisposable
{
    public sealed class Pilot : Player
    {
        public Action? Update
        {
            get; set;
        }
        public Action? Complete
        {
            get; set;
        }
        public int Updates
        {
            get; private set;
        }
        protected override void OnCreate()
        {
        }
        protected override void OnFrame()
        {
            Update?.Invoke();
            Updates++;
        }
        protected override void OnPostThink()
        {
            Complete?.Invoke();
        }

        protected override Box GetHitbox()
        {
            return (0, 0, 2, 2);
        }
    }

    public sealed class Shot : Weapon
    {
        public bool LateWeaponPass { get; set; }
        internal override bool DelaysWeaponPassUntilAfterItems => LateWeaponPass;
        public Action? Update
        {
            get; set;
        }
        public Action? Complete
        {
            get; set;
        }
        public int Updates
        {
            get; private set;
        }
        public void SetShooter(Player player)
        {
            Shooter = player;
        }

        protected override void OnCreate()
        {
            base.OnCreate();
        }

        protected override void OnCreateResources()
        {
        }
        protected override Box GetHitbox()
        {
            return (0, 0, 2, 2);
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            CheckCollisionWithWorld = false;
            CheckCollisionWithSolidSprites = false;
        }
        protected override void OnFrame()
        {
            if (Alive)
            {
                Update?.Invoke();
                Updates++;
            }
        }
        protected override void OnPostThink()
        {
            Complete?.Invoke();
        }
    }

    public sealed class Observer : Entity
    {
        public Action? Update
        {
            get; set;
        }
        public int Priority
        {
            get; set;
        }
        public bool Late
        {
            get; set;
        }
        public override bool UpdateAfterCamera => Late;
        public override int ControllerPriority => Priority;
        protected override Box GetHitbox()
        {
            return (0, 0, 2, 2);
        }

        protected override void OnFrame()
        {
            Update?.Invoke();
        }
    }

    public sealed class LateEffect : Sprite
    {
        public override bool InitializeInCurrentUpdate => true;
        public bool Late
        {
            get; set;
        }
        public override bool UpdateAfterCamera => Late;
        public Action? SpawnAction
        {
            get; set;
        }
        public int Initializations
        {
            get; private set;
        }
        public int Updates
        {
            get; private set;
        }
        protected override void OnCreate()
        {
            base.OnCreate();
        }

        protected override void OnCreateResources()
        {
        }
        protected override Box GetHitbox()
        {
            return Box.EMPTY_BOX;
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            CheckCollisionWithWorld = false;
            CheckCollisionWithSolidSprites = false;
            Initializations++;
            SpawnAction?.Invoke();
        }
        protected override void OnFrame()
        {
            Updates++;
        }
    }

    public sealed class CameraObserver : Entity, ICameraUpdateObserver, IPlayerUpdateObserver
    {
        public Action? Update
        {
            get; set;
        }
        protected override Box GetHitbox()
        {
            return Box.EMPTY_BOX;
        }

        public void OnCameraUpdated()
        {
            Update?.Invoke();
        }

        public Action? Before
        {
            get; set;
        }
        public Action? After
        {
            get; set;
        }
        public void BeforePlayerUpdate(Player player)
        {
            Before?.Invoke();
        }

        public void AfterPlayerMotion(Player player)
        {
            After?.Invoke();
        }
    }

    private readonly BaseEngine engine = new Mock<BaseEngine>().Object;
    private readonly EntitySet<Entity> alive = new();
    private readonly List<string> order = new();
    private readonly Pilot player;
    private readonly Observer enemy;

    public PlayerWeaponSchedulingTests()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine);
        typeof(BaseEngine).GetProperty("Entities")!.SetValue(engine, new EntityFactory());
        Set("aliveEntities", alive);
        Set("spawnedEntities", new EntitySet<Entity>());
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        Set("sprites", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Sprite>()).ToArray());
        Set("huds", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<XSharp.Engine.Entities.HUD.HUD>()).ToArray());
        Set("partition", new Partition<Entity>(new Box(0, 0, 768, 768), 3, 3));
        Set("precacheActions", new Dictionary<string, PrecacheAction>(new[] { typeof(Pilot), typeof(Shot), typeof(RecoveryDrop), typeof(Observer), typeof(CameraObserver), typeof(SnesObjectPoolController), typeof(LateEffect) }
            .Select(type => new KeyValuePair<string, PrecacheAction>(type.AssemblyQualifiedName!, new PrecacheAction(type) { Called = true }))));
        // Allocate the enemy first: explicit phases must work independently of entity allocation order.
        enemy = engine.Entities.Create<Observer>();
        player = engine.Entities.Create<Pilot>();
        player.Alive = true;
        alive.Add(enemy);
        alive.Add(player);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        player.Update = () => order.Add("player");
        enemy.Update = () => order.Add("enemy");
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void SelectedPhaseUpdatesOwnedShotsExactlyOnceBeforeOtherControllers(bool selected, bool existing)
    {
        engine.UpdatePlayerWeaponsAfterPlayer = selected;
        Shot? shot = null;
        Shot Create()
        {
            Shot value = engine.Entities.Create<Shot>();
            value.SetShooter(player);
            value.Update = () => order.Add("shot");
            return value;
        }
        if (existing)
        {
            shot = Create();
            shot.Alive = true;
            alive.Add(shot);
        }
        else
            player.Update = () => { order.Add("player"); shot = Create(); shot.Spawn(); };

        engine.AdvanceEntityControllers(spritesFrozen: false);

        Assert.NotNull(shot);
        Assert.Equal(selected ? new[] { "player", "shot", "enemy" } :
            existing ? new[] { "enemy", "player", "shot" } : new[] { "enemy", "player" }, order);
        Assert.Equal(selected || existing ? 1 : 0, shot.Updates);
        Assert.Equal(!selected && !existing, shot.Spawning);
        Assert.Equal(selected || existing, shot.Alive);
        Assert.Equal(1, player.Updates);
        Assert.Equal(!selected && !existing, engine.spawnedEntities.Contains(shot));
        if (selected && !existing)
            Assert.Contains(shot, engine.GetSprites(shot.Layer));
    }

    [Fact]
    public void X3RunsNewPlayerShotsBeforeEarlierAllocatedReceiversByDefault()
    {
        engine.PlayerProfile = XSharp.Engine.Players.PlayerProfile.X3;
        Assert.False(engine.UpdatePlayerWeaponsAfterPlayer);
        player.Update = () =>
        {
            order.Add("player");
            Shot drill = engine.Entities.Create<Shot>();
            drill.SetShooter(player);
            drill.Update = () => order.Add("drill");
            drill.Spawn();
        };
        engine.AdvanceEntityControllers(false);
        Assert.Equal(new[] { "player", "drill", "enemy" }, order);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3ExistingWeaponOrderRespectsTheLatePool(bool late)
    {
        engine.PlayerProfile = XSharp.Engine.Players.PlayerProfile.X3;
        Shot shot = engine.Entities.Create<Shot>();
        shot.SetShooter(player);
        shot.LateWeaponPass = late;
        shot.Update = () => order.Add("shot");
        shot.Alive = true;
        alive.Add(shot);
        engine.AdvanceEntityControllers(false);
        Assert.Equal(late ? new[] { "player", "enemy", "shot" } : new[] { "player", "shot", "enemy" }, order);
    }

    [Fact]
    public void DoesNotActivatePendingEffectsOrChangeWeaponPhaseForAnotherShooter()
    {
        engine.UpdatePlayerWeaponsAfterPlayer = true;
        Pilot other = engine.Entities.Create<Pilot>();
        Shot shot = engine.Entities.Create<Shot>();
        shot.SetShooter(other);
        shot.Spawn();
        Observer effect = engine.Entities.Create<Observer>();
        effect.Spawn();
        engine.AdvanceEntityControllers(spritesFrozen: false);
        Assert.Equal(new[] { "player", "enemy" }, order);
        Assert.True(shot.Spawning);
        Assert.True(effect.Spawning);
        Assert.Equal(2, engine.spawnedEntities.Count);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OptedInEffectsInitializeAfterControllersWithoutRunningAnExtraUpdate(bool playerFirst)
    {
        engine.UpdatePlayerWeaponsAfterPlayer = playerFirst;
        LateEffect? effect = null;
        enemy.Update = () =>
        {
            order.Add("enemy");
            if (effect != null)
                return;
            effect = engine.Entities.Create<LateEffect>();
            effect.SpawnAction = () => order.Add("initialize");
            effect.Spawn();
        };
        engine.AdvanceEntityControllers(false);
        Assert.Equal(playerFirst ? new[] { "player", "enemy", "initialize" } : new[] { "enemy", "player", "initialize" }, order);
        Assert.NotNull(effect);
        Assert.True(effect.Alive);
        Assert.False(effect.Spawning);
        Assert.DoesNotContain(effect, (IEnumerable<Entity>) engine.spawnedEntities);
        Assert.Contains(effect, engine.GetSprites(effect.Layer));
        Assert.Equal(0, effect.Updates);
        engine.AdvanceEntityControllers(false);
        Assert.Equal(1, effect.Initializations);
        Assert.Equal(1, effect.Updates);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LateEffectInitializationRespectsFrozenSpriteExceptions(bool exempt)
    {
        LateEffect effect = engine.Entities.Create<LateEffect>();
        effect.Spawn();
        if (exempt)
            ((EntitySet<Sprite>) typeof(BaseEngine).GetField("freezingSpriteExceptions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!).Add(effect);
        engine.AdvanceEntityControllers(true);
        Assert.Equal(exempt, effect.Alive);
        Assert.Equal(!exempt, effect.Spawning);
        Assert.Equal(exempt ? 1 : 0, effect.Initializations);
        Assert.Equal(0, effect.Updates);
    }

    [Fact]
    public void SpawnsRequestedByALateInitializerWaitForTheFollowingUpdate()
    {
        LateEffect? child = null;
        LateEffect parent = engine.Entities.Create<LateEffect>();
        parent.SpawnAction = () => { child = engine.Entities.Create<LateEffect>(); child.Spawn(); };
        parent.Spawn();
        engine.AdvanceEntityControllers(false);
        Assert.NotNull(child);
        Assert.True(child.Spawning);
        Assert.False(child.Alive);
        Assert.Equal(1, parent.Initializations);
        engine.AdvanceEntityControllers(false);
        Assert.False(child.Spawning);
        Assert.True(child.Alive);
        Assert.Equal(1, parent.Initializations);
        Assert.Equal(1, child.Initializations);
        Assert.Equal(0, child.Updates);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CameraDependentControllersRunOnceAfterTheCameraInBothSchedulingModes(bool playerFirst)
    {
        engine.UpdatePlayerWeaponsAfterPlayer = playerFirst;
        bool cameraUpdated = false;
        int updates = 0;
        enemy.Late = true;
        enemy.Update = () => { Assert.True(cameraUpdated); order.Add("late"); updates++; };
        engine.AdvanceEntityControllers(false);
        Assert.Equal(new[] { "player" }, order);
        cameraUpdated = true;
        order.Add("camera");
        engine.AdvanceAfterCameraControllers(false);
        Assert.Equal(new[] { "player", "camera", "late" }, order);
        Assert.Equal(1, updates);
    }

    [Fact]
    public void CameraDependentEffectsWaitForTheirOwnInitializationPhase()
    {
        LateEffect effect = engine.Entities.Create<LateEffect>(new
        {
            Late = true
        });
        effect.SpawnAction = () => order.Add("initialize-after-camera");
        effect.Spawn();
        engine.AdvanceEntityControllers(false);
        Assert.False(effect.Alive);
        Assert.True(effect.Spawning);
        order.Add("camera");
        engine.AdvanceAfterCameraControllers(false);
        Assert.True(effect.Alive);
        Assert.False(effect.Spawning);
        Assert.Equal(0, effect.Updates);
        Assert.Equal(new[] { "enemy", "player", "camera", "initialize-after-camera" }, order);
        engine.AdvanceEntityControllers(false);
        Assert.Equal(0, effect.Updates);
        engine.AdvanceAfterCameraControllers(false);
        Assert.Equal(1, effect.Updates);
        Assert.Equal(1, effect.Initializations);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CameraDependentSpriteInitializationRespectsFrozenExceptions(bool exempt)
    {
        LateEffect effect = engine.Entities.Create<LateEffect>(new
        {
            Late = true
        });
        effect.Spawn();
        if (exempt)
            ((EntitySet<Sprite>) typeof(BaseEngine).GetField("freezingSpriteExceptions", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!).Add(effect);
        engine.AdvanceEntityControllers(true);
        engine.AdvanceAfterCameraControllers(true);
        Assert.Equal(exempt, effect.Alive);
        Assert.Equal(!exempt, effect.Spawning);
        Assert.Equal(exempt ? 1 : 0, effect.Initializations);
        Assert.Equal(0, effect.Updates);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FrozenSpritesRetainTheExceptionFilter(bool playerExempt)
    {
        engine.UpdatePlayerWeaponsAfterPlayer = true;
        if (playerExempt)
            ((EntitySet<Sprite>) typeof(BaseEngine).GetField("freezingSpriteExceptions", BindingFlags.Instance | BindingFlags.NonPublic)!
                .GetValue(engine)!).Add(player);
        Shot shot = engine.Entities.Create<Shot>();
        shot.SetShooter(player);
        shot.Spawn();
        engine.AdvanceEntityControllers(spritesFrozen: true);
        Assert.Equal(playerExempt ? new[] { "player", "enemy" } : new[] { "enemy" }, order);
        Assert.True(shot.Spawning);
        Assert.False(shot.Alive);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void PlayerFreezeTransitionsAffectTheFollowingWeaponOnTheSameUpdate(bool freezing)
    {
        engine.UpdatePlayerWeaponsAfterPlayer = true;
        Shot shot = engine.Entities.Create<Shot>();
        shot.SetShooter(player);
        shot.Alive = true;
        alive.Add(shot);
        shot.Update = () => order.Add("shot");
        if (!freezing)
            engine.FreezeSprites(player);
        player.Update = () => { order.Add("player"); if (freezing) engine.FreezeSprites(player); else engine.UnfreezeSprites(); };
        engine.AdvanceEntityControllers(spritesFrozen: !freezing);
        Assert.Equal(freezing ? 0 : 1, shot.Updates);
        Assert.Equal(freezing, engine.FreezingSprites);
    }

    [Fact]
    public void PlayerObserversBracketControlAndCompletedMotionBeforeShotsAndActors()
    {
        engine.UpdatePlayerPhysicsBeforeActors = true;
        CameraObserver observer = engine.Entities.Create<CameraObserver>();
        observer.Before = () => order.Add("before");
        observer.After = () => order.Add("after");
        alive.Add(observer);
        player.Complete = () => order.Add("motion");
        player.Update = () =>
        {
            order.Add("player");
            Shot shot = engine.Entities.Create<Shot>();
            shot.SetShooter(player);
            shot.Update = () => order.Add("shot");
            shot.Spawn();
        };
        engine.AdvanceEntityControllers(false);
        Assert.Equal(new[] { "before", "player", "motion", "after", "shot", "enemy" }, order);
    }

    [Fact]
    public void IndependentContentModulesShareOneNativePoolAndCannotOverlapRanges()
    {
        var first = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40);
        var second = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40);
        Assert.Same(first, second);
        Assert.Same(first.Pool, second.Pool);
        Assert.Single(engine.Entities.OfType<SnesObjectPoolController>());
        Assert.Single(engine.spawnedEntities);
        Assert.Throws<InvalidOperationException>(() => SnesObjectPoolController.GetOrCreate(engine, 0x1838, 32, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => SnesObjectPoolController.GetOrCreate(engine, -1, 32, 40));
    }

    private void Set(string field, object value)
    {
        typeof(BaseEngine).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, value);
    }

    [Fact]
    public void SparseEntitySetCopyPreservesDistinctEntitiesAndDestinationBounds()
    {
        engine.Entities.Create<Observer>();
        engine.Entities.Create<Observer>();
        Observer last = engine.Entities.Create<Observer>();
        alive.Add(last);
        Assert.Equal(new Entity[] { enemy, player, last }, alive.ToArray());
        var target = new Entity[5];
        ((ICollection<Entity>) alive).CopyTo(target, 1);
        Assert.Null(target[0]);
        Assert.Null(target[4]);
        Assert.Equal(new Entity[] { enemy, player, last }, target[1..4]);
        Assert.Throws<ArgumentNullException>(() => ((ICollection<Entity>) alive).CopyTo(null!, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => ((ICollection<Entity>) alive).CopyTo(target, -1));
        Assert.Throws<ArgumentException>(() => ((ICollection<Entity>) alive).CopyTo(new Entity[2], 0));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LateStageControllerRunsAfterPlayerAndActorsRegardlessOfAllocation(bool explicitWeaponPhase)
    {
        // The earlier-allocated entity represents a small-pool stage controller.
        enemy.Priority = 100;
        engine.UpdatePlayerWeaponsAfterPlayer = explicitWeaponPhase;
        engine.AdvanceEntityControllers(spritesFrozen: false);
        Assert.Equal(new[] { "player", "enemy" }, order);
    }

    [Fact]
    public void CameraObserversCanAllocateActorsWithoutUpdatingNewObserversInTheSamePhase()
    {
        CameraObserver observer = engine.Entities.Create<CameraObserver>();
        alive.Add(observer);
        observer.Update = () =>
        {
            order.Add("camera-stream");
            CameraObserver added = engine.Entities.Create<CameraObserver>();
            added.Update = () => order.Add("new-stream");
            alive.Add(added);
        };
        engine.NotifyCameraUpdated();
        Assert.Equal(new[] { "camera-stream" }, order);
        engine.NotifyCameraUpdated();
        Assert.Equal(new[] { "camera-stream", "camera-stream", "new-stream" }, order);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ActorEffectsReadTheCurrentMotionOnceInBothOrders(bool early)
    {
        engine.PlayerProfile = XSharp.Engine.Players.PlayerProfile.X3;
        engine.UpdatePlayerPhysicsBeforeActors = early;
        player.Complete = () => order.Add("motion");
        enemy.Update = () =>
        {
            order.Add("actor");
            engine.AfterPlayerMotion(p =>
            {
                Assert.Same(player, p);
                order.Add("pull");
            });
            engine.AfterPlayerMotion(_ => order.Add("contact"));
        };
        engine.AdvanceEntityControllers(false);
        engine.CompleteEntityPostThink(player);
        Assert.Equal(early
            ? new[] { "player", "motion", "actor", "pull", "contact" }
            : new[] { "player", "actor", "motion", "pull", "contact" }, order);
    }

    [Fact]
    public void SkippingPlayerMotionCannotCarryEffectsIntoTheNextUpdate()
    {
        engine.UpdatePlayerPhysicsBeforeActors = false;
        enemy.Update = () => engine.AfterPlayerMotion(_ => order.Add("stale"));
        engine.AdvanceEntityControllers(false);
        enemy.Update = null;
        engine.BeginEntityUpdateFrame();
        engine.AdvanceEntityControllers(false);
        engine.CompleteEntityPostThink(player);
        Assert.DoesNotContain("stale", order);
    }

    [Fact]
    public void ActorAiSeesCompletedPlayerAndWeaponMotionWithoutADuplicateLateUpdate()
    {
        engine.UpdatePlayerPhysicsBeforeActors = true;
        Shot shot = engine.Entities.Create<Shot>();
        shot.SetShooter(player);
        shot.Alive = true;
        alive.Add(shot);
        player.Complete = () => order.Add("player-motion");
        shot.Update = () => order.Add("shot");
        shot.Complete = () => order.Add("shot-motion");
        engine.AdvanceEntityControllers(spritesFrozen: false);
        Assert.Equal(new[] { "player", "player-motion", "shot", "shot-motion", "enemy" }, order);
        engine.CompleteEntityPostThink(player);
        engine.CompleteEntityPostThink(shot);
        Assert.Equal(5, order.Count);
    }
    public void Dispose()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, null);
    }
}
