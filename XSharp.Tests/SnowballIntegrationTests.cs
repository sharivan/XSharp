using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Snowball;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareSnowballTerrainFragments()
    {
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(X1TerrainDebrisEffect).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(X1TerrainDebrisEffect)) { Called = true };
    }

    [Fact]
    public void SnowballFragmentsAndBootFragmentsShareTheSameFreeSlotOrdering()
    {
        var ball = PrepareSnowballAudioActor();
        ball.Break();
        Assert.Equal(Enumerable.Range(0, 6), engine.Entities.OfType<SnowballDebrisEffect>().Select(e => e.NativeSlot));
        PrepareSnowballTerrainFragments();
        int draws = 0; engine.RNG.Advanced += (_, _) => draws++;
        engine.SpawnX1TerrainDebris(Target(), true, true);
        Assert.Equal(Enumerable.Range(6, 5), engine.Entities.OfType<X1TerrainDebrisEffect>().Select(e => e.NativeSlot));
        Assert.Equal(15, draws);
        Assert.Equal(11, engine.FindFreeX1SmallEffectSlot(31));
    }

    [Fact]
    public void SnowballFragmentRetainsItsEmittedVelocityThroughSpriteInitialization()
    {
        var ball=PrepareSnowballAudioActor();ball.Break();
        var piece=engine.Entities.OfType<SnowballDebrisEffect>().First();
        var emitted=piece.Velocity;Assert.NotEqual(XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR,emitted);
        piece.CreateResources();piece.NotifySpawn();piece.PostSpawn();
        Assert.Equal(emitted,piece.OriginalControl.Velocity);
    }

    [Fact]
    public void SnowballRespawnInitializesItsControllerAtTheRestoredPlacement()
    {
        var ball=PrepareSnowballAudioActor();ball.Origin=(300,180);ball.Kill();ball.Spawn();
        ball.NotifySpawn();ball.PostSpawn();
        Assert.Equal(new XSharp.Math.Fixed.Geometry.Vector(100,100),ball.Origin);
        Assert.Equal(ball.Origin,ball.OriginalControl.Origin);
    }

    [Fact]
    public void SnowballDoesNotConsumeRngWhenTheSharedOriginalSmallPoolIsFull()
    {
        var ball = PrepareSnowballAudioActor();
        PrepareSnowballTerrainFragments();
        for (int slot = 0; slot < 31; slot++)
        {
            X1TerrainDebrisEffect piece = engine.Entities.Create<X1TerrainDebrisEffect>();
            piece.NativeSlot = slot; piece.Spawn();
        }
        engine.UseOriginalObjectSlots = true;
        ushort seed = engine.RNG.Value;
        ball.Break();
        Assert.Empty(engine.Entities.OfType<SnowballDebrisEffect>());
        Assert.Equal(seed, engine.RNG.Value);
    }

    [Fact]
    public void NativeDustInitializesWithoutDrawingThenDrawsEightUpdatesBeforeRemoval()
    {
        PrepareSnowballAudioActor();
        SnowballDustEffect dust=engine.Entities.Create<SnowballDustEffect>(new { Origin=new XSharp.Math.Fixed.Geometry.Vector(engine.Camera.Left+32,engine.Camera.Top+32), NativeSlot=0 });
        dust.Spawn();dust.CreateResources();dust.NotifySpawn();dust.PostSpawn();
        ushort seed=engine.RNG.Value;
        Assert.False(dust.Visible);
        for(int i=0;i<8;i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine,engine.FrameCounter+1);
            dust.PreThink();dust.DoFrame();dust.PostThink();
            Assert.True(dust.Visible);Assert.False(dust.MarkedToRemove);
        }
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine,engine.FrameCounter+1);
        dust.PreThink();dust.DoFrame();dust.PostThink();
        Assert.True(dust.MarkedToRemove);Assert.Equal(seed,engine.RNG.Value);
    }

    [Fact]
    public void BodyOwnsItsNativeMotionWithoutASecondGenericPhysicsStep()
    {
        var ball = PrepareSnowballAudioActor();
        ball.KillOnOffscreen = false;
        var reference = new X1SnowballControl(); reference.Initialize(ball.Origin);
        var initial = ball.OriginalControl.Snapshot;
        ball.PreThink(); ball.DoFrame(); ball.PostThink();
        Assert.Equal(initial, ball.OriginalControl.Snapshot);
        Assert.False(ball.Visible);
        for (int tick = 0; tick < 20; tick++)
        {
            reference.Advance(_ => 0, engine.Camera.Left.Floor(), engine.Camera.Top.Floor(), retireOffscreen: false);
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            ball.PreThink(); ball.DoFrame(); ball.PostThink();
            Assert.Equal(reference.Snapshot, ball.OriginalControl.Snapshot);
            Assert.Equal(reference.Origin, ball.Origin); Assert.Equal(reference.Velocity, ball.Velocity);
            Assert.Equal(reference.Snapshot.Image % 3, ball.CurrentAnimation.CurrentFrame);
        }
    }

    [Theory]
    [InlineData(99, true)] [InlineData(100, true)] [InlineData(101, false)]
    public void NativePlacementRejectsAPlayerOnItsRight(int playerX, bool allowed)
    {
        var ball = PrepareSnowballAudioActor(); Target().Origin = (playerX,100);
        Assert.Equal(allowed, ball.CanSpawnFromProximity());
    }
}
