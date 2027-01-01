using System.Buffers.Binary;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3StageTaskAdmissionTests
{
    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 for pose packets and component counts.";
        }
    }

    [Fact]
    public void ExtraWorkCanExhaustTheSamePost()
    {
        byte[] state = X3FrostCorridorTests.SetupCrossing();
        state.AsSpan(0xA1, 8).Clear();
        state[0x9D3] = state[0x9D4] = 0;
        const long edge = 225 * 1364;
        Assert.False(X3TaskReturnClock.MustDiscard(edge, state.ToArray(), 150000, 8000));
        Assert.True(X3TaskReturnClock.MustDiscard(edge, state.ToArray(), 308000, 8000));
        Assert.Throws<ArgumentException>(() => X3TaskReturnClock.MustDiscard(edge + 2, state, 150000, 8000));
        Assert.Throws<NotSupportedException>(() => Cx4SpriteWork.MinimumCycles(16, 10, 112, 96, 0));
    }

    [Fact]
    public void MaskedPollCannotPrecedeTheProjectedLine()
    {
        const long odd = 262L * 1364;
        foreach (long start in new long[] { 0, 225 * 1364, odd + 239 * 1364, odd + 240 * 1364 })
        foreach (int offset in new[] { 0, 52, 496, 600, 984, 1280, 1356 })
        foreach (int work in new[] { 0, 1260, 1280, 2048, 8192, 11000, 12690 })
        {
            var floor = SnesNtscCpuClock.FromNonInterlacedPowerOn(start + offset);
            floor.AdvanceCpuWork(X3TaskReturnClock.EarliestCommandPoll(floor, work));
            Assert.Equal(0, floor.HorizontalMasterCycles);

            // $26B8. Poll after the page write, then issue the command
            // from the exact strobe phase of the first successful read.
            var measured = SnesNtscCpuClock.FromNonInterlacedPowerOn(start + offset);
            long ready = Cx4DeviceTiming.Completion(measured, 0, false);
            measured.AdvanceCpuWork(36);
            while (measured.MasterCycles < ready) measured.AdvanceCpuWork(78);
            measured.AdvanceCpuWork(90);
            Assert.True(floor.MasterCycles <= Cx4DeviceTiming.Completion(measured, work, true));
        }
    }

    [SourceFact]
    public void ShieldPacketsAndWeaponChangesUseTheNativeLengthLists()
    {
        byte[] source = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        foreach (byte pose in new byte[] { 41, 42, 43, 44, 50, 51, 52, 53 })
        {
            var queue = new X3ObjectUploadQueue();
            queue.AppendPose(source.AsSpan(5 * 0x8000, 0x8000), 0xE485, pose);
            var lengths = X3StageTaskClock.FrostUploads(pose);
            Assert.Equal(queue.Sizes.Count, lengths.Length);
            for (int i = 0; i < lengths.Length; i++) Assert.Equal(queue.Sizes[i], 32 * lengths[i]);
        }
        var orbit = new X3ObjectUploadQueue();
        orbit.AppendPose(source.AsSpan(5 * 0x8000, 0x8000), 0xDCF0, 7);
        Assert.Equal(orbit.Sizes, X3StageTaskClock.OrbUploads(7).ToArray().Select(units => (ushort)(units * 32)));
        foreach (byte offset in new byte[] { 0x4C, 0x4E, 0x62, 0x64, 0x66 })
        {
            var queue = new X3ObjectUploadQueue();
            queue.AppendRequest(source.AsSpan(6 * 0x8000, 0x8000), offset);
            var lengths = X3StageTaskClock.RequestUploads(offset);
            Assert.Equal(queue.Sizes.Count, lengths.Length);
            for (int i = 0; i < lengths.Length; i++) Assert.Equal(queue.Sizes[i], 32 * lengths[i]);
        }
    }

    [SourceFact]
    public void ReviewedImageBoundsAndTransferPacketsMatchTheirDirectories()
    {
        byte[] source = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        var bank = source.AsSpan(5 * 0x8000, 0x8000);
        for (byte pose = 0; pose < 128; pose++)
        {
            var packets = X3StageTaskClock.PoseUploads(pose);
            if (pose is 0 or 1 or 2)
            {
                var transfer = new X3PoseTransfer(0x09D8, false, (byte)(pose | 0x80), 0xCE45, 0, 0);
                var next = transfer.Advance(bank, out int clocks);
                Assert.Equal(pose == 2 ? 0 : 3, packets.Length);
                Assert.Equal(8 * packets.Length, next.Cursor);
                Assert.Equal(pose == 2 ? 944 : 4226, clocks);
            }
            if (!packets.IsEmpty)
            {
                const int table = 0xCE45 - 0x8000;
                int record = table + BinaryPrimitives.ReadUInt16LittleEndian(bank[(table + pose * 2)..]);
                for (int i = 0; i < packets.Length; i++, record += 6)
                {
                    Assert.Equal(bank[record], packets[i] * 2);
                    Assert.Equal(i == packets.Length - 1, bank[record + 5] >= 128);
                }
            }
            for (int sheet = 0; sheet < 256; sheet++)
            {
                int count = X3StageTaskClock.Components(sheet, pose);
                if (count == 0) continue;
                var data = Cx4SpriteWork.ComponentData(source, (byte)sheet, pose);
                Assert.Equal(count, data[0]);
                for (int k = 0; k < count; k++)
                {
                    int dy = (sbyte)data[3 + 4 * k];
                    int size = (data[1 + 4 * k] & 32) == 0 ? 8 : 16;
                    if (sheet == 0x39)
                    {
                        Assert.InRange(dy, 20, 51);
                        Assert.InRange(-dy - size, -59, -28);
                    }
                    else
                    {
                        Assert.InRange(dy, -32, 21);
                        Assert.InRange(-dy - size, -32, 21);
                    }
                }
                for (int axes = 0; axes <= 3; axes++)
                {
                    int mirrors = count * ((axes & 1) + (axes >> 1));
                    // Keep every component in the visible interval even
                    // for the spark extending 59 pixels above its anchor.
                    ushort y = sheet == 0x39 ? (ushort)160 : (ushort)120;
                    var command = Cx4SpriteWork.Measure(source, 100, 16,
                        [new((byte)sheet, pose, (byte)(axes << 6), y)]);
                    Assert.Equal(count, command.Accepted);
                    Assert.Equal(command.DeviceCycles, Cx4SpriteWork.MinimumCycles(16, 1, count, count, mirrors));
                    Assert.True(command.DeviceCycles > Cx4SpriteWork.MinimumCycles(16, 1, count, 0, mirrors));
                }
            }
        }
    }

    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Frost Shield")]
    public void UnassistedTaskWaitRetainsPlayerAndWeaponsUntilTheNextAdmission(string title)
    {
        string root = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!, title);
        var movie = Bk2MovieFile.Read(Path.Combine(root, "recording.bk2"));
        using var observations = File.OpenRead(Path.Combine(root, "scene-memory.bin"));
        using var stage = new PackagedStage(true);
        stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            Assert.Equal(0, game.Demo.CapturedHolds);
            var ram = new byte[8192];
            int Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address));
            int Position(int offset) => BinaryPrimitives.ReadInt32LittleEndian(ram.AsSpan(offset)) & 0xFFFFFF;
            byte selection = movie.BizHawk!.LowRam.Span[0xA0B], mode = movie.BizHawk.LowRam.Span[0x1F23];
            var held = new List<int>();
            for (int n = 1; n <= movie.FrameCount; n++)
            {
                long frame = game.FrameCounter;
                game.AdvanceMovieLogic();
                Assert.Equal(n, game.Demo.Position);
                if (game.Demo.PlayerDispatched && game.FrameCounter != frame)
                {
                    byte next = game.X3ChargeSelection;
                    mode = X3MeterWork.SelectWeapon(selection, next, mode).AfterDraw;
                    selection = next;
                }
                if (n < 13) continue;
                if (game.FrameCounter == frame)
                {
                    held.Add(n);
                    Assert.NotNull(game.Demo.X3TaskWork);
                }
                if (n == 734)
                    Assert.Equal(new X3StageTaskClock.Work(278306, 8899, 14, 0), game.Demo.X3TaskWork);
                observations.Position = n * ram.Length;
                observations.ReadExactly(ram);
                Assert.True((ram[0xA0B], ram[0x1F23]) == (selection, mode),
                    $"Display {n}. Expected weapon {ram[0xA0B]}, mode {ram[0x1F23]}. Observed {selection}, {mode}.");
                var player = game.Player;
                Assert.True((ram[0x9CB], ram[0x9CC]) == (player.X3TaskCounter, player.X3LogicCounter),
                    $"Display {n}. Expected task {ram[0x9CB]}, logic {ram[0x9CC]}. Observed {player.X3TaskCounter}, {player.X3LogicCounter}.");
                if (n < 721) continue;
                if (n is >= 3212 and <= 3216 or >= 3589 and <= 3594)
                {
                    // Ground and airborne recovery take different paths
                    // through the +$50 gate before the fixed armor pass.
                    var followers = Assert.IsType<X3ArmorFollowers>(player.X3Followers);
                    Assert.Equal(2, followers.Active.Count());
                    foreach (var part in followers.Active)
                        Assert.Equal(X3ArmorPose.Read(ram.AsSpan(part.Address, 32)).Pending, part.Pose.Pending);
                }
                Assert.Equal((ram[0x9FF] & 127) << 16, player.Health.RawValue);
                Assert.True(Word(0x9D6) == game.RNG.Value,
                    $"Display {n}. Expected seed {Word(0x9D6):X4}, observed {game.RNG.Value:X4}.");
                if (n is >= 1134 and <= 1275 or >= 1441 and <= 1447)
                {
                    Assert.Equal((byte?)(ram[0x9EF] & 127), player.X3Followers.TransferImage);
                    if (n == 1136)
                    {
                        Assert.True(player.TryGetNativeArmorPose(out _, out var ticks));
                        Assert.Equal(ram[0x9EB], ticks);
                    }
                    if (n is >= 1442 and <= 1445) Assert.Equal(ram[0x9EB], player.X3PreWalkTicks);
                    if (n == 1446) Assert.Equal(ram[0x9EB], player.X3MovementRequestTicks);
                }
                if (n is >= 5118 and <= 5122)
                {
                    const ushort ring = 0x1358;
                    var pool = game.Entities.OfType<SnesObjectPoolController>().Single(p => p.StartAddress == 0x1318).Pool;
                    Assert.Equal(ram[ring] != 0, pool.TryGetOwner(ring, out int index));
                    if (ram[ring] != 0)
                    {
                        var shot = Assert.IsType<XSharp.Enemies.X3.CrablasterShot>(game.Entities[index]);
                        Assert.Equal(0, shot.Side);
                        Assert.Equal((ram[ring + 14] & 128) != 0, shot.Visible);
                    }
                }
                if (n is >= 4158 and <= 4300)
                {
                    var projectiles = game.Entities.OfType<SnesObjectPoolController>().Single(p => p.StartAddress == 0x1318).Pool;
                    for (ushort slot = 0x1318; slot < 0x1518; slot += 64)
                    {
                        Assert.Equal(ram[slot] != 0, projectiles.TryGetOwner(slot, out int index));
                        if (ram[slot] == 0) continue;
                        var owner = Assert.IsAssignableFrom<INativeProjectileContact>(game.Entities[index]);
                        Assert.True(ram[slot + 10] == owner.NativeProjectileId,
                            $"Display {n}, slot {slot:X4}. Expected {ram[slot + 10]}, observed {owner.NativeProjectileId}.");
                        Assert.Equal((Position(slot + 4), Position(slot + 7)),
                            (game.Entities[index].Origin.X.RawValue >> 8, game.Entities[index].Origin.Y.RawValue >> 8));
                    }
                }
                if (n is 2034 or 2044)
                {
                    // The body creates four pieces. The rotor later adds two
                    // more to the same list, behind lower physical slots.
                    var effects = game.Entities.OfType<SnesObjectPoolController>().Single(p => p.StartAddress == 0x1818).Pool;
                    ushort[] debris = n == 2034 ? [0x18D8, 0x18F8, 0x1918, 0x1938] : [0x1978, 0x1998];
                    Sprite? previous = null;
                    foreach (ushort slot in debris)
                    {
                        Assert.True(effects.TryGetOwner(slot, out int index));
                        var piece = Assert.IsType<XSharp.Enemies.X3.EarthCommanderFragment>(game.Entities[index]);
                        Assert.Equal(ram[slot + 18], piece.ReleasedQueue);
                        if (previous != null)
                        {
                            Assert.Equal(0, piece.GetSpawnPriority([previous]));
                            Assert.Equal(-1, previous.GetSpawnPriority([piece]));
                        }
                        previous = piece;
                    }
                }
                if (n is >= 3158 and <= 3182 or >= 4085 and <= 4151 or >= 4973 and <= 4994 or >= 5336 and <= 5410)
                {
                    // The two child releases clear +$50. The two exits
                    // without a muzzle retain the accumulated countdown.
                    Assert.Equal(ram[0xA28] != 255, player.Shooting);
                    Assert.Equal((byte?)(ram[0x9EF] & 127), player.X3Followers.TransferImage);
                    if (n is 4088 or 5339) Assert.Equal(ram[0x9EB], player.X3MovementRequestTicks);
                    if (n is >= 5377 and <= 5384) Assert.Equal(ram[0x9EB], player.HorizontalDashPresentation?.Ticks);
                }
                if (n is >= 3558 and <= 3595)
                {
                    // $04:865F leaves +$6F active when the held shield
                    // loses its socket and pays a final +$50 increment.
                    Assert.True((ram[0xA47] == 0) == player.Shooting,
                        $"Display {n}. Selector {ram[0xA47]:X2}, shooting {player.Shooting}.");
                    Assert.Equal((byte?)(ram[0x9EF] & 127), player.X3Followers.TransferImage);
                    if (ram[0x9DA] == 8)
                        Assert.Equal(ram[0x9EB], player.AirPresentation?.Ticks);
                }
                if (n is >= 3179 and <= 3189)
                {
                    Assert.Equal(ram[0x9DA] == 0x0E, player.TakingDamage);
                    if (player.TakingDamage) Assert.Equal((byte?)(ram[0x9EF] & 127), player.X3Followers.TransferImage);
                }
                if (n is >= 4976 and <= 5035)
                {
                    // The child hits the crab on the scan following
                    // its last advance. Shell fragments consume RNG later.
                    const ushort childSlot = 0x1118;
                    var pool = game.Entities.OfType<SnesObjectPoolController>().Single(p => p.StartAddress == 0x10D8).Pool;
                    Assert.True(pool.TryGetOwner(childSlot, out int index));
                    var child = Assert.IsType<X3FrostShieldWeapon>(game.Entities[index]);
                    Assert.True(child.Detached);
                    if (n is >= 5024 and <= 5030)
                    {
                        var effects = game.Entities.OfType<SnesObjectPoolController>().Single(p => p.StartAddress == 0x1818).Pool;
                        Assert.True(effects.TryGetOwner(0x18D8, out int trailOwner));
                        var trail = Assert.IsType<X3FrostTrail>(game.Entities[trailOwner]);
                        Assert.Equal(ram[0x18EA], trail.ReleasedQueue);
                        Assert.Equal(ram[0x18EB], trail.Remaining);
                        Assert.Equal(n > 5024, trail.Visible);
                        Assert.Equal(0, trail.GetSpawnPriority([child]));
                        foreach (var fragment in game.Entities.OfType<X3FrostFragment>())
                        {
                            if (!fragment.Alive || fragment.MarkedToRemove || !fragment.Visible) continue;
                            Assert.True(fragment.NativeSlot.Address < trail.NativeSlot.Address);
                            Assert.Equal(0, trail.GetSpawnPriority([fragment]));
                            Assert.Equal(-1, fragment.GetSpawnPriority([trail]));
                        }
                    }
                    Assert.Equal(ram[childSlot + 1], child.TraceController!.Value.Routine);
                    Assert.Equal((Position(childSlot + 4), Position(childSlot + 7)),
                        (child.Origin.X.RawValue >> 8, child.Origin.Y.RawValue >> 8));
                    if (n <= 5031)
                        Assert.Equal(((short)Word(childSlot + 26), -(short)Word(childSlot + 28)),
                            (child.Velocity.X.RawValue >> 8, child.Velocity.Y.RawValue >> 8));
                }
                Assert.Equal((Position(0x9DC), Position(0x9DF)), (player.Origin.X.RawValue >> 8, player.Origin.Y.RawValue >> 8));
                Assert.Equal(((short)Word(0x9F2), -(short)Word(0x9F4)), (player.Velocity.X.RawValue >> 8, player.Velocity.Y.RawValue >> 8));
                Assert.Equal((Word(0x1E5D), Word(0x1E60)), (game.Camera.Left.Floor(), game.Camera.Top.Floor()));
                bool window = n <= 829 || n is >= 2896 and <= 2924 or >= 3976 and <= 4018 or >= 4328 and <= 4380;
                if (window)
                {
                    var charge = player.NativeBusterChargeState;
                    Assert.Equal((ram[0xA2F], ram[0xA30], ram[0xA32], ram[0xA33]),
                        (charge.Counter, charge.Phase, charge.PaletteTimer, charge.PaletteLevel));
                    Assert.True((ram[0x9EF] & 127) == player.X3Followers.TransferImage,
                        $"Display {n}. Expected image {ram[0x9EF] & 127}, observed {player.X3Followers.TransferImage}.");
                }
                var shots = game.Entities.OfType<SnesObjectPoolController>().Single(p => p.StartAddress == 0x10D8).Pool;
                for (ushort slot = 0x10D8; slot < 0x1318; slot += 64)
                {
                    if (!window && (ram[slot] == 0 || ram[slot + 10] is not (0x0D or 0x16 or 0x21))) continue;
                    Assert.Equal(ram[slot] != 0, shots.TryGetOwner(slot, out int owner));
                    if (ram[slot] == 0) continue;
                    var shot = Assert.IsType<X3FrostShieldWeapon>(game.Entities[owner]);
                    var state = shot.TraceController!.Value;
                    Assert.Equal((ram[slot + 1], ram[slot + 2], shot.Charged ? Word(slot + 58) : ram[slot + 58], ram[slot + 23] & 127),
                        (state.Routine, state.Phase, state.Timer, (int)state.Image));
                    Assert.Equal((Position(slot + 4), Position(slot + 7)), (shot.Origin.X.RawValue >> 8, shot.Origin.Y.RawValue >> 8));
                    Assert.Equal(ram[slot + 10], shot.NativeWeaponIndex);
                    Assert.Equal((ram[slot + 14] & 128) != 0, shot.Visible);
                    Assert.Equal(((short)Word(slot + 26), -(short)Word(slot + 28)),
                        (shot.Velocity.X.RawValue >> 8, shot.Velocity.Y.RawValue >> 8));
                    // An attached shield follows the muzzle and leaves
                    // both speed words at the values from the prior flight.
                    if (shot.Charged && !shot.Detached)
                        Assert.Equal(((ushort)Word(slot + 26), (ushort)Word(slot + 28)),
                            (shots.ReadRetainedWord(owner, 26), shots.ReadRetainedWord(owner, 28)));
                }
            }
            Assert.Equal(new[] { 734, 757, 762, 778, 781, 784, 788, 790, 792, 794, 796, 801, 805, 817,
                2905, 2911, 2917, 3985, 4012, 4337, 4355 }, held);
        }
        finally { game.Demo.StopPlayback(); }
    }
}
