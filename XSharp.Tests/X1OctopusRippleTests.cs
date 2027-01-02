using System.Security.Cryptography;
using XSharp.Engine.Entities.Logical;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1OctopusRippleTests
{
    [Fact]
    public void SeaAttackerApproachPreservesTheReefColorsAtTheCoralRamp()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX1(1, 0, levelTest: true);
        var game = stage.Game;
        for (int i = 0; i < 400; i++) stage.Tick();
        // Controlled approach through all five type 2/$0F markers. The
        // last one at 2384 used to install the palette for X=3712.
        for (int x = 144; x <= 2655; x += 3)
        {
            game.Player.Origin = (System.Math.Min(2653, x), System.Math.Min(573, 360 + System.Math.Max(0, x - 1220) / 4));
            game.Player.Velocity = (0, 0);
            game.Player.Health = 16;
            stage.Tick();
            Assert.Equal(0, game.Palette);
        }
        Assert.Equal(2525, game.Camera.Left.Floor());
        var rock = game.BackgroundPalette.GetColor(85);
        Assert.Equal(0x7AD6, (rock.R >> 3) | (rock.G >> 3 << 5) | (rock.B >> 3 << 10));
    }

    [Fact]
    public void EveryVisibleOffsetMatchesTheTwoIndirectTables()
    {
        Span<short> rows = stackalloc short[224];
        Span<byte> offsets = stackalloc byte[224];
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Assert.False(X1WaterRipple.CopyOffsets(536, 1, rows));
        for (int visit = 1; visit <= 192; visit++)
        {
            int top = 591 + 4 * System.Math.Clamp(visit - 64, 0, 64);
            Assert.True(X1WaterRipple.CopyOffsets(top, visit, rows));
            for (int i = 0; i < rows.Length; i++)
                offsets[i] = checked((byte)rows[i]);
            hash.AppendData(offsets);
        }
        // test_x1_water_scroll.py. Still, descending and fully submerged.
        Assert.Equal("9F08F35241AC5BD9A6AFF3AD3F00F56DE1B59CB53C94D803887E2B1BB38C70E1",
            Convert.ToHexString(hash.GetHashAndReset()));
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(0, false)]
    [InlineData(1, true)]
    public void OneChannelSurvivesTheSecondPlacement(int checkpoint, bool slots)
    {
        using var stage = new PackagedStage(slots);
        stage.LoadX1(1, (ushort)checkpoint);
        var game = stage.Game;
        for (int i = 0; i < 320; i++) stage.Tick();
        var active = Assert.Single(game.Entities.OfType<X1WaterRipple>(), actor => actor.Alive);
        Assert.Equal(checkpoint == 0 ? 128 : 4128, active.PixelOrigin.X.Floor());
        Assert.InRange(active.Visit, 1, 64);
        if (slots) Assert.InRange(active.NativeSlot, 0, 30);
        int initial = active.Visit;
        if (checkpoint == 0)
        {
            var other = Assert.Single(game.Entities.OfType<X1WaterRipple>(), actor => !actor.Alive);
            Assert.True(other.TryReserveEffectSlot());
            other.Spawn();
        }
        for (int i = 1; i <= 70; i++)
        {
            stage.Tick();
            Assert.Equal((initial + i - 1) % 64 + 1, active.Visit);
        }
        Assert.Same(active, Assert.Single(game.Entities.OfType<X1WaterRipple>(), actor => actor.Alive));
    }
}
