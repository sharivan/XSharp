using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X3MovieBurstDecodesAllTicksIncludingTheRepeatedImage()
    {
        var ram = new byte[8192];
        int age = 0, step = 0;
        foreach (byte duration in new byte[] { 1, 2, 3, 3, 3, 3, 3, 2, 2 })
        {
            for (byte left = duration; left > 0; left--)
            {
                WriteBurst(ram, 0, step, left);
                Assert.True(X3SmallExplosionEffect.TryRead(ram.AsSpan(0x1818, 32), out int actual));
                Assert.Equal(age++, actual);
            }
            step++;
        }
        Assert.Equal(22, age);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X3MovieBurstSamplesShakeBeforeReadyCameraAndAfterGameplayCamera(bool ready)
    {
        PrepareCurrentImport(false);
        PrepareFacingSprite<X3SmallExplosionEffect>("Explosion", "Explosion", 22);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(X3MovieShake).AssemblyQualifiedName!] =
            new(typeof(X3MovieShake)) { Called = true };
        var ram = new byte[8192];
        WriteBurst(ram, 0, 0, 1);
        ram[0x1E88] = ram[0x1E8E] = ram[0x1E90] = 1;
        ram[0x1E89] = ram[0x1E92] = 4;
        ram[0x1E94] = 128;
        engine.RestoreX3CameraShake(ram);
        engine.RestoreX3SmallEffects(ram);
        var burst = Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
        burst.Origin = engine.Camera.LeftTop + new Vector(-31, 30);
        if (ready)
        {
            engine.AdvanceX3OpeningEffects();
            Assert.True(burst.Visible);
            Assert.Equal(engine.Camera.LeftTop + new Vector(4, 0), engine.WorldCameraLeftTop);
            engine.AdvanceX3OpeningEffects();
        }
        else
        {
            Assert.Single(engine.Entities.OfType<X3MovieShake>()).AdvancePulse();
            burst.PreThink();
            engine.AdvanceAfterCameraControllers(false);
        }
        Assert.False(burst.Visible || burst.MarkedToRemove);
        burst.AdvanceBurst();
        Assert.True(burst.MarkedToRemove);
    }

    [Theory]
    [InlineData(0x24, 0)]
    [InlineData(0x34, 1)]
    public void X3MovieBurstKeepsTheSubmittedPriority(byte attributes, int layer)
    {
        PrepareCurrentImport(false);
        PrepareFacingSprite<X3SmallExplosionEffect>("Explosion", "Explosion", 22);
        var ram = new byte[8192];
        WriteBurst(ram, 0, 0, 1);
        ram[0x1818 + 17] = attributes;
        engine.RestoreX3SmallEffects(ram);
        var burst = Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
        Assert.Equal(layer, burst.Layer);
        burst.AdvanceBurst();
        Assert.Equal(layer, burst.Layer);
    }

    [Theory]
    [InlineData(0x00, 0, 0)]
    [InlineData(0x01, 0, 1)]
    [InlineData(0x02, 0, 0)]
    [InlineData(0x20, 1, 1)]
    [InlineData(0xFE, 0, 0)]
    [InlineData(0xFF, 0, 1)]
    public void X3MovieBurstSamplesTheTransitionBitOnlyAtInitialization(byte flags, int playerLayer, int layer)
    {
        PrepareTerrainGroup(true, 0);
        PrepareFacingSprite<X3SmallExplosionEffect>("Explosion", "Explosion", 22);
        var player = Target();
        player.Layer = 1 - playerLayer;
        var ram = new byte[8192];
        ram[0x1F5D] = flags;
        WriteBurst(ram, 0, -1, 0);
        WriteBurst(ram, 1, 0, 1);
        ram[0x1838 + 17] = 0x24;
        engine.RestoreX3SmallEffects(ram);
        var effects = engine.Entities.OfType<X3SmallExplosionEffect>().OrderBy(b => b.CameraEventSlotAddress).ToArray();
        Assert.Equal(2, effects.Length);
        Assert.False(effects[0].Visible);
        player.Layer = playerLayer;
        foreach (var burst in effects) burst.AdvanceBurst();
        Assert.Equal(layer, effects[0].Layer);
        Assert.Equal(0, effects[1].Layer);
        Assert.All(effects, burst => Assert.Equal<byte?>(2, burst.OriginalObjectPalette));
        player.Layer = 1 - playerLayer;
        foreach (var burst in effects) burst.AdvanceBurst();
        Assert.Equal(layer, effects[0].Layer);
        Assert.Equal(0, effects[1].Layer);
    }

    private static void WriteBurst(byte[] memory, int index, int step, byte remaining, byte visible = 0x81)
    {
        ReadOnlySpan<byte> images = [5, 6, 5, 7, 8, 9, 10, 11, 13];
        var row = memory.AsSpan(0x1818 + index * 32, 32);
        row[0] = 1;
        row[4] = 128;
        row[5] = 80;
        row[7] = 64;
        row[8] = 120;
        row[10] = 2;
        row[11] = 5;
        row[22] = 8;
        if (step < 0) return;
        row[1] = 1;
        row[14] = visible;
        row[19] = remaining;
        BinaryPrimitives.WriteUInt16LittleEndian(row[20..], (ushort)(0x8598 + step * 3));
        row[23] = (byte)(128 | images[step]);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X3MovieBurstRestoresOnlyMatchingRecordsAndContinuesWithoutReplayingSound(bool bounded)
    {
        PrepareCurrentImport(bounded);
        PrepareFacingSprite<X3SmallExplosionEffect>("Explosion", "Explosion", 22);
        var ram = new byte[8192];
        WriteBurst(ram, 0, 2, 2);
        WriteBurst(ram, 1, 8, 1);
        WriteBurst(ram, 2, 2, 4);
        WriteBurst(ram, 3, 3, 2);
        ram[0x1818 + 3 * 32 + 23] = 8;
        WriteBurst(ram, 4, 3, 2);
        ram[0x1818 + 4 * 32 + 20]++;
        WriteBurst(ram, 5, 3, 2);
        ram[0x1818 + 5 * 32 + 22]++;
        engine.RestoreX3SmallEffects(ram);
        engine.RestoreX3SmallEffects(ram);
        var bursts = engine.Entities.OfType<ExplosionEffect>().OrderBy(b => b.CurrentAnimation.CurrentFrame).ToArray();
        Assert.Equal(2, bursts.Length);
        Assert.All(bursts, b =>
        {
            Assert.True(b.Visible && b.Alive && !b.Animating);
            Assert.Equal(ExplosionEffectSound.NONE, b.EffectSound);
            Assert.Equal(new Vector(80.5, 120.25), b.Origin);
        });
        Assert.Equal(4, bursts[0].CurrentAnimation.CurrentFrame);
        Assert.Equal(21, bursts[1].CurrentAnimation.CurrentFrame);
        foreach (var b in bursts) b.PreThink();
        engine.AdvanceAfterCameraControllers(false);
        Assert.Equal(5, bursts[0].CurrentAnimation.CurrentFrame);
        Assert.True(bursts[1].MarkedToRemove);
        FinishRemoval(bursts[1]);
        if (bounded)
        {
            var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
            Assert.False(pool.IsVacant(0));
            Assert.True(pool.IsVacant(1));
        }
        else Assert.Empty(engine.Entities.OfType<SnesObjectPoolController>());
    }

    [Fact]
    public void X3MovieBurstPendingAndRejectedDrawsObserveTheNextDispatch()
    {
        PrepareTerrainGroup(true, 0);
        PrepareFacingSprite<X3SmallExplosionEffect>("Explosion", "Explosion", 22);
        var ram = new byte[8192];
        WriteBurst(ram, 0, -1, 0);
        WriteBurst(ram, 1, 1, 1, 0);
        WriteBurst(ram, 2, 0, 1, 1);
        WriteBurst(ram, 3, 0, 1, 128);
        engine.RestoreX3SmallEffects(ram);
        var actors = engine.Entities.OfType<X3SmallExplosionEffect>().OrderBy(b => b.CameraEventSlotAddress).ToArray();
        Assert.Equal(4, actors.Length);
        Assert.False(actors[0].Visible);
        Assert.False(actors[2].Visible);
        Assert.True(actors[3].Visible);
        foreach (var b in actors) b.PreThink();
        engine.AdvanceAfterCameraControllers(false);
        Assert.True(actors[0].Visible);
        Assert.Equal(0, actors[0].CurrentAnimation.CurrentFrame);
        Assert.True(actors[1].MarkedToRemove);
        Assert.True(actors[2].Visible);
        Assert.True(actors[3].MarkedToRemove);
        var edge = engine.Camera.LeftTop + new Vector(engine.Camera.Width + 32, 48);
        actors[0].Origin = edge;
        actors[2].Origin = edge - new Vector(1, 0);
        actors[0].PreThink();
        actors[2].PreThink();
        engine.AdvanceAfterCameraControllers(false);
        Assert.False(actors[0].Visible || actors[0].MarkedToRemove);
        Assert.True(actors[2].Visible);
        actors[0].Origin = actors[2].Origin;
        actors[0].PreThink();
        engine.AdvanceAfterCameraControllers(false);
        Assert.True(actors[0].MarkedToRemove);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3MovieShakeRestoresBothPhasesAndRestartsTheTerrainReceiver(bool terrainPresent)
    {
        PrepareTerrainGroup(false, 0);
        foreach (var type in new[] { typeof(X3MovieShake), typeof(ScreenShake) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new(type) { Called = true };
        ScreenShake? terrain = null;
        if (terrainPresent)
        {
            terrain = engine.Entities.Create<ScreenShake>().Target;
            terrain.TargetName = "terrain_shake";
            terrain.Amplitude = new Vector(0, 1);
            terrain.Duration = 30;
            terrain.Spawn();
            FinishSpawn(terrain);
        }
        var ram = new byte[8192];
        ram[0x1E88] = 3;
        ram[0x1E89] = 5;
        ram[0x1E8A] = 4;
        ram[0x1E8E] = 3;
        ram[0x1E8F] = ram[0x1E90] = ram[0x1E91] = 1;
        ram[0x1E92] = 4;
        ram[0x1E93] = 1;
        ram[0x1E94] = 128;
        var camera = engine.Camera.LeftTop;
        for (int pass = 0; pass < 2; pass++)
        {
            Assert.Equal(new Vector(0, 1), engine.RestoreX3CameraShake(ram));
            Assert.Equal(camera + new Vector(0, 1), engine.WorldCameraLeftTop);
        }
        var shake = Assert.Single(engine.Entities.OfType<X3MovieShake>());
        Assert.Equal(terrainPresent ? Vector.NULL_VECTOR : new Vector(0, 1), shake.CameraShakeOffset);
        Assert.Equal(camera, engine.Camera.LeftTop);
        Vector[] expected = [new(4, 0), new(4, 1), new(4, 0), new(0, 0), new(0, 0)];
        foreach (var offset in expected)
        {
            shake.PreThink();
            shake.DoFrame();
            terrain?.PreThink();
            terrain?.DoFrame();
            Assert.Equal(offset, shake.CameraShakeOffset + (terrain?.CameraShakeOffset ?? Vector.NULL_VECTOR));
        }
        Assert.True(shake.MarkedToRemove);
        FinishRemoval(shake);
        if (terrain != null)
        {
            engine.RestoreX3CameraShake(ram);
            terrain.StartShake();
            terrain.PreThink();
            terrain.DoFrame();
            Assert.Equal(Vector.NULL_VECTOR, terrain.CameraShakeOffset);
            terrain.PreThink();
            terrain.DoFrame();
            Assert.Equal(new Vector(0, 1), terrain.CameraShakeOffset);
        }
        ram[0x1E88] = 1;
        ram[0x1E90] = 4;
        Assert.Equal(Vector.NULL_VECTOR, engine.RestoreX3CameraShake(ram));
        Assert.Empty(engine.Entities.OfType<X3MovieShake>());
        Assert.Equal(camera, engine.WorldCameraLeftTop);
    }
}
