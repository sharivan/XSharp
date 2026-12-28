using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2StagPillarAndVentUseTheSameSourceBanksWithOrWithoutAMountedProfile(bool mounted)
    {
        engine.Content.RegisterModule(new X2EnemiesModule());
        if (mounted) engine.RegisterAssetAssembly(GetType().Assembly);
        foreach (string name in new[] { "StagPillar", "StagVent" })
        {
            string path = $"Objects/X2/{name}.bin";
            Assert.True(engine.AssetExistsForPrecache(path), path);
            using var expected = GetType().Assembly.GetManifestResourceStream(path);
            using var actual = engine.OpenAssetForPrecache(path);
            Assert.Equal(SHA256.HashData(expected!), SHA256.HashData(actual));
        }
    }

    [Fact]
    public void X2StagPillarUsesTheTwoScatteredRowsAndTheOriginalAsymmetricPivot()
    {
        using var stream = GetType().Assembly.GetManifestResourceStream("Objects/X2/StagPillar.bin");
        Assert.NotNull(stream);
        using var reader = new BinaryReader(stream);
        var colors = NativeObjectArt.ReadColors(reader);
        var frame = Assert.Single(NativeObjectArt.ReadGroup(reader, "Original", 1,
            reader.ReadBytes(28 * 32), colors, 176).Frames);
        Assert.Equal(stream.Length, stream.Position);
        Assert.Equal((16, 96, 32, 176), (frame.X, frame.Y, frame.Width, frame.Height));
        Assert.Equal("B34313A1552C618BDBBA0EE89CD264C1A7A70D0CE34304A3F213BA6C4AC48737",
            Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(frame.Pixels.AsSpan()))));
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, false)]
    [InlineData(1, true)]
    public void X2StagPillarSendsOneRisingParticleOnlyAfterTheFirstFreeSmallSlot(int tick, bool full)
    {
        PrepareFacingSprite<X2SinkingPlatform>("X2 Stag Pillar", "Original", 1);
        var player = PrepareX2SinkingPlatform();
        var pillar = AdmitSinkingPlatform(40);
        PrepareFacingSprite<NativeWallSlideDust>("X Effects", "WallSlideEffect", 6);
        SpawnTestController<PlayerWeaponController>().EnableNativeDust = true;
        typeof(Sprite).GetField("spriteCollider", BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(player, new SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });
        player.Origin = (144.5, 339.5);
        for (int i = 0; i < 13; i++) TickRecoveryActor(pillar);
        var shake = Assert.IsAssignableFrom<ICameraShakeSource>(pillar);
        Assert.True(shake.CameraShakeActive);
        Assert.Equal(new Vector(3, 0), shake.CameraShakeOffset);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < (full ? 40 : 2); i++)
            Assert.True(pool.TryAllocate(2000 + i, out _));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)tick);
        engine.RNG.UpdateSeed(0x1A76);
        var expected = new RNG(0x1A76);
        TickRecoveryActor(pillar);
        Assert.Equal(449, pillar.Origin.Y.Floor());
        Assert.Equal(Vector.NULL_VECTOR, shake.CameraShakeOffset);
        if (tick == 0 || full)
            Assert.Empty(engine.Entities.OfType<NativeWallSlideDust>());
        else
        {
            var particle = Assert.Single(engine.Entities.OfType<NativeWallSlideDust>());
            Assert.Equal(0x1858, particle.NativeSlotAddress);
            Assert.Equal(new Vector(144 + (expected.NextValue() & 31) - 16, 1712), particle.Origin);
        }
        Assert.Equal(expected.Value, engine.RNG.Value);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2StagPillarRidesAcrossTheHoldAndAllEightyTranslatedSteps(bool limited)
    {
        PrepareFacingSprite<X2SinkingPlatform>("X2 Stag Pillar", "Original", 1);
        var player = PrepareX2SinkingPlatform(slots: limited);
        typeof(Sprite).GetField("spriteCollider", BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(player, new SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });

        Entity marker;
        if (limited)
            marker = AdmitSinkingPlatform(40);
        else
        {
            var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
            engine.Camera.SetOrigin(288, 211, false);
            scanner.OnCameraUpdated();
            engine.Camera.SetOrigin(288, 217, false);
            scanner.OnCameraUpdated();
            engine.CompleteGameplaySpawns();
            marker = Assert.Single(engine.Entities.Where(actor => actor.Alive && actor.Origin == new Vector(144, 360)));
        }
        var pillar = Assert.IsAssignableFrom<Sprite>(marker);
        var source = Assert.IsAssignableFrom<IPlayerSolidContactSource>(marker);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        var fraction = limited ? 40.0 / 256 : 0;
        engine.Camera.SetOrigin(288, 274, false);
        TickRecoveryActor(marker);
        var start = new Vector(144, 448 + fraction);
        Assert.Equal(start, marker.Origin);
        Assert.False(pillar.Visible);

        player.Origin = (167.75, 339.5);
        TickRecoveryActor(marker);
        Assert.False(source.GetPlayerSolidContact(player).BlockingSides.HasFlag(Direction.DOWN));
        Assert.True(pillar.Visible);
        Assert.NotNull(pillar.CurrentAnimation);
        Assert.Equal((byte?)4, pillar.OriginalObjectPalette);
        player.Origin = (166.75, 339.5);
        TickRecoveryActor(marker);
        Assert.True(source.GetPlayerSolidContact(player).BlockingSides.HasFlag(Direction.DOWN));
        // Ten decrements, then a separate speed setup. No movement yet.
        for (int i = 0; i < 11; i++)
        {
            TickRecoveryActor(marker);
            Assert.Equal(start, marker.Origin);
            Assert.Equal(new Vector(166.75, 339.5), player.Origin);
        }
        // $0710 - $01C0 = $0550. Only the low byte is retained.
        for (int i = 1; i <= 80; i++)
        {
            TickRecoveryActor(marker);
            Assert.Equal(start + (0, i), marker.Origin);
            Assert.Equal(new Vector(166.75, 339.5 + i), player.Origin);
        }
        TickRecoveryActor(marker);
        Assert.False(marker.MarkedToRemove);
        TickRecoveryActor(marker);
        Assert.True(marker.MarkedToRemove);
        Assert.Equal(2, cues.Count(cue => cue.Command == 0x71));
        Assert.All(cues.Where(cue => cue.Command is 0x70 or 0x71), cue => Assert.Equal("Song-16", cue.Context));
        Assert.Equal(32, player.Health.Floor());
    }
}
