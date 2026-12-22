using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class FlamePillarControlTests
{
    [X1RomFact]
    public void NativeWaitSoundProbeAndFourMapPatchDataMatchTheSupportedRomRevision()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(rom)));
        byte[] Read(int address, int length) => rom.AsSpan(((address >> 16) & 127) * 0x8000 + (address & 0x7FFF), length).ToArray();
        Assert.Equal("A9308533", Convert.ToHexString(Read(0x87BDEB, 4)));
        Assert.Equal("A95A8533", Convert.ToHexString(Read(0x87BEEC, 4)));
        Assert.Equal("A93F22A28880", Convert.ToHexString(Read(0x87BDF8, 6)));
        Assert.Equal("A9DB852A", Convert.ToHexString(Read(0x87BDE7, 4)));
        Assert.Equal("00000E3D", Convert.ToHexString(Read(0x86D282, 4)));
        Assert.Equal("0188000000000900008601870188018901", Convert.ToHexString(Read(0x84C0AE, 17)));
        Assert.Equal("0188000000000900008201830184018501", Convert.ToHexString(Read(0x84C0BF, 17)));
    }

    [Fact]
    public void WarningsPrecedeBothEmergencesAtTheSameRemainingTimes()
    {
        var control = Ready();
        for (int cycle = 0; cycle < 2; cycle++)
        {
            int wait = cycle == 0 ? 48 : 90;
            for (int left = wait - 1; left >= 0; left--)
            {
                var step = control.Step(_ => 0);
                int selector = left switch { 19 => 8, 18 => 6, 16 => 4, 7 => 7, _ => 0 };
                Assert.Equal(selector, control.WarningSelector);
                Assert.Equal(left == 0, step.SoundCommand.HasValue);
            }
            for (int i = 0; i < 150 && control.Phase != FlamePillarPhase.Waiting; i++)
            {
                control.Step(_ => 0);
                Assert.Equal(0, control.WarningSelector);
            }
            Assert.Equal(90, control.Wait);
        }
    }

    [Fact]
    public void FloorBurstUsesTwoRandomDrawsPerFragmentAndThePillarAssembly()
    {
        var rng = new Queue<ushort>([0, 2, 2, 4, 4, 6, 6, 0, 1, 3]);
        int[] dx = [256, 768, -256, -512, 256], up = [1280, 384, 512, 768, 1280];
        byte[] images = [3, 5, 4, 5, 3];
        for (int i = 0; i < 5; i++)
        {
            var emission = X1TerrainDebrisControl.EmitPillar(i, (2640, (FixedSingle)981.5), rng.Dequeue);
            Assert.Equal(new Vector(2640, 944), emission.Origin);
            var debris = new X1TerrainDebrisControl();
            debris.InitializePillar(emission.Variant, i, emission.Origin, emission.Vx, emission.Vy);
            Assert.Equal(0x7D, debris.Sheet);
            Assert.Equal(images[i], debris.Image);
            Assert.False(debris.Visible);
            debris.Advance(2448, 837);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(dx[i]), FixedSingle.FromSubpixels(64 - up[i])), debris.Velocity);
            Assert.Equal(emission.Origin + debris.Velocity, debris.Origin);
            Assert.Equal(i % 2 == 0, debris.Visible);
        }
        Assert.Empty(rng);
    }

    private static FlamePillarControl Ready()
    {
        var control = new FlamePillarControl();
        control.Initialize((100, 933), 126);
        return control;
    }

    [Fact]
    public void FirstEmergenceQueuesOnceAfter48UpdatesBeforeMovementAndReturnsBefore90UpdateWait()
    {
        var c = Ready();
        Assert.Equal((FixedSingle) 1059, c.Origin.Y);
        for (int i = 0; i < 47; i++)
        {
            Assert.Null(c.Step(_ => 0).SoundCommand);
            Assert.Equal(FlamePillarPhase.Waiting, c.Phase);
        }
        var first = c.Step(_ => 0);
        Assert.Equal((byte) 0x3F, first.SoundCommand);
        Assert.True(first.ResetAnimation);
        Assert.False(first.AdvanceAnimation);
        Assert.Equal((FixedSingle) 1059, c.Origin.Y);
        Assert.Equal(0x100, c.UpwardSpeed);
        Assert.Null(c.Step(_ => 0).SoundCommand);
        Assert.Equal((FixedSingle) 1057.5, c.Origin.Y);
        Assert.Equal(0x180, c.UpwardSpeed);
        int rising = 1;
        while (c.Phase == FlamePillarPhase.Rising && rising < 100)
        {
            Assert.Null(c.Step(_ => 0).SoundCommand);
            rising++;
        }
        Assert.Equal(64, rising);
        Assert.Equal(FlamePillarPhase.Returning, c.Phase);
        Assert.Equal(-0x200, c.UpwardSpeed);
        int returning = 0;
        while (c.Phase == FlamePillarPhase.Returning && returning < 100)
        {
            Assert.Null(c.Step(_ => 0).SoundCommand);
            returning++;
        }
        Assert.Equal(65, returning);
        Assert.Equal((FixedSingle) 1059.5, c.Origin.Y);
        Assert.Equal(90, c.Wait);
        Assert.Equal(FlamePillarPhase.Waiting, c.Phase);
        for (int i = 0; i < 89; i++)
            Assert.Null(c.Step(_ => 0).SoundCommand);
        Assert.Equal((byte) 0x3F, c.Step(_ => 0).SoundCommand);
    }

    [Fact]
    public void FirstBlockingTilePausesTwoUpdatesThenRequestsItsPatchWithoutRepeatingEmergenceAudio()
    {
        var c = Ready();
        for (int i = 0; i < 48; i++)
            c.Step(_ => 0);
        Vector probe = default;
        var hit = c.Step(point => { probe = point; return 1; });
        Assert.Equal(c.Origin + (0, -37), probe);
        Assert.Null(hit.TerrainPatch);
        Assert.Null(hit.SoundCommand);
        Assert.Equal(2, c.TerrainPause);
        var stopped = c.Origin;
        Assert.Null(c.Step(_ => throw new Exception("A paused update must not probe or move.")).TerrainPatch);
        Assert.Equal(stopped, c.Origin);
        var patch = c.Step(_ => throw new Exception("The patch update must not probe or move."));
        Assert.Equal((byte) 0, patch.TerrainPatch);
        Assert.Null(patch.SoundCommand);
        Assert.Equal(stopped, c.Origin);
        var second = c.Step(_ => 1);
        Assert.Equal((byte) 1, second.TerrainPatch);
        Assert.Null(second.SoundCommand);
        Assert.True(c.Origin.Y < stopped.Y);
        Assert.Equal(0, c.TerrainPause);
    }

    [Theory]
    [InlineData((byte) 0)]
    [InlineData((byte) 0x33)]
    [InlineData((byte) 0x3E)]
    [InlineData((byte) 0x3F)]
    public void NativePassThroughCollisionTypesDoNotRequestTerrainMutation(byte collision)
    {
        var c = Ready();
        for (int i = 0; i < 48; i++)
            c.Step(_ => 0);
        for (int i = 0; i < 20; i++)
        {
            Assert.Null(c.Step(_ => collision).TerrainPatch);
            Assert.Equal(0, c.TerrainPause);
        }
    }

    [Fact]
    public void SavingDuringTheTerrainPausePreservesItsPendingPatchAndNextSoundPhase()
    {
        var c = Ready();
        for (int i = 0; i < 48; i++)
            c.Step(_ => 0);
        c.Step(_ => 1);
        Assert.Equal(2, c.TerrainPause);
        using var bytes = new MemoryStream();
        using var serializer = new EngineBinarySerializer(bytes);
        serializer.WriteObject(c);
        bytes.Position = 0;
        var restored = Assert.IsType<FlamePillarControl>(serializer.ReadObject());
        for (int i = 0; i < 300; i++)
        {
            Assert.Equal(c.Step(_ => 0), restored.Step(_ => 0));
            Assert.Equal(c.Origin, restored.Origin);
            Assert.Equal(c.NextTerrainPatch, restored.NextTerrainPatch);
        }
    }

    [Theory]
    [InlineData(25)]
    [InlineData(49)]
    [InlineData(120)]
    public void GenericEngineStateSerializationPreservesTheNextSoundAndMovement(int updates)
    {
        var c = Ready();
        for (int i = 0; i < updates; i++)
            c.Step(_ => 0);
        using var bytes = new MemoryStream();
        using var serializer = new EngineBinarySerializer(bytes);
        serializer.WriteObject(c);
        bytes.Position = 0;
        var restored = Assert.IsType<FlamePillarControl>(serializer.ReadObject());
        for (int i = 0; i < 300; i++)
        {
            Assert.Equal(c.Step(_ => 0), restored.Step(_ => 0));
            Assert.Equal(c.Origin, restored.Origin);
            Assert.Equal(c.Phase, restored.Phase);
            Assert.Equal(c.Wait, restored.Wait);
        }
    }
}
