using System.Buffers.Binary;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3PauseEffectImportTests
{
    [Fact]
    public void APartialVacancyRestoreValidatesTheRangeAndPreservesOccupiedRecords()
    {
        var pool = new ContentObjectSlotPool(0x1818, 32, 40, useNativeSlots: true);
        var ram = new byte[8192];
        ram[0x1818 + 4] = 64;
        ram[0x1838 + 4] = 80;
        ram[0x1858 + 4] = 96;
        ram[0x1858 + 1] = 1;
        ram[0x1CF8 + 7] = 120;
        Assert.True(pool.TryAllocateAt(8, 1, out _));
        pool.RestoreVacantRecords(ram, 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => pool.RestoreVacantRecords(ram, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => pool.RestoreVacantRecords(ram, 41));
        Assert.Throws<ArgumentException>(() => pool.RestoreVacantRecords(new byte[8191], 7));
        Assert.Equal(0, pool.VacantRecord(0)[4]);
        pool.RestoreVacantRecords(ram, 40);
        Assert.Equal(64, pool.VacantRecord(0)[4]);
        Assert.Equal(120, pool.VacantRecord(39)[7]);
        Assert.Equal(0, pool.VacantRecord(2)[4]);
        Assert.True(pool.TryGetOwnedSlot(8, out var owner));
        Assert.Equal(0x1838, owner.Address);
        Assert.Equal(0, owner.FractionX);
    }

    [Fact]
    public void MissingOrIncompleteSavedPageDoesNotInventSevenEmptyRecords()
    {
        const int status = 0x10C, dirty = status + 0xC568, data = dirty + 0xC568;
        const int page = 0x5CA;
        var state = new byte[data + 2 * 4096 + 149];
        state[status + page] = 2;
        state[dirty + 0x210] = 1; // .invis does not occupy a saved page.
        state[dirty + 0x5AE] = 1;
        var expected = Enumerable.Range(1, 224).Select(i => (byte)i).ToArray();
        expected.CopyTo(state, data + 4096 + 0xCAC);
        Assert.True(BsnesCx4Waterbox.X3PauseEffects(state).IsEmpty);
        state[dirty + page] = 1;
        Assert.True(BsnesCx4Waterbox.X3PauseEffects(state.AsSpan(0, state.Length - 1)).IsEmpty);
        var saved = BsnesCx4Waterbox.X3PauseEffects(state);
        state.AsSpan().Clear();
        Assert.True(saved.Span.SequenceEqual(expected));
    }

    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void LowRamOnlyStartsKeepTheUnmodifiedImporter(OriginalGame game)
    {
        byte[] ram = new byte[8192];
        ram[0x1ED9] = 4;
        ram[0x185C] = 0x80;
        var movie = DemoMovieTests.SavedMovie(5, "|..|............|", ram, cx4Game: game);
        var start = MovieSceneTrace.RequireStartup(movie);
        Assert.Equal(game, start.Game);
        Assert.True(start.InitialX3PauseEffects.IsEmpty);
        Assert.Equal(0x80, start.LowRam.Span[0x185C]);
    }

    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Frost Shield", true)]
    [InlineData("Frost Shield", false)]
    public void PauseReturnRestoresTheSavedProgramsBeforeTheFirstEffectReuse(string title, bool originalSlots)
    {
        string root = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!, title);
        var movie = Bk2MovieFile.Read(Path.Combine(root, "recording.bk2"));
        using var observations = File.OpenRead(Path.Combine(root, "scene-memory.bin"));
        using var stage = new PackagedStage(originalSlots);
        var start = MovieSceneTrace.RequireStartup(movie);
        stage.LoadMovie(start);
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        // No paired clock, reference inputs or post-import writes to the game.
        game.Demo.StartPartialPlayback(movie);
        try
        {
            var slots = originalSlots ? SnesObjectPoolController.GetOrCreate(game, 0x1818, 32, 40).Pool : null;
            var ram = new byte[8192];
            for (int frame = 0; frame <= 733; frame++)
            {
                if (frame > 0) game.AdvanceMovieLogic();
                Assert.Equal(frame, game.Demo.Position);
                observations.ReadExactly(ram);
                if (frame < 3)
                {
                    if (slots != null)
                    {
                        Assert.Equal(0, slots.VacantRecord(2)[4]);
                        Assert.True(slots.TryGetOwner(0x1818, out int owner));
                        var borrowed = Assert.IsType<PaletteAnimation>(game.Entities[owner]);
                        Assert.Equal((BinaryPrimitives.ReadInt32LittleEndian(ram.AsSpan(0x181C)) & 0xFFFFFF,
                                      BinaryPrimitives.ReadInt32LittleEndian(ram.AsSpan(0x181F)) & 0xFFFFFF),
                            (borrowed.Origin.X.RawValue >> 8, borrowed.Origin.Y.RawValue >> 8));
                        Assert.Equal(ram[0x1823], borrowed.X3PauseSelector);
                        Assert.Equal($"animations/palette-{start.InitialX3PauseEffects.Span[11]:X2}.json", borrowed.Program);
                        Assert.True(slots.TryGetOwner(0x1838, out int neighbor));
                        Assert.Null(Assert.IsType<PaletteAnimation>(game.Entities[neighbor]).X3PauseSelector);
                    }
                    continue;
                }
                if (frame == 3)
                {
                    // $00:CB54 finishes before the fade and the first gameplay dispatch.
                    if (slots != null)
                        for (int i = 2; i < 7; i++)
                            Assert.True(slots.VacantRecord(i).SequenceEqual(ram.AsSpan(0x1818 + 32 * i, 32)),
                                $"Saved vacant small effect {i} was not restored.");
                    foreach (int address in new[] { 0x1818, 0x1838 })
                    {
                        string program = $"animations/palette-{ram[address + 11]:X2}.json";
                        var palette = game.Entities.OfType<PaletteAnimation>().Single(p =>
                            p.Alive && !p.MarkedToRemove && p.Program == program);
                        Assert.Null(palette.X3PauseSelector);
                        Assert.Equal(ram[address + 19], palette.Remaining);
                    }
                    if (!originalSlots) break;
                }
                if (frame < 13) continue;
                if (frame is >= 348 and <= 358)
                {
                    // The contact visit publishes the new player position before
                    // the ordinary stage freezes. The fixed pass keeps that pose.
                    var followers = Assert.IsType<X3ArmorFollowers>(game.Player.X3Followers);
                    Assert.Equal(2, followers.Active.Count());
                    foreach (var part in followers.Active)
                        Assert.Equal(X3ArmorPose.Read(ram.AsSpan(part.Address, 32)), part.Pose);
                }

                // Seven records for 721 independent gameplay observations. At
                // the next sample the interrupted task already needs its own clock.
                for (ushort address = 0x1818; address < 0x18F8; address += 32)
                {
                    bool found = slots!.TryGetOwner(address, out int owner);
                    Assert.True((ram[address] != 0) == found, $"Unexpected owner at {frame} / ${address:X4}");
                    if (!found) continue;
                    var actor = game.Entities[owner];
                    Assert.True(actor.Alive || actor.Spawning);
                    if (actor is PaletteAnimation palette)
                    {
                        int id = ram[address + 11];
                        Assert.Equal($"animations/palette-{id:X2}.json", palette.Program);
                        Assert.Null(palette.X3PauseSelector);
                        Assert.Equal(ram[address + 19], palette.Remaining);
                        Assert.Equal(BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address + 20)),
                            BaseEngine.X3PaletteStarts[id] + 3 * palette.AnimationFrame);
                    }
                    int x = BinaryPrimitives.ReadInt32LittleEndian(ram.AsSpan(address + 4)) & 0xFFFFFF;
                    int y = BinaryPrimitives.ReadInt32LittleEndian(ram.AsSpan(address + 7)) & 0xFFFFFF;
                    Assert.True(x == actor.Origin.X.RawValue >> 8 && y == actor.Origin.Y.RawValue >> 8,
                        $"Unexpected position at {frame} / ${address:X4}");
                }
            }
        }
        finally
        {
            game.Demo.StopPlayback();
        }
    }
}

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3PauseEffectBackupTouchesOnlyTheFirstSevenSlotsAtTheCopy(bool saved)
    {
        engine.UseOriginalObjectSlots = true;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.NONE);
        var demo = BeginX3PauseReturn(X3PauseReturnRam());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var before = new byte[8192];
        var backup = new byte[224];
        for (int i = 0; i < 40; i++)
        {
            before[0x1818 + 32 * i + 4] = (byte)(i + 1);
            if (i < 7) backup[32 * i + 4] = (byte)(i + 100);
        }
        pool.RestoreVacantRecords(before);
        if (saved)
            typeof(BizHawkStart).GetProperty(nameof(BizHawkStart.InitialX3PauseEffects),
                BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(demo.ImportedStart,
                    new ReadOnlyMemory<byte>(backup));

        for (int visit = 1; visit <= 4; visit++)
        {
            Assert.True(demo.TryResolveInput(Keys.NONE, out var input));
            Assert.True(demo.AdvanceX3PauseReturn(player, input));
            for (int i = 0; i < 40; i++)
            {
                var expected = saved && visit >= 3 && i < 7 ? backup.AsSpan(32 * i, 32)
                    : before.AsSpan(0x1818 + 32 * i, 32);
                Assert.True(pool.VacantRecord(i).SequenceEqual(expected), $"Slot {i} at visit {visit}.");
            }
        }
        demo.StopPlayback();
    }
}
