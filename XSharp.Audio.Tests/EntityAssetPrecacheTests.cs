using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Audio.Tests;

public sealed partial class ManifestIntegrationTests
{
    private static readonly List<string> prepared = new();

    [Fact]
    public void EntityPrecacheFollowsFactoriesHelpersLambdasAndCyclesWithoutRunningGameplay()
    {
        Set("precacheActions", new Dictionary<string, PrecacheAction>());
        prepared.Clear();
        engine.PrecacheEntityAssets<PrecacheRoot>();
        Assert.Equal(new[] { "root", "shot", "effect", "lambda", "inherited", "drop" }.Order(), prepared.Order());
        Assert.Equal(6, prepared.Count);
        engine.PrecacheEntityAssets<PrecacheRoot>();
        Assert.Equal(6, prepared.Count);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, true);
        // Repeated runtime Create<T> calls take the cached action without running precache again.
        engine.CallPrecacheAction<PrecacheShot>();
        engine.CallPrecacheAction<PrecacheDrop>();
        Assert.Equal(6, prepared.Count);
        Assert.Throws<InvalidOperationException>(() => engine.CallPrecacheAction<UndeclaredActor>());
    }

    [Fact]
    public void EnemyDependencyDiscoveryIncludesEveryCommonDropHelperReturnType()
    {
        var discovery = typeof(BaseEngine).Assembly.GetType("XSharp.Engine.Entities.EntityAssetDependencies")!
            .GetMethod("For", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)!;
        var dependencies = (Type[]) discovery.Invoke(null, new object[] { typeof(Enemy) })!;
        foreach (var type in new[] { typeof(SmallAmmoRecover), typeof(BigAmmoRecover), typeof(SmallHealthRecover), typeof(BigHealthRecover), typeof(LifeUp) })
            Assert.Contains(type, dependencies);
    }

    [Fact]
    public void NewLeafCallsAnExistingButUncalledParentPrecache()
    {
        Set("precacheActions", new Dictionary<string, PrecacheAction>());
        prepared.Clear();
        engine.CallPrecacheAction<PrecacheParent>();
        var actions = (Dictionary<string, PrecacheAction>) typeof(BaseEngine)
            .GetField("precacheActions", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(engine)!;
        typeof(PrecacheAction).GetProperty(nameof(PrecacheAction.Called))!.SetValue(actions[typeof(PrecacheParent).AssemblyQualifiedName!], false);
        engine.CallPrecacheAction<InheritedActor>();
        Assert.Equal(new[] { "inherited", "inherited" }, prepared);
    }

    private abstract class PrecacheActor : Entity
    {
        protected override Box GetHitbox()
        {
            return default;
        }
    }

    private sealed class PrecacheRoot : PrecacheActor
    {
        public PrecacheRoot() => throw new InvalidOperationException("Precache must not construct actors.");
        [Precache]
        private static void Precache()
        {
            prepared.Add("root");
        }

        public void Fire()
        {
            Engine.Entities.Create<PrecacheShot>();
            _ = Helper();
        }
        private static EntityReference<PrecacheEffect> Helper()
        {
            throw new InvalidOperationException("Do not execute helper.");
        }

        public Action Deferred()
        {
            return () => Engine.Entities.Create<LambdaActor>();
        }

        public void Inherited()
        {
            Engine.Entities.Create<InheritedActor>();
        }

        public void ReleaseLoot()
        {
            _ = Release();
        }

        public void ObserveExistingActor()
        {
            _ = Existing;
        }

        private static UndeclaredActor Existing => throw new InvalidOperationException("Do not evaluate property.");
        // A concrete return type must work regardless of the factory/helper's name.
        private static PrecacheDrop Release()
        {
            throw new InvalidOperationException("Do not execute drop helper.");
        }
    }

    private sealed class PrecacheShot : PrecacheActor
    {
        [Precache]
        private static void Precache()
        {
            prepared.Add("shot");
        }

        public void Cycle()
        {
            Engine.Entities.Create<PrecacheRoot>();
        }
    }
    private sealed class PrecacheEffect : PrecacheActor
    {
        [Precache]
        private static void Precache()
        {
            prepared.Add("effect");
        }
    }
    private sealed class LambdaActor : PrecacheActor
    {
        [Precache]
        private static void Precache()
        {
            prepared.Add("lambda");
        }
    }
    private sealed class PrecacheDrop : PrecacheActor
    {
        [Precache]
        private static void Precache()
        {
            prepared.Add("drop");
        }
    }
    private abstract class PrecacheParent : PrecacheActor
    {
        [Precache]
        private static void Precache()
        {
            prepared.Add("inherited");
        }
    }
    private sealed class InheritedActor : PrecacheParent
    {
    }
    private sealed class UndeclaredActor : PrecacheActor
    {
        [Precache]
        private static void Precache()
        {
            throw new InvalidOperationException("Must fail before callback.");
        }
    }
}
