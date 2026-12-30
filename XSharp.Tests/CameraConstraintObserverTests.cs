using Moq;
using System.Buffers.Binary;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Engine.World;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public sealed class CameraConstraintObserverTests : IDisposable
{
    public sealed class Observer : Entity, ICameraConstraintRequestObserver
    {
        public List<Box> Requests { get; } = [];
        public Action? AfterRequest
        {
            get; set;
        }
        protected override Box GetHitbox()
        {
            return Box.EMPTY_BOX;
        }

        public void OnCameraConstraintsRequested(Box bounds)
        {
            Requests.Add(bounds);
            AfterRequest?.Invoke();
        }
    }

    public sealed class EdgeObserver : Entity, ICameraConstraintRequestObserver
    {
        public List<CameraConstraintEdges> Edges { get; } = [];
        protected override Box GetHitbox()
        {
            return Box.EMPTY_BOX;
        }

        public void OnCameraConstraintsRequested(Box bounds)
        {
            Edges.Add(CameraConstraintEdges.All);
        }

        public void OnCameraConstraintsRequested(CameraConstraintRequest request)
        {
            Edges.Add(request.ChangedEdges);
        }
    }

    public sealed class LockProbe : XSharp.Engine.Entities.Triggers.CameraLockTrigger
    {
        public void Enter(Entity player) => OnStartTrigger(player);
        public void Pulse(Entity player) => OnTrigger(player);
    }

    [Fact]
    public void NativeCameraLocksReapplyWhileInsideAfterAnOverlappingLockChangesTheBounds()
    {
        var observer = Add();
        GetActions()[typeof(LockProbe).AssemblyQualifiedName!] = new PrecacheAction(typeof(LockProbe)) { Called = true };
        LockProbe first = engine.Entities.Create<LockProbe>(new { Origin = new Vector(100, 100) });
        LockProbe second = engine.Entities.Create<LockProbe>(new { Origin = new Vector(200, 100) });
        first.AddConstraint((0, 200));
        second.AddConstraint((0, 300));
        Player player = engine.Entities.Create<Player>();
        engine.CameraConstraintsBox = new Box(0, 0, 1024, 1024);
        first.Enter(player); first.Pulse(player);
        second.Enter(player); second.Pulse(player);
        Assert.Equal((FixedSingle)400, engine.CameraConstraintsBox.Bottom);
        first.Pulse(player);
        Assert.Equal((FixedSingle)300, engine.CameraConstraintsBox.Bottom);
        Assert.Equal((FixedSingle)300, observer.Requests.Last().Bottom);
    }

    [Theory]
    [InlineData("MinimumY", 512, 512, 1024)]
    [InlineData("MinimumY", 768, 768, 1024)]
    [InlineData("MaximumX", 2560, 0, 2560)]
    public void CameraLockPreservesExplicitEdgeIdentityIndependentOfTheTriggerCenter(string property, int value, int expectedMin, int expectedMax)
    {
        var observer = Add();
        GetActions()[typeof(LockProbe).AssemblyQualifiedName!] = new PrecacheAction(typeof(LockProbe)) { Called = true };
        LockProbe trigger = engine.Entities.Create<LockProbe>(new { Origin = new Vector(2680, 512) });
        var field = typeof(LockProbe).GetProperty(property);
        Assert.NotNull(field);
        field!.SetValue(trigger, (FixedSingle)value);
        Player player = engine.Entities.Create<Player>();
        engine.CameraConstraintsBox = new Box(0, 0, 4096, 1024);
        trigger.Enter(player);
        var bounds = engine.CameraConstraintsBox;
        Assert.Equal((FixedSingle)expectedMin, property == "MinimumY" ? bounds.Top : bounds.Left);
        Assert.Equal((FixedSingle)expectedMax, property == "MinimumY" ? bounds.Bottom : bounds.Right);
        Assert.Equal(bounds, Assert.Single(observer.Requests));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AdditionalCameraEffectsUseOnlyPlayerLimitApplications(bool repeat)
    {
        var observer = Add();
        GetActions()[typeof(LockProbe).AssemblyQualifiedName!] = new PrecacheAction(typeof(LockProbe)) { Called = true };
        LockProbe trigger = engine.Entities.Create<LockProbe>();
        trigger.ReapplyWhileTouching = repeat;
        trigger.MinimumX = 100;
        Player player = engine.Entities.Create<Player>();
        engine.CameraConstraintsBox = new Box(0, 0, 1024, 1024);
        int contacts = 0, effects = 0;
        trigger.TriggerEvent += (_, _) => contacts++;
        trigger.ApplyLimitsEvent += (_, actor) =>
        {
            Assert.Same(player, actor);
            Assert.Equal(effects, observer.Requests.Count);
            effects++;
        };
        trigger.Enter(observer);
        trigger.Pulse(observer);
        Assert.Equal(1, contacts);
        Assert.Equal(0, effects);
        trigger.Enter(player);
        Assert.Equal(1, effects);
        trigger.Pulse(player);
        Assert.Equal(2, contacts);
        Assert.Equal(repeat ? 2 : 1, effects);
        trigger.Enter(player);
        Assert.Equal(repeat ? 3 : 2, effects);
        Assert.Equal(effects, observer.Requests.Count);
    }

    [Fact]
    public void EntryOnlyLockDoesNotOverwriteAnOverlappingRequestUntilReentry()
    {
        var observer = Add();
        GetActions()[typeof(LockProbe).AssemblyQualifiedName!] = new PrecacheAction(typeof(LockProbe)) { Called = true };
        LockProbe trigger = engine.Entities.Create<LockProbe>();
        Assert.True(trigger.ReapplyWhileTouching);
        trigger.ReapplyWhileTouching = false;
        trigger.MinimumX = 100;
        Player player = engine.Entities.Create<Player>();
        engine.CameraConstraintsBox = new Box(0, 0, 1024, 1024);
        trigger.Enter(player);
        engine.CameraConstraintsBox = new Box(200, 0, 824, 1024);
        trigger.Pulse(player);
        Assert.Equal((FixedSingle)200, engine.CameraConstraintsBox.Left);
        Assert.Single(observer.Requests);
        trigger.Enter(player);
        Assert.Equal((FixedSingle)100, engine.CameraConstraintsBox.Left);
    }

    [Theory]
    [InlineData(7416, 256, 7424)]
    [InlineData(7672, 256, 7680)]
    [InlineData(4088, 320, 4096)]
    public void DoorRequestsOneViewportOnTheCrossingAxisOnly(int x, int width, int expected)
    {
        EdgeObserver observer = engine.Entities.Create<EdgeObserver>();
        active.Add(observer);
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(4, 32));
        Camera camera = engine.Entities.Create<Camera>(new { Width = (FixedSingle)width, Height = (FixedSingle)224 });
        engine.CameraConstraintsBox = new Box(0, 256, 8192, 512);
        var door = new XSharp.Engine.Entities.Objects.BossDoor { Origin = (x, 391) };
        door.LockDestination(camera);
        Assert.Equal(new Box(expected, 256, width, 512), engine.CameraConstraintsBox);
        Assert.Equal(CameraConstraintEdges.Left | CameraConstraintEdges.Right, Assert.Single(observer.Edges));
    }

    [Fact]
    public void FloorDoorKeepsHorizontalBoundsAndAllowsDownwardScrollAfterTheHandoff()
    {
        EdgeObserver observer = engine.Entities.Create<EdgeObserver>();
        active.Add(observer);
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(8, 32));
        Camera camera = engine.Entities.Create<Camera>(new { Width = (FixedSingle)256, Height = (FixedSingle)224 });
        engine.CameraConstraintsBox = new Box(6688, 0, 960, 768);
        var door = new XSharp.Engine.Entities.Objects.BossDoor
        {
            Origin = (7304, 759),
            Orientation = XSharp.Engine.Entities.Objects.BossDoorOrientation.HORIZONTAL,
            MaximumScroll = 1296
        };
        door.LockDestination(camera);
        Assert.Equal(new Box(6688, 767, 960, 1296 + 224 - 767), engine.CameraConstraintsBox);
        Assert.Equal(CameraConstraintEdges.Top | CameraConstraintEdges.Bottom, Assert.Single(observer.Edges));
        Assert.Equal(new XSharp.Math.Fixed.Geometry.Vector(7288, 759), door.Panel(0));
        Assert.Equal(new XSharp.Math.Fixed.Geometry.Vector(7320, 775), door.Panel(5));
    }

    private Dictionary<string, PrecacheAction> GetActions() =>
        (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;

    private readonly BaseEngine engine;
    private readonly EntitySet<Entity> active = [];
    public CameraConstraintObserverTests()
    {
        engine = new Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine);
        typeof(BaseEngine).GetProperty("Entities")!.SetValue(engine, new EntityFactory());
        void Set(string field, object value) => typeof(BaseEngine).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, value);
        Set("partition", new Partition<Entity>(new Box(0, 0, 768, 768), 3, 3));
        Set("aliveEntities", active);
        Set("cameraConstraints", new List<Vector>());
        Set("spriteSheetsByName", new Dictionary<string, int>());
        Set("precacheActions", new Dictionary<string, PrecacheAction>
        {
            [typeof(EdgeObserver).AssemblyQualifiedName!] = new PrecacheAction(typeof(EdgeObserver)) { Called = true },
            [typeof(Player).AssemblyQualifiedName!] = new PrecacheAction(typeof(Player)) { Called = true },
            [typeof(Camera).AssemblyQualifiedName!] = new PrecacheAction(typeof(Camera)) { Called = true },
            [typeof(Observer).AssemblyQualifiedName!] = new PrecacheAction(typeof(Observer)) { Called = true },
            [typeof(X3CameraBoundsController).AssemblyQualifiedName!] = new PrecacheAction(typeof(X3CameraBoundsController)) { Called = true },
            [typeof(CameraBoundsController).AssemblyQualifiedName!] = new PrecacheAction(typeof(CameraBoundsController)) { Called = true }
        });
    }

    private Observer Add()
    {
        Observer observer = engine.Entities.Create<Observer>(new
        {
            CheckTouchingEntities = false
        });
        active.Add(observer);
        return observer;
    }

    [Fact]
    public void EqualLevelRequestsAreObservableWhilePublishingEffectiveBoundsDoesNotCreateAnotherRequest()
    {
        var observer = Add();
        Box bounds = new(0, 0, 512, 512);
        engine.CameraConstraintsBox = bounds;
        engine.SetCameraConstraints(Vector.NULL_VECTOR, Array.Empty<Vector>());
        engine.SetCameraConstraints(Vector.NULL_VECTOR, Array.Empty<Vector>());
        Assert.Equal(new[] { bounds, bounds }, observer.Requests);
        engine.CameraConstraintsBox = new Box(16, 16, 496, 496);
        Assert.Equal(2, observer.Requests.Count);
    }

    [Fact]
    public void EveryObserverReceivesTheSameRequestEvenWhenAnotherPublishesEffectiveBounds()
    {
        var first = Add();
        var second = Add();
        Box bounds = new(0, 0, 512, 512);
        engine.CameraConstraintsBox = bounds;
        first.AfterRequest = () => engine.CameraConstraintsBox = new Box(16, 16, 496, 496);
        engine.SetCameraConstraints(Vector.NULL_VECTOR, Array.Empty<Vector>());
        Assert.Equal(bounds, Assert.Single(first.Requests));
        Assert.Equal(bounds, Assert.Single(second.Requests));
    }

    [Fact]
    public void NativeBoundaryTransitionsRequireExplicitX2GameplayOptIn()
    {
        var ordinary = new EnemyContentRegistry();
        ordinary.RegisterModule(new X2GameplayModule());
        Assert.Empty(ordinary.CreateLevelControllers(OriginalGame.X2, 4, engine));
        var precise = new EnemyContentRegistry();
        precise.RegisterModule(new X2GameplayModule { EnableNativeCameraBounds = true });
        Assert.IsType<CameraBoundsController>(Assert.Single(precise.CreateLevelControllers(OriginalGame.X2, 4, engine)));
        Assert.Empty(precise.CreateLevelControllers(OriginalGame.X1, 4, engine));
        Assert.Empty(precise.CreateLevelControllers(OriginalGame.X3, 4, engine));
    }

    private NativeCameraBoundsController CreatePolicy(X2CameraLimits effective, X2CameraLimits requested, bool x3 = false,
        bool initialize = true)
    {
        void Set(string name, object value) => typeof(BaseEngine).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(engine, value);
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(32, 16));
        Set("partition", new Partition<Entity>(new Box(0, 0, 8192, 4096), 3, 3));
        Camera camera = engine.Entities.Create<Camera>(new
        {
            Width = (FixedSingle) 256,
            Height = (FixedSingle) 224,
            CheckTouchingEntities = false
        });
        Player player = engine.Entities.Create<Player>(new
        {
            Origin = new Vector(5508, 300),
            CheckTouchingEntities = false
        });
        player.Alive = true;
        Set("camera", engine.Entities.GetReferenceTo(camera));
        Set("player", engine.Entities.GetReferenceTo(player));
        camera.FocusOn = player;
        camera.SetOrigin(new Vector(5380 + 128, 200 + 128), false);
        NativeCameraBoundsController policy = x3
            ? engine.Entities.Create<X3CameraBoundsController>().Target
            : engine.Entities.Create<CameraBoundsController>().Target;
        active.Add(policy);
        if (!initialize)
        {
            engine.CameraConstraintsBox = new Box(effective.MinX, effective.MinY,
                effective.MaxX - effective.MinX + camera.Width, effective.MaxY - effective.MinY + camera.Height);
            return policy;
        }
        var memory = new byte[X2SceneMemory.BytesPerFrame];
        void Word(int address, int value) => BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(address), (ushort) value);
        Word(0x1E62, 2);
        Word(0x1E64, 8);
        Word(0x1E66, effective.MinX);
        Word(0x1E68, effective.MaxX);
        Word(0x1E6A, effective.MinY);
        Word(0x1E6C, effective.MaxY);
        Word(0x1E6E, requested.MinX);
        Word(0x1E70, requested.MaxX);
        Word(0x1E78, requested.MinY);
        Word(0x1E7E, requested.MaxY);
        Word(0x1E80, 96);
        Word(0x1E82, 128);
        Word(0x1E84, 128);
        Word(0x1E86, 128);
        policy.ImportInitialState(memory);
        return policy;
    }

    [Fact]
    public void X2NativeFocusClipsTheBurnerAfterMotionAndPreservesEachFraction()
    {
        var core = new MMXCoreLoader();
        typeof(MMXCore).GetProperty("Type")!.SetValue(core, (byte)OriginalGame.X2);
        typeof(BaseEngine).GetField("mmx", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, core);
        var bounds = new X2CameraLimits(0, 768, 512, 760);
        var controller = CreatePolicy(bounds, bounds);
        var camera = engine.Camera;
        var player = engine.Player;
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        camera.SetOrigin((896, 640), false);
        player.Origin = (1015 + FixedSingle.FromSubpixels(28), 591 + FixedSingle.FromSubpixels(203));
        player.Velocity = (FixedSingle.FromSubpixels(1141), FixedSingle.FromSubpixels(237));
        var velocity = player.Velocity;

        // Moth Speed Burner 703..715. The aura sees the completed motion
        // before $00:E08F clips only the integer X at the right limit.
        Assert.True(camera.UsesX2HorizontalClip(player));
        foreach (int fraction in new[] { 145, 6, 123, 240, 101, 218, 79, 196, 57, 174, 35, 152 })
        {
            controller.BeforePlayerUpdate(player);
            var previous = player.Origin;
            player.Origin += velocity.XVector;
            camera.PostThink();
            controller.OnCameraUpdated();
            Assert.Equal((FixedSingle)768, camera.Left);
            Assert.Equal(1016 + FixedSingle.FromSubpixels(fraction), player.Origin.X);
            Assert.Equal(previous.Y, player.Origin.Y);
            Assert.Equal(previous, player.LastOrigin);
            Assert.Equal(velocity, player.Velocity);
        }

        // The movie comparator also sets the stage's own focus explicitly.
        engine.CameraFocusScreenBounds = (128, 96, 0, 32);
        Assert.True(camera.UsesX2HorizontalClip(player));
        engine.CameraFocusScreenBounds = (80, 64, 96, 48);
        Assert.False(camera.UsesX2HorizontalClip(player));
        engine.CameraFocusScreenBounds = null;
        Assert.True(camera.UsesX2HorizontalClip(player));
    }

    [Fact]
    public void X3CapsulePinsBeforeScrollAndRestoresTheUnfinishedDestination()
    {
        var requested = new X2CameraLimits(1024, 1024, 512, 1536);
        var controller = CreatePolicy(requested with { MaxY = 600 }, requested, x3: true);
        var camera = engine.Camera;
        camera.SetOrigin((1152, 684), false);
        engine.Player.Origin = (1200, 671);
        controller.BeforePlayerUpdate(engine.Player);
        var capsule = new XSharp.Engine.Entities.Objects.ArmorCapsule { CameraTarget = (1024, 512) };
        void Invoke(string name) => capsule.GetType().GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance)!
            .Invoke(capsule, null);
        Invoke("EnterCamera");
        Assert.Same(engine.Player, camera.FocusOn);
        Assert.Equal(512, controller.RequestedBounds.MaxY);
        Assert.Equal(600, controller.EffectiveBounds.MaxY);
        Assert.Null(engine.CameraFocusScreenBounds);
        for (int i = 0; i <= 22; ++i)
        {
            camera.PostThink();
            controller.OnCameraUpdated();
            Assert.Equal(556 - 2 * i, camera.Top.Floor());
            Assert.Equal(System.Math.Max(512, 554 - 2 * i), controller.EffectiveBounds.MaxY);
        }
        Invoke("ReleaseScene");
        Assert.Equal(requested, controller.RequestedBounds);
        controller.OnCameraUpdated();
        Assert.Equal(514, controller.EffectiveBounds.MaxY);
        camera.PostThink();
        Assert.Equal(514, camera.Top.Floor());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DoorArrivalBeforeCameraPassKeepsDestinationAndIndependentVerticalTransition(bool x3)
    {
        var source = new X2CameraLimits(5120, 5376, 200, 200);
        var controller = CreatePolicy(source, source with { MaxY = 512 }, x3);
        var camera = engine.Camera;
        camera.FocusOn = null;
        camera.NoConstraints = true;
        controller.BeforePlayerUpdate(engine.Player);
        var door = new XSharp.Engine.Entities.Objects.BossDoor { Origin = (5624, 343) };
        door.LockDestination(camera);
        camera.SetOrigin((5632 + 128, 200 + 128), false);
        engine.Player.Origin = (5660, 320);
        controller.CompleteDoorScroll(horizontalScroll: true);
        Assert.Equal(new X2CameraLimits(5632, 5632, 200, 200), controller.EffectiveBounds);
        Assert.Equal(512, controller.RequestedBounds.MaxY);

        // The door releases focus after the player pass. No BeforePlayerUpdate
        // can repair the room before this frame's camera clamp.
        camera.NoConstraints = false;
        camera.FocusOn = engine.Player;
        controller.OnCameraUpdated();
        Assert.Equal(5632, camera.Left.Floor());
        Assert.Equal(5632, controller.EffectiveBounds.MinX);
        Assert.Equal(5632, controller.EffectiveBounds.MaxX);
        Assert.Equal(512, controller.RequestedBounds.MaxY);
        Assert.True(controller.EffectiveBounds.MaxY > 200);
    }

    [Fact]
    public void FloorDoorArrivalAllowsTheRequestedLowerEdgeToContinueOpening()
    {
        var source = new X2CameraLimits(5120, 5632, 200, 200);
        var controller = CreatePolicy(source, source);
        var camera = engine.Camera;
        camera.FocusOn = null;
        camera.NoConstraints = true;
        var door = new XSharp.Engine.Entities.Objects.BossDoor
        {
            Origin = (5504, 759),
            Orientation = XSharp.Engine.Entities.Objects.BossDoorOrientation.HORIZONTAL,
            MaximumScroll = 1296
        };
        door.LockDestination(camera);
        camera.SetOrigin((5508, 767 + 128), false);
        engine.Player.Origin = (5508, 835);
        controller.CompleteDoorScroll(horizontalScroll: false);
        camera.NoConstraints = false;
        camera.FocusOn = engine.Player;
        controller.OnCameraUpdated();
        Assert.Equal(767, camera.Top.Floor());
        Assert.Equal(new X2CameraLimits(5120, 5632, 767, 1296), controller.RequestedBounds);
        controller.OnCameraUpdated();
        Assert.True(controller.EffectiveBounds.MaxY > 767);
        Assert.Equal(767, controller.EffectiveBounds.MinY);
    }

    [Theory]
    [InlineData(true, true, 784)]
    [InlineData(true, false, 768)]
    [InlineData(false, true, 784)]
    [InlineData(false, false, 768)]
    public void RelockingBelowTheIntroDropRetainsTheRoomEvenIfTheEarlierLockWasMissed(
        bool initialized, bool crossedFirst, int maximum)
    {
        // X2 Intro, checkpoint 1. The first trigger expands the lower
        // limit. A manual relocation can skip it and reach only the second.
        var start = new X2CameraLimits(4160, 7936, 512, 512);
        var policy = CreatePolicy(start, start, initialize: initialized);
        var entries = new List<EngineLogEntry>();
        engine.ConsoleAutoConfig = false;
        engine.Logged += entries.Add;
        engine.NoCameraConstraints = true;
        engine.Camera.SetOrigin((5915, 930), false);
        Assert.Equal(new Vector(5787, 802), engine.Camera.LeftTop);
        engine.Player.Origin = (5915, 911);
        void Request(CameraConstraintRequest request) =>
            engine.SetCameraConstraints(Vector.NULL_VECTOR, Array.Empty<Vector>(), request);

        if (crossedFirst)
            Request(new CameraConstraintRequest(0, 0, 0, 1008, CameraConstraintEdges.Bottom));
        var next = new CameraConstraintRequest(0, 6656, 768, 0, CameraConstraintEdges.Top | CameraConstraintEdges.Right);
        Request(next);
        Request(next); // The overlapping trigger repeats.
        policy.OnCameraUpdated();
        engine.NoCameraConstraints = false;
        policy.BeforePlayerUpdate(engine.Player);
        policy.OnCameraUpdated();

        var destination = new X2CameraLimits(4160, 6400, 768, maximum);
        Assert.Equal(destination, policy.RequestedBounds);
        Assert.Equal(destination, policy.EffectiveBounds);
        Assert.Equal(new Vector(5787, maximum), engine.Camera.LeftTop);
        Assert.True(engine.CameraConstraintsBox.Contains(engine.Player.PixelOrigin));
        Assert.False(policy.HasPendingBoundsRequest);

        typeof(BaseEngine).GetMethod("DrainEngineLogs", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null);
        if (crossedFirst)
            Assert.Empty(entries);
        else
        {
            var warning = Assert.Single(entries);
            Assert.Equal(EngineLogSeverity.Warning, warning.Severity);
            Assert.Equal(nameof(CameraBoundsController), warning.Source);
            Assert.Contains("768", warning.Message);
            Assert.Contains("736", warning.Message);
            Assert.Contains("992", warning.Message);
        }
    }

    [Theory]
    [InlineData(false, 911)] // Ordinary follow uses the normal request schedule.
    [InlineData(true, 655)]  // X is still in the old room.
    [InlineData(true, 1030)] // X is outside both rooms.
    public void RelockingOnlyAdoptsTheDestinationWhenItOwnsThePlayer(bool unlocked, int playerY)
    {
        var start = new X2CameraLimits(4160, 7936, 512, 512);
        var policy = CreatePolicy(start, start);
        engine.NoCameraConstraints = unlocked;
        engine.Camera.SetOrigin((5915, 930), false);
        engine.Player.Origin = (5915, playerY);
        policy.OnCameraConstraintsRequested(new Box(4160, 768, 2496, 240));
        engine.NoCameraConstraints = false;
        policy.BeforePlayerUpdate(engine.Player);
        Assert.Equal(start, policy.EffectiveBounds);
        Assert.True(policy.HasPendingBoundsRequest);
    }

    [Fact]
    public void TeleportIntoAnotherRoomHandsOffBeforeFirstPlayerStep()
    {
        var current = new X2CameraLimits(256, 1536, 2560, 2560);
        var policy = CreatePolicy(current, current, x3: true);
        var destination = new Box(2304, 1024, 256, 224);
        engine.SetCameraConstraints(Vector.NULL_VECTOR, Array.Empty<Vector>(),
            new CameraConstraintRequest(destination.Left, destination.Right, destination.Top, destination.Bottom,
                CameraConstraintEdges.All));
        Assert.Equal(current, policy.EffectiveBounds);
        engine.Camera.SetOrigin((2432, 1152), false);
        policy.BeforePlayerUpdate(engine.Player);
        Assert.Equal(destination, engine.CameraConstraintsBox);
        Assert.Equal(new X2CameraLimits(2304, 2304, 1024, 1024), policy.EffectiveBounds);
        Assert.Equal(policy.RequestedBounds, policy.EffectiveBounds);
    }

    [Fact]
    public void PartialLevelRequestPreservesTheUnfinishedHorizontalDestination()
    {
        var effective = new X2CameraLimits(5376, 5382, 0, 280);
        var requested = effective with
        {
            MaxX = 5632
        };
        var policy = CreatePolicy(effective, requested);
        engine.SetCameraConstraints(new Vector(5500, 200), new Vector(0, -136));
        policy.OnCameraUpdated();
        Assert.Equal(requested with
        {
            MinY = 64
        }, policy.RequestedBounds);
    }

    [Theory]
    [InlineData(-20, 0, CameraConstraintEdges.Left)]
    [InlineData(20, 0, CameraConstraintEdges.Right)]
    [InlineData(0, -20, CameraConstraintEdges.Top)]
    [InlineData(0, 20, CameraConstraintEdges.Bottom)]
    [InlineData(0, 0, CameraConstraintEdges.Right)]
    [InlineData(10, 20, CameraConstraintEdges.None)]
    public void CoreMarksOnlyTheEdgesItsConstraintActuallyChanges(int x, int y, CameraConstraintEdges expected)
    {
        EdgeObserver observer = engine.Entities.Create<EdgeObserver>();
        active.Add(observer);
        engine.CameraConstraintsBox = new Box(100, 100, 500, 500);
        engine.SetCameraConstraints(new Vector(300, 300), new Vector(x, y));
        Assert.Equal(expected, Assert.Single(observer.Edges));
    }

    [Theory]
    [InlineData(CameraConstraintEdges.Left)]
    [InlineData(CameraConstraintEdges.Right)]
    [InlineData(CameraConstraintEdges.Top)]
    [InlineData(CameraConstraintEdges.Bottom)]
    public void EachPartialRequestPreservesAllOtherDestinations(CameraConstraintEdges edge)
    {
        var requested = new X2CameraLimits(5200, 5632, 0, 600);
        var policy = CreatePolicy(new X2CameraLimits(5376, 5382, 50, 280), requested);
        Vector extension = edge switch
        {
            CameraConstraintEdges.Left => (-200, 0),
            CameraConstraintEdges.Right => (500, 0),
            CameraConstraintEdges.Top => (0, -136),
            _ => (0, 600)
        };
        engine.SetCameraConstraints(new Vector(5500, 200), extension);
        policy.OnCameraUpdated();
        var expected = edge switch
        {
            CameraConstraintEdges.Left => requested with { MinX = 5300 },
            CameraConstraintEdges.Right => requested with { MaxX = 5744 },
            CameraConstraintEdges.Top => requested with { MinY = 64 },
            _ => requested with { MaxY = 576 }
        };
        Assert.Equal(expected, policy.RequestedBounds);
    }

    [Fact]
    public void TwoPartialRequestsInOneUpdateComposeAgainstTheLatestPendingTarget()
    {
        var requested = new X2CameraLimits(5200, 5632, 0, 600);
        var policy = CreatePolicy(new X2CameraLimits(5376, 5382, 50, 280), requested);
        engine.SetCameraConstraints(new Vector(5500, 200), new Vector(-200, 0));
        engine.SetCameraConstraints(new Vector(5500, 200), new Vector(0, 600));
        Assert.Equal(requested, policy.RequestedBounds); // Requests commit after the camera's limit advancement.
        policy.OnCameraUpdated();
        Assert.Equal(requested with
        {
            MinX = 5300,
            MaxY = 576
        }, policy.RequestedBounds);
    }

    [Theory]
    [InlineData(4864, 4864, 4608)] // Equal-edge lock in the X2 boss antechamber.
    [InlineData(4864, 5120, 4864)] // A full viewport is already in world coordinates.
    [InlineData(4864, 5121, 4865)] // Preserve the first scrollable pixel.
    [InlineData(2304, 2304, 2048)]
    public void X2FixedRoomRequestsKeepOneViewportThroughCameraPublication(int left, int right, int scrollRight)
    {
        var initial = new X2CameraLimits(left, left, 1792, 1792);
        var policy = CreatePolicy(initial, initial);
        engine.Camera.LeftTop = (left, 1792);
        engine.Player.Origin = (left + 112, 1967);
        var edges = CameraConstraintEdges.Left | CameraConstraintEdges.Right | CameraConstraintEdges.Top;
        engine.SetCameraConstraints(new Vector(left + 128, 1952), Array.Empty<Vector>(),
            new CameraConstraintRequest(left, right, 1792, 0, edges));
        policy.OnCameraUpdated();
        var expected = initial with { MaxX = scrollRight };
        Assert.Equal(expected, policy.RequestedBounds);
        Assert.Equal(left, engine.Camera.Left.Floor());
        Assert.Equal(1792, engine.Camera.Top.Floor());
        policy.BeforePlayerUpdate(engine.Player);
        policy.OnCameraUpdated();
        Assert.Equal(expected, policy.RequestedBounds);
        Assert.Equal(left, engine.CameraConstraintsBox.Left.Floor());
        Assert.True(engine.CameraConstraintsBox.Width >= engine.Camera.Width);
        if (right != left) return;
        Assert.Equal(left - 2, policy.EffectiveBounds.MaxX);
        policy.OnCameraUpdated();
        Assert.Equal(left, engine.Camera.Left.Floor());
        Assert.Equal(left - 2, policy.EffectiveBounds.MaxX);

        // The next door can write just the near edge. A vertical request
        // on the same update must preserve both horizontal words.
        engine.Player.Origin = (left + 240, 1967);
        engine.SetCameraConstraints(Vector.NULL_VECTOR, Array.Empty<Vector>(),
            new CameraConstraintRequest(left + 256, 0, 0, 0, CameraConstraintEdges.Left));
        engine.SetCameraConstraints(Vector.NULL_VECTOR, Array.Empty<Vector>(),
            new CameraConstraintRequest(0, 0, 1792, 0, CameraConstraintEdges.Top));
        policy.OnCameraUpdated();
        Assert.Equal(expected with { MinX = left + 256 }, policy.RequestedBounds);
        policy.OnCameraUpdated();
        Assert.Equal(left + 2, policy.EffectiveBounds.MinX);
        Assert.Equal(left - 2, policy.EffectiveBounds.MaxX);
        policy.OnCameraUpdated();
        Assert.Equal(left + 2, engine.Camera.Left.Floor());

        var effective = policy.EffectiveBounds;
        var requested = policy.RequestedBounds;
        policy.CompleteDoorScroll(horizontalScroll: false);
        Assert.Equal(effective, policy.EffectiveBounds);
        Assert.Equal(requested, policy.RequestedBounds);

        // Whole box requests clear the directed destination.
        policy.OnCameraConstraintsRequested(new Box(left, 1792, 512, 224));
        policy.OnCameraUpdated();
        Assert.Equal(initial with { MaxX = left + 256 }, policy.RequestedBounds);
    }

    [Fact]
    public void X2CameraStillRejectsCrossedWholeBoundsAndVerticalRequests()
    {
        var camera = new NativeCameraBoundsControl();
        Assert.Throws<ArgumentException>(() => camera.Request(new(512, 256, 0, 0)));
        Assert.Throws<ArgumentException>(() => camera.Request(new(256, 512, 1, 0), allowCrossedX: true));
        Assert.Throws<ArgumentOutOfRangeException>(() => camera.Request(new(256, -1, 0, 0), allowCrossedX: true));
    }

    [Fact]
    public void AnEqualEffectiveEdgeStillReplacesOnlyThatRequestedDestination()
    {
        var requested = new X2CameraLimits(5200, 5632, 0, 600);
        var policy = CreatePolicy(new X2CameraLimits(5376, 5382, 50, 280), requested);
        engine.SetCameraConstraints(new Vector(5500, 200), new Vector(-200, 0));
        engine.SetCameraConstraints(new Vector(5500, 200), new Vector(0, -136));
        engine.SetCameraConstraints(new Vector(5500, 200), new Vector(0, -150)); // Top=50 equals effective Top.
        policy.OnCameraUpdated();
        Assert.Equal(requested with
        {
            MinX = 5300,
            MinY = 50
        }, policy.RequestedBounds);
    }

    [Fact]
    public void EmptyRequestsDoNotReplaceAnyPendingDestination()
    {
        var requested = new X2CameraLimits(5200, 5632, 0, 600);
        var policy = CreatePolicy(new X2CameraLimits(5376, 5382, 50, 280), requested);
        engine.SetCameraConstraints(new Vector(5500, 200), new Vector(0, -136));
        engine.SetCameraConstraints(Vector.NULL_VECTOR, Array.Empty<Vector>());
        policy.OnCameraUpdated();
        Assert.Equal(requested with
        {
            MinY = 64
        }, policy.RequestedBounds);
    }

    [Fact]
    public void LaterRequestsRetainTheCommittedDestinationAfterInterpolationAdvances()
    {
        var requested = new X2CameraLimits(5200, 5632, 0, 600);
        var policy = CreatePolicy(new X2CameraLimits(5376, 5382, 50, 280), requested);
        engine.SetCameraConstraints(new Vector(5500, 200), new Vector(0, -136));
        policy.OnCameraUpdated();
        engine.SetCameraConstraints(new Vector(5500, 200), new Vector(-200, 0));
        policy.OnCameraUpdated();
        Assert.Equal(requested with
        {
            MinX = 5300,
            MinY = 64
        }, policy.RequestedBounds);
    }

    [Fact]
    public void ExplicitWholeBoxRequestsStillReplaceAllDestinations()
    {
        var policy = CreatePolicy(new X2CameraLimits(5376, 5382, 50, 280), new X2CameraLimits(5200, 5632, 0, 600));
        var requested = new X2CameraLimits(5376, 5382, 50, 280);
        policy.OnCameraConstraintsRequested(new Box(5376, 50, 5382 - 5376 + 256, 280 - 50 + 224));
        policy.OnCameraUpdated();
        Assert.Equal(requested, policy.RequestedBounds);
    }

    [Theory]
    [InlineData(CameraConstraintEdges.Left)]
    [InlineData(CameraConstraintEdges.Right)]
    [InlineData(CameraConstraintEdges.Top)]
    [InlineData(CameraConstraintEdges.Bottom)]
    public void PartialDestinationsMayCrossTheOppositeEffectiveEdge(CameraConstraintEdges edge)
    {
        var requested = new X2CameraLimits(1000, 8000, 0, 1200);
        var policy = CreatePolicy(new X2CameraLimits(5376, 5382, 500, 600), requested);
        Vector origin = edge switch
        {
            CameraConstraintEdges.Left => (6000, 200),
            CameraConstraintEdges.Right => (3000, 200),
            CameraConstraintEdges.Top => (5500, 1400),
            _ => (5500, 200)
        };
        Vector extension = edge switch
        {
            CameraConstraintEdges.Left => (-100, 0),
            CameraConstraintEdges.Right => (256, 0),
            CameraConstraintEdges.Top => (0, -400),
            _ => (0, 100)
        };
        engine.SetCameraConstraints(origin, extension);
        policy.OnCameraUpdated();
        var expected = edge switch
        {
            CameraConstraintEdges.Left => requested with { MinX = 5900 },
            CameraConstraintEdges.Right => requested with { MaxX = 3000 },
            CameraConstraintEdges.Top => requested with { MinY = 1000 },
            _ => requested with { MaxY = 76 }
        };
        Assert.Equal(expected, policy.RequestedBounds);
    }

    public void Dispose()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, null);
    }
}
