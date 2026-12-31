using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2MothSlopeStartTests
{
    private sealed class WithStageAttribute : TheoryAttribute
    {
        public WithStageAttribute()
        {
            if (!BootstrapGraphicsSource.Available)
                Skip = "Set XSHARP_TEST_ROM_X2 to the X2 image.";
        }
    }

    [WithStage]
    [InlineData(-9, 21800, false, 0xF8)]
    [InlineData(-8, 17244, true, 8)]
    [InlineData(-1, 17244, true, 8)]
    [InlineData(0, 14596, true, 0)]
    [InlineData(15, 14596, true, 0)]
    [InlineData(16, 19902, true, 0xF8)]
    [InlineData(23, 19902, true, 0xF8)]
    [InlineData(24, 21800, false, 0xF8)]
    public void AJumpTestsTheLadderBeforeMoving(int dx, int clocks, bool mounted, byte offset)
    {
        int x = (5536 + dx) * 256 + 11, y = 355 * 256 + 2;
        var before = new X2PlayerDispatchState(new(x, y, 0, 979, 885, -1536, 64),
            default, new(4, 0, 0xA2, 0xA5D3), 0x22, 6, 2, 0xA153, 0x62, 0, 0);
        var work = X2PlayerDispatchWorkPlanner.MeasureNormal(before, new(0x8900, 0x900, 0, 0),
            X2LatePlayerWorkPlannerTests.StageForeground(2));
        Assert.Equal(clocks, work.IntrinsicMasterCycles);
        var player = work.Player;
        Assert.Equal(mounted ? 0x24 : 6, player.Mode);
        Assert.Equal(mounted ? 0 : 2, player.Substate);
        Assert.Equal(mounted ? 42 : 0, player.Timers.StepTime);
        Assert.Equal(offset, player.Ladder.Offset86);
        Assert.Equal(x + (mounted ? 0 : 885), player.Motion.XRaw);
        Assert.Equal(y - (mounted ? 0 : 915), player.Motion.YRaw);
        Assert.Equal(885, player.Motion.VelocityX);
        Assert.Equal(mounted ? 979 : 915, player.Motion.VelocityY);
        Assert.Equal(mounted ? 4 : 3, player.Animation.Remaining);
    }

    private sealed class SlopeStartAttribute : FactAttribute
    {
        public SlopeStartAttribute()
        {
            if (!BootstrapGraphicsSource.Available ||
                !Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")))
                Skip = "Set XSHARP_TEST_MOVIES and XSHARP_TEST_ROM_X2 for the saved X2 slope start.";
        }
    }

    [SlopeStart]
    public void TheSavedPlayerSelectsThreeWeaponsDashesAndJumpsUpTheSlope()
    {
        var (start, inputs) = X2SchedulerStartTests.Read("slope jumps");
        var ram = start.LowRam.Span;
        var image = BootstrapGraphicsSource.ReadImage();
        var terrain = X2LatePlayerWorkPlannerTests.StageForeground(1);
        var game = X2NormalGameplayClock.ResumePlayer(start, X2NormalPlayerAdmission.Pad(inputs[0]),
            [64, 128, 32, 8, 4, 1], out var entry);
        var particle = X2ChargeParticleTask.FromInitialState(ram);
        var bounds = new X2CameraBoundsControl();
        bounds.ImportInitialState(ram);

        static ushort Word(ReadOnlySpan<byte> data, int i) => BinaryPrimitives.ReadUInt16LittleEndian(data[i..]);
        var triggers = new List<X2GraphicsTrigger>();
        ushort occupiedTriggers = 0;
        for (int slot = 0; slot < 16; slot++)
        {
            int a = 0x1D18 + 16 * slot;
            if (ram[a] == 0) continue;
            ushort link = Word(ram, a + 12);
            triggers.Add(new(ram[a + 10], ram[a + 11], ram[a + 1], ram[a + 2], Word(ram, a + 5),
                Word(ram, a + 8), link != 0, link, (byte)slot));
            occupiedTriggers |= (ushort)(1 << slot);
        }

        Assert.Equal(0x33, ram[0x1822]);
        var palette = new X2PaletteUploadTask(ram[0x1823], Word(ram, 0x182C), ram[0x182B]);
        var effects = new X2NormalStageTasks.DashEffect?[40];
        var fractions = new byte[40];
        ulong occupied = 0;
        for (int i = 0; i < 40; i++)
        {
            if (Word(ram, 0x1818 + 32 * i) != 0) occupied |= 1UL << i;
            fractions[i] = ram[0x181F + 32 * i];
        }
        Assert.Equal(1UL, occupied);
        var handlers = new int[40];
        var sprites = new X2Cx4SpriteRecord[40];
        var commands = new Queue<byte>();
        X2NmiAudioState Pending() => commands.TryPeek(out byte cue) ? new(true, true, cue) : default;
        byte floor = ram[0xA07];
        using var projected = new MemoryStream();
        using var fields = new BinaryWriter(projected);
        using var arrivals = new MemoryStream();
        using var clocks = new BinaryWriter(arrivals);
        for (int t = 1; t <= 38; t++)
        {
            if (t > 1)
            {
                var next = game.BeginDisplay(X2NormalPlayerAdmission.Pad(inputs[t - 1]), Pending());
                Assert.NotNull(next);
                entry = next.Value;
                if (entry.NmiEntry.HasValue && commands.Count != 0) commands.Dequeue();
            }
            Assert.NotNull(entry.NmiEntry);
            clocks.Write(entry.NmiEntry.Value);
            clocks.Write(game.Clock.MasterCycles);

            var prior = game.Player;
            var work = game.DispatchSelectedWeapon(occupied, terrain, (ram[0x1FD0] & 2) != 0,
                image.AsSpan(6 * 32768, 32768), 0, particle);
            clocks.Write(game.Clock.MasterCycles);
            X2NormalStageTasks.AllocateEffects(prior, work, effects, fractions);
            occupied = work.SmallSlots;
            if (work.SelectionSound is byte command) commands.Enqueue(command);
            if (work.RefreshArmor && work.Player.Mode == 0x14) commands.Enqueue(10);
            if (prior is { Mode: 6, Substate: 0 }) commands.Enqueue(8);
            if (work.Player.Mode == 6 && prior.Mode != 6) floor = 8;
            game.ResolvePlayer(floor, work.Player.Ladder.Skip64, terrain);
            game.TrackCamera(bounds);

            int count = 0;
            int active = X2NormalStageTasks.VisitEffects(game, effects, fractions, ref occupied, handlers,
                sprites, ref count, out int sparks);
            int update = palette.Visit(game.Loader.Queue, image.AsSpan(5 * 32768, 32768),
                image.AsSpan(6 * 32768, 32768), 1, (ushort)(game.Player.Motion.XRaw >> 8),
                (ushort)(game.Player.Motion.YRaw >> 8), ram[0x9FF]).IntrinsicMasterCycles;
            var placements = new X2TriggerPlacementBuffer(occupiedTriggers, 0, true, occupied, [Word(ram, 0x1824)]);
            var end = game.CompleteDisplay(image, 1, [update, .. handlers.AsSpan(0, active)], triggers.ToArray(),
                ram[0x9FF], ram[0x1FD1], true, sprites.AsSpan(0, count), [], true, true, placements: placements,
                priorityCounts: [0, (byte)(count - sparks), (byte)sparks, 0, 0, 0],
                itemSlots: ram.Slice(0x1518, 768), audio: Pending());
            Assert.False(end.Discarded);
            Assert.Empty(placements.Added);
            Assert.Empty(placements.PendingEnemies);
            for (int i = 0; i < triggers.Count; i++)
            {
                if (end.Triggers[i].BoundWrites != 0)
                    bounds.Request(X2GraphicsTriggerWorkPlanner.ReadCameraRequest(triggers[i], 1,
                        image.AsSpan(2 * 32768, 32768), bounds.Requested));
                triggers[i] = end.Triggers[i].Retain(triggers[i]);
            }
            clocks.Write(end.ArmorEntry);
            clocks.Write(end.HudEntry);
            clocks.Write(end.Sprites.Restored + 44); // $D2AA after RTL, with no intervening refresh.
            clocks.Write(end.SlotAcknowledgement);
            Snapshot(fields, game);
        }

        // test_x2_moth_saved_load regenerates both digests from the CPU.
        Assert.Equal(38 * 76, projected.Length);
        Assert.Equal("82B6D7023AFE702E226C12AB03C5071DDEE44762E3EBD4C935EF9E27C2AD1C2B",
            Convert.ToHexString(SHA256.HashData(projected.ToArray())));
        Assert.Equal("15384832713DB375C0DF36CE78F5A13C82A52E5B7FCABA3BAB9FA10E1280809D",
            Convert.ToHexString(SHA256.HashData(arrivals.ToArray())));
    }

    private static void Snapshot(BinaryWriter fields, X2NormalGameplayClock game)
    {
        var p = game.Player;
        fields.Write(p.Mode);
        fields.Write(p.Substate);
        fields.Write((byte)p.Motion.XRaw);
        fields.Write((ushort)(p.Motion.XRaw >> 8));
        fields.Write((byte)p.Motion.YRaw);
        fields.Write((ushort)(p.Motion.YRaw >> 8));
        fields.Write(p.Animation.Flags);
        fields.Write(p.Flags11);
        fields.Write(p.Animation.Remaining);
        fields.Write(p.Animation.ScriptAddress);
        fields.Write(p.Animation.FrameFlags);
        fields.Write(p.Motion.VelocityX);
        fields.Write(p.Motion.VelocityY);
        fields.Write(p.Motion.GravityY);
        fields.Write(p.Descriptor20);
        fields.Write(p.Contacts2B);
        fields.Write(p.Contact2C);
        fields.Write(p.SideTile2D);
        fields.Write(p.Slope2E);
        fields.Write(p.Arm.Weapon33);
        fields.Write(p.Shot.Active35);
        fields.Write(game.Held);
        fields.Write(game.Pressed);
        fields.Write(p.Timers.StepTime);
        fields.Write(p.Timers.WalkGrace);
        fields.Write(p.Shot.Timer50);
        fields.Write(p.Timers.TapTime);
        fields.Write(p.Timers.DashTime);
        fields.Write(p.Timers.TapDirection);
        fields.Write(p.Timers.Tap);
        fields.Write(p.DashBoost55);
        fields.Write(p.Shot.Charge57);
        fields.Write(p.Shot.ChargeMode58);
        fields.Write(p.Arm.PaletteCountdown5A);
        fields.Write(p.Arm.PaletteTimer5B);
        fields.Write(p.Motion.AirSpeed);
        fields.Write(p.Motion.TerminalY);
        fields.Write(p.Ladder.Skip64);
        fields.Write(p.Arm.Direction69);
        fields.Write(p.Timers.DustCount);
        fields.Write(p.Motion.SurfaceDrift);
        fields.Write(p.Arm.Charged7D);
        fields.Write(p.Arm.Active7E);
        fields.Write(p.Timers.Sequence);
        fields.Write(p.Timers.SequenceTime);
        fields.Write(p.Arm.PaletteSelector82);
        fields.Write(p.Ladder.Offset86);
        fields.Write(p.FallFlags87);
        fields.Write(p.Arm.Stock8E);
        fields.Write(p.Arm.Stock8F);
        fields.Write(p.CachedFrame);
        fields.Write(p.Arm.TriggerA5);
        fields.Write((byte)(game.Loader.Queue.Transfers.Length * 8));
        fields.Write(game.LogicCounter);
        fields.Write(game.Seed);
        fields.Write(game.CameraX);
        fields.Write(game.CameraY);
        fields.Write(game.BackgroundX);
        fields.Write(game.BackgroundY);
        fields.Write((byte)game.Loader.Queue.UsedUnits);
    }
}
