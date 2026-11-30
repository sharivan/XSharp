using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    public sealed class SpawnAbortProbe : Sprite, ICameraUpdateObserver
    {
        public bool AbortOnSpawn
        {
            get; set;
        }
        public int Initializations
        {
            get; private set;
        }
        public int Completions
        {
            get; private set;
        }
        public int Deaths
        {
            get; private set;
        }
        public int Cleanups
        {
            get; private set;
        }
        public int Observations
        {
            get; private set;
        }
        protected override Box GetHitbox()
        {
            return Box.EMPTY_BOX;
        }

        protected override void OnCreateResources()
        {
        }
        protected override void OnSpawn()
        {
            base.OnSpawn();
            Initializations++;
            CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
            if (AbortOnSpawn)
            {
                Kill();
                Kill();
            }
        }
        protected override void OnPostSpawn()
        {
            base.OnPostSpawn();
            Completions++;
        }
        protected override void OnDeath()
        {
            base.OnDeath();
            Deaths++;
        }
        protected override void OnCleanup()
        {
            base.OnCleanup();
            Cleanups++;
        }
        public void OnCameraUpdated()
        {
            Observations++;
        }
    }

    private void DrainCancelledSpawns()
    {
        var queue = Get<EntitySet<Entity>>("removedEntities");
        foreach (var entity in queue.ToArray())
            FinishRemoval(entity);
        queue.Clear();
    }
    private SpawnAbortProbe AbortProbe(bool abort = false)
    {
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(SpawnAbortProbe).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(SpawnAbortProbe)) { Called = true };
        return engine.Entities.Create<SpawnAbortProbe>(new
        {
            AbortOnSpawn = abort
        }).Target;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CancelledSpawnsNeverBecomeAliveOrReceivePostSpawnAndObserverCallbacks(bool beforeNotify)
    {
        PrepareEventSpawning();
        var actor = AbortProbe(!beforeNotify);
        actor.Spawn();
        if (beforeNotify)
        {
            actor.Kill();
            actor.Kill();
        }
        FinishSpawn(actor);
        actor.PostSpawn(); // Defensive against other internal initialization callers.
        engine.NotifyCameraUpdated();
        Assert.False(actor.Alive);
        Assert.True(actor.MarkedToRemove);
        Assert.False(actor.Visible);
        Assert.Equal(beforeNotify ? 0 : 1, actor.Initializations);
        Assert.Equal(0, actor.Completions);
        Assert.Equal(0, actor.Observations);
        Assert.Equal(1, actor.Deaths);
        Assert.DoesNotContain(actor, engine.AliveEntities);
        DrainCancelledSpawns();
        Assert.True(actor.Dead);
        Assert.False(actor.Spawning);
        Assert.False(actor.MarkedToRemove);
        Assert.Equal(1, actor.Cleanups);
        Assert.DoesNotContain(actor, engine.Entities);
    }

    [Fact]
    public void RemovingACancelledSpritePreservesItsNeighborsRenderOrderAndPriority()
    {
        PrepareEventSpawning();
        var first = AbortProbe();
        first.Spawn();
        FinishSpawn(first);
        var second = AbortProbe();
        second.Spawn();
        FinishSpawn(second);
        var cancelled = AbortProbe(true);
        cancelled.priority = 0;
        cancelled.Spawn();
        FinishSpawn(cancelled);
        DrainCancelledSpawns();
        Assert.Equal(new Sprite[] { first, second }, Get<List<Sprite>[]>("sprites")[first.Layer]);
        Assert.Equal(0, first.priority);
        Assert.Equal(1, second.priority);
        Assert.Equal(1, first.Completions);
        Assert.Equal(1, second.Completions);
    }

    [Fact]
    public void RetainedCancelledPlacementsCanBeInitializedLaterWithoutStaleDeathFlags()
    {
        PrepareEventSpawning();
        var actor = AbortProbe(true);
        actor.Respawnable = true;
        actor.Spawn();
        FinishSpawn(actor);
        DrainCancelledSpawns();
        Assert.True(actor.Dead);
        Assert.Contains(actor, engine.Entities);
        actor.AbortOnSpawn = false;
        // The authored parameter remains true; this scenario changes the actual
        // startup setting, just as an input/property update does at runtime.
        actor.ApplyLevelProperty(nameof(SpawnAbortProbe.AbortOnSpawn), false);
        actor.Spawn();
        FinishSpawn(actor);
        Assert.True(actor.Alive);
        Assert.False(actor.Dead);
        Assert.False(actor.MarkedToRemove);
        Assert.Equal(2, actor.Initializations);
        Assert.Equal(1, actor.Completions);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CollectedPermanentItemsDoNotRequestAnotherProximitySpawn(bool tank)
    {
        PrepareEventSpawning();
        var origin = new Vector(100, 100);
        var level = new LevelDefinition("stage", () => new MemoryStream());
        var manager = new LevelTestGameManager(level);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelDefinition))!.SetValue(engine, level);
        var kind = tank ? PersistentItemKind.SubTank : PersistentItemKind.HeartTank;
        manager.TryCollect(kind, $"stage/{kind}/{origin.X.RawValue}/{origin.Y.RawValue}");
        Item item;
        if (tank)
        {
            PrepareFacingSprite<SubTankItem>("X Weapons", "SubTank", 1);
            item = engine.Entities.Create<SubTankItem>(new
            {
                Origin = origin
            }).Target;
        }
        else
        {
            PrepareFacingSprite<HeartTank>("X Weapons", "HeartTank", 1);
            item = engine.Entities.Create<HeartTank>(new
            {
                Origin = origin
            }).Target;
        }
        item.Place();
        Assert.False(item.Spawning);
        Assert.False(item.CanSpawnFromProximity());
        // Scripted/forced spawn still must reject the already-owned reward safely.
        item.Spawn();
        FinishSpawn(item);
        item.PostSpawn();
        Assert.False(item.Alive);
        Assert.True(item.MarkedToRemove);
        Assert.False(item.Visible);
        DrainCancelledSpawns();
        Assert.True(item.Dead);
        Assert.False(item.CanSpawnFromProximity());
    }

    [Fact]
    public void DodgeBlasterWithoutItsNativeAttachmentWallCancelsInitialization()
    {
        PrepareEventSpawning();
        Prepare(typeof(XSharp.Enemies.X1.DodgeBlaster));
        var actor = engine.Entities.Create<XSharp.Enemies.X1.DodgeBlaster>(new
        {
            Origin = new Vector(100, 100)
        }).Target;
        actor.Spawn();
        FinishSpawn(actor);
        Assert.True(actor.MarkedToRemove);
        Assert.False(actor.Alive);
        Assert.False(actor.Visible);
        DrainCancelledSpawns();
        Assert.True(actor.Dead);
        Assert.DoesNotContain(actor, engine.Entities);
    }
}
