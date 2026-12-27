using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class VictoryCrystalPlayer : Player
    {
        internal int LegacyCelebrations { get; private set; }

        internal override void PlaySound(string name, bool ignoreUpdatesUntilFinished = false)
        {
            if (name == "X Upgrade Complete")
                LegacyCelebrations++;
        }
    }

    private (VictoryCrystalPlayer Player, Action Visit, List<byte> Requests) PrepareVictoryCrystal()
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManXStrict;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)8);
        PrepareFacingSprite<X1CapsuleCrystalEffect>(X1CapsulePresentation.CrystalKey, "Original", 4);
        var type = typeof(VictoryCrystalPlayer);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        var player = engine.Entities.Create<VictoryCrystalPlayer>().Target;
        player.CapturePhysics(engine.PlayerPhysics);
        player.Alive = true;
        player.Health = 16;
        player.Direction = Direction.RIGHT;
        player.Origin = (127, 175);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var requests = new List<byte>();
        engine.NativeSoundRequested += request =>
        {
            Assert.Equal(OriginalGame.X1, request.Game);
            requests.Add(request.Command);
        };

        const BindingFlags fields = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(Player).GetField("victoryPhase", fields)!.SetValue(player, Player.X1VictoryPhase.Wait);
        typeof(Player).GetField("victoryTimer", fields)!.SetValue(player, 1);
        return (player, typeof(Player).GetMethod("AdvanceX1Victory", fields)!.CreateDelegate<Action>(player), requests);
    }

    [Fact]
    public void PenguinVictoryCrystalUsesTheOldMarkerAndPreservesTheReleasedRecord()
    {
        using var source = new GZipStream(File.OpenRead(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/X1/penguin-fight.bin.gz")), CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        for (int i = 0; i <= 3057; ++i)
            source.ReadExactly(ram);
        static int Word(ReadOnlySpan<byte> data, int offset) => BinaryPrimitives.ReadUInt16LittleEndian(data[offset..]);
        static Vector Position(ReadOnlySpan<byte> row) => new(
            FixedSingle.FromPixelsAndSubPixels(Word(row, 5), row[4]),
            FixedSingle.FromPixelsAndSubPixels(Word(row, 8), row[7]));

        var (player, visit, requests) = PrepareVictoryCrystal();
        var frame = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        pool.RestoreVacantRecords(ram);
        var camera = new Vector(Word(ram, 0x1E4D), Word(ram, 0x1E50));
        player.Origin = Position(ram.AsSpan(0x0BA8)) - camera;
        engine.RNG.UpdateSeed((ushort)Word(ram, 0x0BA6));
        X1CapsuleCrystalEffect? actor = null;
        int active = 0, submitted = 0;
        for (int i = 3058; i <= 3116; ++i)
        {
            bool marker = (ram[0x0BA8 + 15] & 1) != 0;
            source.ReadExactly(ram);
            frame.SetValue(engine, engine.FrameCounter + 1);
            int before = requests.Count;
            visit();
            Assert.Equal(marker ? 1 : 0, requests.Count - before);
            Assert.Equal(ram[0x0B72], requests.LastOrDefault());
            // With no native bank the existing cue supplies the sound once.
            Assert.Equal(requests.Count, player.LegacyCelebrations);
            if (actor != null)
                StepScenery(actor);
            engine.CompleteGameplaySpawns();
            actor = engine.Entities.OfType<X1CapsuleCrystalEffect>()
                .SingleOrDefault(e => e.Alive && !e.MarkedToRemove);
            actor?.PostThink();

            Assert.Equal(Word(ram, 0x0BA6), (int)engine.RNG.Value);
            Assert.Equal(Position(ram.AsSpan(0x0BA8)), player.Origin + camera);
            Assert.Equal(ram[0x0BAB] == 10 ? Player.X1VictoryPhase.Pose : Player.X1VictoryPhase.Depart,
                player.VictoryPhase);
            for (int n = 0; n < 31; ++n)
                Assert.Equal(ram[0x1928 + 32 * n] == 0, pool.IsVacant(n));

            var slot = ram.AsSpan(0x1928, 32);
            Assert.Equal(slot[0] != 0, actor != null);
            if (actor == null)
                continue;

            active++;
            Assert.Equal(0x2D10, Word(slot, 10));
            Assert.Equal(0, actor.NativeSlot);
            Assert.Equal(Position(slot), actor.Origin + camera);
            Assert.Equal((slot[17] & 64) != 0 ? Direction.RIGHT : Direction.LEFT, actor.Direction);
            Assert.Equal((slot[14] & 128) != 0, actor.Visible);
            if (actor.Visible)
                submitted++;
            var state = actor.ControlState!.Value;
            Assert.Equal(0xE738 + state.Entry * 3, Word(slot, 20));
            Assert.Equal(slot[19], state.Remaining);
            Assert.Equal(slot[15], X1CapsulePlayerData.Crystal[state.Entry].Flags);
            Assert.Equal(slot[23] & 127, actor.CurrentAnimation.CurrentFrame);
        }
        Assert.Equal(9, active);
        Assert.Equal(8, submitted);
        Assert.Equal((byte)0x2D, Assert.Single(requests));

        // Translate only the two world-coordinate words back from the test
        // camera. Compare all 32 bytes, including prior-owner fractions and VY.
        var released = pool.VacantRecord(0).ToArray();
        BinaryPrimitives.WriteUInt16LittleEndian(released.AsSpan(5), (ushort)(Word(released, 5) + camera.X.Floor()));
        BinaryPrimitives.WriteUInt16LittleEndian(released.AsSpan(8), (ushort)(Word(released, 8) + camera.Y.Floor()));
        Assert.Equal(ram.AsSpan(0x1928, 32).ToArray(), released);
    }

    [Theory]
    [InlineData(true, 10)]
    [InlineData(false, 1)]
    public void PenguinVictoryCrystalMissingAtlasPreservesSoundAndLegacyTiming(bool strict, int cue)
    {
        var (player, visit, requests) = PrepareVictoryCrystal();
        Get<Dictionary<string, int>>("spriteSheetsByName").Remove(X1CapsulePresentation.CrystalKey);
        if (!strict)
            player.CapturePhysics(PlayerPhysicsProfile.MegaManX);
        for (int tick = 1; tick <= 11; ++tick)
        {
            visit();
            Assert.Equal(tick < cue ? 0 : 1, player.LegacyCelebrations);
            Assert.Equal(strict && tick >= cue ? 1 : 0, requests.Count);
        }
        Assert.Empty(engine.Entities.OfType<X1CapsuleCrystalEffect>());
    }

    [Fact]
    public void PenguinVictoryCrystalSendsOneCueEvenWithNoFreeSlot()
    {
        var (player, visit, requests) = PrepareVictoryCrystal();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        for (int i = 0; i < 31; ++i)
            Assert.True(pool.TryAllocate(9000 + i, out _));
        for (int tick = 1; tick <= 11; ++tick)
        {
            visit();
            Assert.Equal(tick < 10 ? 0 : 1, requests.Count);
        }
        Assert.Equal(1, player.LegacyCelebrations);
        Assert.Empty(engine.Entities.OfType<X1CapsuleCrystalEffect>());
    }
}
