using System.Reflection;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class CameraConstraintObserverTests : IDisposable
{
    public sealed class Observer : Entity, ICameraConstraintRequestObserver
    {
        public List<Box> Requests { get; } = [];
        public Action? AfterRequest { get; set; }
        protected override Box GetHitbox() => Box.EMPTY_BOX;
        public void OnCameraConstraintsRequested(Box bounds) { Requests.Add(bounds); AfterRequest?.Invoke(); }
    }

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
        Set("precacheActions", new Dictionary<string, PrecacheAction>
        {
            [typeof(Observer).AssemblyQualifiedName!] = new PrecacheAction(typeof(Observer)) { Called = true },
            [typeof(CameraBoundsController).AssemblyQualifiedName!] = new PrecacheAction(typeof(CameraBoundsController)) { Called = true }
        });
    }

    private Observer Add()
    {
        Observer observer = engine.Entities.Create<Observer>(new { CheckTouchingEntities = false });
        active.Add(observer); return observer;
    }

    [Fact]
    public void EqualLevelRequestsAreObservableWhilePublishingEffectiveBoundsDoesNotCreateAnotherRequest()
    {
        var observer = Add(); Box bounds = new(0, 0, 512, 512);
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
        var first = Add(); var second = Add(); Box bounds = new(0, 0, 512, 512);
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

    public void Dispose() => typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, null);
}
