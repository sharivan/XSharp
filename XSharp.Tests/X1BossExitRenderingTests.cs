using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe BeginX1BossExit(GZipStream source, byte[] ram)
    {
        engine.PlayerProfile = PlayerProfile.X1Strict;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)8);
        var player = X1VictoryPlayer();
        for (int i = 0; i <= 2675; i++)
            source.ReadExactly(ram);

        // Translate once and restore the preceding grounded wait. The
        // victory controller receives no further state from the capture.
        int Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address));
        var camera = engine.Camera;
        camera.SetOrigin(new Vector(camera.Center.X, camera.Width / 2 + player.Origin.Y.Floor()
            - (Word(0xBB0) - Word(0x1E50))), false);
        player.Origin = (camera.Center.X + FixedSingle.FromSubpixels(
            (Word(0xBAD) - Word(0x1E4D) - 128) * 256 + ram[0xBAC]), player.Origin.Y);
        player.Velocity = (0, FixedSingle.FromSubpixels(-unchecked((short)Word(0xBC4))));
        player.BeginBossDefeatHold(true);
        player.ForcedState = PlayerState.STAND;
        player.InputLocked = true;
        player.RestoreX1StandPresentation(ram.AsSpan(0xBA8, 0x90));
        player.Tick(Keys.NONE, true);
        player.ForcedState = PlayerState.NONE;
        DefeatBoss(player);
        return player;
    }

    [Fact]
    public void X1BossExitDrawsTheSubmittedCellUntilTheViewportExit()
    {
        using var sheet = X2LadderSheet();
        using var source = new GZipStream(File.OpenRead(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1/penguin-fight.bin.gz")), CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        var player = BeginX1BossExit(source, ram);
        int[] walkIndices = [0, 1, 3, 6, 9, 12, 14, 16, 19, 22];
        for (int i = 2676; i <= 3146; i++)
        {
            source.ReadExactly(ram);
            if (i != 2676)
                player.Tick(Keys.NONE, true);
            int image = ram[0xBBF] & 127;
            var (sequence, index) = image switch
            {
                0 => ("Stand", 0),
                >= 3 and <= 12 => ("Walking", walkIndices[image - 3]),
                0x50 => ("Victory", 0),
                0x3E => ("PreTeleporting", 0),
                >= 0x3F and <= 0x42 => ("PreTeleporting", image - 0x3C),
                0x3D => ("PreTeleporting", 7),
                0x3C => ("Spawn", 0),
                _ => throw new InvalidDataException($"Unexpected exit image {image:X2} at {i}")
            };
            if (sequence == "Walking")
            {
                Assert.Equal(index, player.X1WalkingPresentationIndex);
                Assert.Equal(ram[0xBBB], player.X1WalkingPresentationTicks);
            }
            CheckX2StandingCell(player, sheet, sequence, index);
        }
        player.Tick(Keys.NONE, true);
        Assert.Equal(Player.X1VictoryPhase.Gone, player.VictoryPhase);
        Assert.False(player.Visible);
    }
}
