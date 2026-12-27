using System.Buffers.Binary;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void GatorWord(byte[] ram, int offset, ushort value) =>
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(offset), value);

    private static byte[] GatorReady()
    {
        // Gator Capsule, BSNESv115+ state zero. Only the relevant fields of
        // the READY task, scenery slot and published scroll are needed.
        var ram = new byte[8192];
        ram[0x1FAD] = 8;
        Convert.FromHexString("02040201").CopyTo(ram, 0xD0);
        ram[0x1CF8] = ram[0x1CF9] = 1;
        ram[0x1D02] = 10;
        ram[0x1D04] = 11;
        Convert.FromHexString("02D1C71980").CopyTo(ram, 0x1D0B);
        ram[0x1518] = 1;
        ram[0x1522] = 0x16;
        GatorWord(ram, 0x151D, 128); // Placement X, not the initial background.
        GatorWord(ram, 0x1E60, 512);
        GatorWord(ram, 0x1EA0, 256);
        ram[0x9CC] = 25;
        GatorWord(ram, 0x9D6, 57313);
        return ram;
    }

    private (BackgroundScroll, ScreenShake) WarmGatorScenery()
    {
        PrepareX2PaletteStage(false);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)8);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 411L);
        Target().Origin = (128, 512);
        var scroll = SpawnTestController<BackgroundScroll>();
        scroll.SampleBeforeCameraUpdate = true;
        scroll.CheckpointHorizontalOrigin = true;
        var shake = SpawnTestController<ScreenShake>();
        shake.DurationVariationMask = 31;
        shake.MaximumPlayerX = 3840;
        shake.UseSourceLogicClock = true;
        shake.RepeatInterval = 64;
        shake.AffectBackground = false;
        shake.StartShake();
        for (int i = 0; i < 2; i++)
        {
            StepScenery(scroll);
            StepScenery(shake);
        }
        Assert.Equal(new Vector(2, 0), shake.CameraShakeOffset);
        Assert.Equal(new Vector(2, 0), scroll.BackgroundCameraPosition);
        return (scroll, shake);
    }

    private void StepGatorScenery(BackgroundScroll scroll, ScreenShake shake)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        engine.RNG.NextValue();
        StepScenery(scroll);
        StepScenery(shake);
    }

    [Fact]
    public void X2GatorDispatcherAcceptsImportedClockWithoutImportingOrResettingEnemySlots()
    {
        PrepareX2CameraPool(true);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        FinishSpawn(dispatcher);
        var receiver = Assert.IsAssignableFrom<IX2LogicClockReceiver>(dispatcher);
        receiver.AlignLogicClock(255);
        Assert.Equal(255, ((ILogicClockSource)dispatcher).LogicCounter);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        Assert.Equal(0, ((ILogicClockSource)dispatcher).LogicCounter);
        receiver.AlignLogicClock(41);
        Assert.Equal(41, ((ILogicClockSource)dispatcher).LogicCounter);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X2GatorReadyRewindsWarmSceneryAndRunsTheFirstThreeShakeRequests(bool enemies)
    {
        var (scroll, shake) = WarmGatorScenery();
        if (enemies) FinishSpawn(X2EnemyFactories.EnsureDispatcher(engine));
        var ram = GatorReady();
        if (Environment.GetEnvironmentVariable("XSHARP_TEST_X2_MOVIES") is { Length: > 0 } root)
            ram = Bk2MovieFile.Read(Path.Combine(root, "Gator Capsule.bk2")).BizHawk!.LowRam.ToArray();

        Assert.Equal(142, X2StageOpening.ReadRemaining(ram));
        engine.Camera.SetOrigin(128, 640, false);
        engine.RNG.UpdateSeed(BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0x9D6)));
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        Assert.Equal(Vector.NULL_VECTOR, engine.RestoreX2Scenery(ram));
        Assert.False(shake.CameraShakeActive);
        Assert.Equal(new Vector(0, 256), scroll.BackgroundCameraPosition);
        Assert.Equal(0, draws);
        void CheckClock(byte expected)
        {
            Assert.Equal(expected, unchecked((byte)(engine.FrameCounter + shake.ImportedLogicPhase)));
            if (enemies) Assert.Equal(expected, ILogicClockSource.GetTick(shake));
        }
        engine.AlignX2LogicClock(ram[0x9CC]);
        CheckClock(25);

        // State 143 initializes the actor without motion. State 144 steps it
        // once while the host gameplay clock still waits for the teleport.
        engine.AdvanceX2OpeningClock();
        CheckClock(26);
        engine.RNG.NextValue();
        Assert.Equal(40832, engine.RNG.Value);
        Assert.Equal(new Vector(0, 256), scroll.BackgroundCameraPosition);
        engine.AdvanceX2OpeningClock();
        CheckClock(27);
        engine.RNG.NextValue();
        engine.AdvanceX2OpeningScenery();
        Assert.Equal(new Vector(1, 256), scroll.BackgroundCameraPosition);
        Assert.Equal(56926, engine.RNG.Value);

        // The first unrelated actor draw is at 352. No recorded duration,
        // logic counter or RNG correction drives the intervening updates.
        var trace = Path.Combine(NativeLevelAnimationTests.Root, "docs/parity/native-level-animation/gator-presentation.csv");
        int samples = 0;
        foreach (var line in File.ReadLines(trace).Skip(1))
        {
            var row = line.Split(',').Select(int.Parse).ToArray();
            if (row[0] < 145) continue;
            if (row[0] > 351) break;
            StepGatorScenery(scroll, shake);
            Assert.Equal(row[4], scroll.BackgroundCameraPosition.X.Floor());
            Assert.Equal(row[6] > 0, shake.CameraShakeActive);
            Assert.Equal(new Vector(row[6] != 0 && row[8] == 0 ? 2 : 0, 0), shake.CameraShakeOffset);
            if (enemies) Assert.Equal(row[1], ILogicClockSource.GetTick(shake));
            if (row[0] == 181) Assert.Equal(5018, engine.RNG.Value);
            samples++;
        }
        Assert.Equal(207, samples);
        Assert.Equal(212, draws);
        Assert.Equal(4803, engine.RNG.Value);
    }

    [Fact]
    public void X2ReadyTeleportAdvancesTheClockAcrossWrapWithoutRunningOrdinaryActors()
    {
        var (scroll, shake) = WarmGatorScenery();
        FinishSpawn(X2EnemyFactories.EnsureDispatcher(engine));
        var frame = engine.FrameCounter;
        var position = scroll.BackgroundCameraPosition;
        var seed = engine.RNG.Value;
        engine.AlignX2LogicClock(255);
        Assert.Equal(255L, ILogicClockSource.GetTick(shake));
        engine.AdvanceX2OpeningClock();
        Assert.Equal(0L, ILogicClockSource.GetTick(shake));
        engine.AdvanceX2OpeningClock();
        Assert.Equal(1L, ILogicClockSource.GetTick(shake));
        Assert.Equal(frame, engine.FrameCounter);
        Assert.Equal(position, scroll.BackgroundCameraPosition);
        Assert.Equal(seed, engine.RNG.Value);
        StepGatorScenery(scroll, shake);
        Assert.Equal(2L, ILogicClockSource.GetTick(shake));
    }

    [Fact]
    public void X2GatorLiveImportKeepsPriorParallaxAndSeparatesTheVisiblePulseFromCameraTracking()
    {
        var (scroll, shake) = WarmGatorScenery();
        var ram = new byte[8192];
        ram[0x1FAD] = 8;
        // The source slot is not necessarily the first of the 16 records.
        int slot = 0x1518 + 15 * 48;
        ram[slot] = 1;
        ram[slot + 1] = 2;
        ram[slot + 10] = 0x16;
        GatorWord(ram, slot + 5, 763);
        GatorWord(ram, slot + 26, 256);
        GatorWord(ram, 0x1E9D, 763);
        GatorWord(ram, 0x1EA0, 423);
        GatorWord(ram, 0x1E5D, 1282);
        GatorWord(ram, 0x1E60, 847);
        ram[0x1E88] = ram[0x1E8E] = ram[0x1E90] = 1;
        ram[0x1E89] = 33;
        ram[0x1E92] = 2;
        ram[0x9CC] = 21;
        // Gator Capsule state 906, with its seed and horizontal clock.
        engine.RNG.UpdateSeed(5029);
        var offset = engine.RestoreX2Scenery(ram);
        Assert.Equal(new Vector(2, 0), offset);
        Assert.Equal(new Vector(763, 423), scroll.BackgroundCameraPosition);
        Assert.Equal(Vector.NULL_VECTOR, engine.BackgroundShakeOffset);
        Assert.Equal(offset, engine.WorldShakeOffset);
        foreach (var receiver in engine.Entities.OfType<IX2LogicClockReceiver>())
            receiver.AlignLogicClock(ram[0x9CC]);
        engine.Camera.SetOrigin(128, 642, false);
        for (int i = 1; i <= 44; i++)
        {
            StepGatorScenery(scroll, shake);
            Assert.Equal(new Vector(763 + i, 257), scroll.BackgroundCameraPosition);
            Assert.Equal(i < 33 || i >= 43, shake.CameraShakeActive);
            Assert.Equal(new Vector((i < 33 || i >= 43) && (i & 1) == 0 ? 2 : 0, 0), shake.CameraShakeOffset);
            if (i == 43) Assert.Equal(60887, engine.RNG.Value);
        }
        Assert.Equal(51616, engine.RNG.Value);
    }

    [Fact]
    public void X2GatorDoesNotBindAnUnrelatedActorOrAnInterfaceController()
    {
        var (scroll, shake) = WarmGatorScenery();
        var ram = GatorReady();
        ram[0x1522] = 0x15;
        Assert.Equal(Vector.NULL_VECTOR, engine.RestoreX2Scenery(ram));
        Assert.Equal(new Vector(2, 0), scroll.BackgroundCameraPosition);
        Assert.True(shake.CameraShakeActive);
        ram[0x1522] = 0x16;
        var menu = engine.Stage.CreateLayout("settings");
        menu.Attach(scroll);
        menu.Attach(shake);
        Assert.Equal(Vector.NULL_VECTOR, engine.RestoreX2Scenery(ram));
        Assert.Equal(new Vector(2, 0), scroll.BackgroundCameraPosition);
        Assert.True(shake.CameraShakeActive);
    }
}
