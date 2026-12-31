using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Gameplay.X2;
using XSharp.Graphics.Snes;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Neo = XSharp.Bosses.X2.X2NeoSigmaControl.Phase;
using Zero = XSharp.Bosses.X2.X2FinalZeroControl.Phase;

namespace XSharp.Tests;

public sealed partial class X2SigmaShaftTests
{
    [Fact]
    public void NeutralCrossingKeepsTheResumeTimerThroughZeroAndShadesOnlyTheProjections()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var game = stage.Game;
        stage.LoadX2(5, 0, variant: StageVariant.X2Final);
        ((CampaignContext)game.GameManager.Context).ZeroParts = X2ZeroParts.All;
        var zero = Assert.Single(game.Entities.OfType<X2FinalZero>());
        var sigma = Assert.Single(game.Entities.OfType<X2NeoSigma>());
        var player = game.Player;
        for (int i = 0; i < 370; i++) stage.Tick();
        // Match the controlled upper room before allowing any Right input.
        player.Origin = (3592, 447);
        game.Camera.LeftTop = (3584, 272);
        for (int i = 0; i < 450; i++) stage.Tick();
        X2BossRoom.SetRoom(new Box(3584, 272, 256, 224));
        for (int i = 0; i < 90; i++) stage.Tick();
        for (int i = 0; i < 5000 && zero.Control.State != Zero.Done; i++)
        {
            SkipDialogue(game);
            stage.Tick(i < 42 ? Keys.RIGHT : Keys.NONE);
        }
        Assert.Equal(Zero.Done, zero.Control.State);
        Assert.Equal(10, player.WalkingResumeUpdatesRemaining);
        Assert.Equal(929976, player.Origin.X.RawValue >> 8);
        var color = (SnesWindowColorFrame)typeof(BaseEngine).GetField("snesColor",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(game)!;
        var trajectory = new byte[985 * 16];
        var visible = new HashSet<int>();
        int[] arrivals = [816, 835, 852, 868, 883, 897, 911, 924, 936, 948, 959, 970];
        int[] fixedColor = [16, 16, 16];
        for (int d = 0; d <= 984; d++)
        {
            if (d > 0)
            {
                SkipDialogue(game);
                stage.Tick(d <= 52 ? Keys.RIGHT : Keys.NONE);
            }
            // One record per dispatch. The 31 worker displays have no new controller visit.
            var record = trajectory.AsSpan(d * 16);
            BinaryPrimitives.WriteInt32LittleEndian(record, player.Origin.X.RawValue >> 8);
            BinaryPrimitives.WriteInt32LittleEndian(record[4..], player.Origin.Y.RawValue >> 8);
            BinaryPrimitives.WriteInt32LittleEndian(record[8..], game.Camera.LeftTop.X.Floor());
            BinaryPrimitives.WriteInt32LittleEndian(record[12..], game.Camera.LeftTop.Y.Floor());
            if (d is 1 or 2)
            {
                Assert.Equal(9, player.WalkingResumeUpdatesRemaining);
                Assert.Equal(d == 1 ? 0 : 376, player.Velocity.X.RawValue >> 8);
            }
            if (d is 352 or 365 or 378 or 391 or 404 or 552 or 605)
                CheckLayerOrigins(game, game.Camera.LeftTop.Y.Floor());
            if (d == 317) Assert.Equal(Neo.Darken, sigma.Control.State);
            if (d == 605) Assert.True(player.Landed);
            if (d < 795) continue;

            Assert.Same(sigma, game.Boss);
            bool projecting = d is >= 796 and < 981;
            Assert.Equal(projecting, sigma.Control.State is Neo.Project or Neo.Converge);
            Assert.Equal(projecting, game.ConfigureX2WorldColor());
            if (!projecting) continue;
            int arrival = Array.IndexOf(arrivals, d);
            if (arrival >= 0) fixedColor[2 - arrival % 3] -= 4;
            Assert.Equal((0x13, 0, 0x90, fixedColor[0], fixedColor[1], fixedColor[2]),
                ((int)color.MainScreen, (int)color.MathSelect, (int)color.MathEnable,
                 (int)color.Red, (int)color.Green, (int)color.Blue));
            foreach (var shot in game.Entities.OfType<X2NeoSigmaShot>())
            {
                if (!shot.Alive || !shot.Visible || shot.MarkedToRemove) continue;
                Assert.Equal(12, shot.Mode);
                Assert.Equal((byte)4, shot.OriginalObjectPalette);
                visible.Add(shot.Ordinal);
            }
            // The platforms, X and the HUD keep their original colors.
            foreach (var layer in Enum.GetValues<SnesColorLayer>())
            {
                const int source = unchecked((int)0xFFD6C6D6);
                int[] pixels = [source, 0, unchecked((int)0xFF000000)];
                int Shade(int level, int index)
                {
                    int value = level - fixedColor[index];
                    return value << 3 | value >> 2;
                }
                int dark = unchecked((int)0xFF000000) | Shade(26, 0) << 16 | Shade(24, 1) << 8 | Shade(26, 2);
                color.Apply(pixels, 3, 1, layer);
                int[] expected = layer switch
                {
                    SnesColorLayer.Bg3 or SnesColorLayer.Bg4 => [0, 0, 0],
                    SnesColorLayer.ObjectHigh => [dark, 0, unchecked((int)0xFF000000)],
                    _ => [source, 0, unchecked((int)0xFF000000)]
                };
                Assert.Equal(expected, pixels);
            }
        }
        Assert.Equal(Enumerable.Range(0, 26), visible.Order());
        Assert.Equal("40cbca6c7d8ff33c71a2261e6de4f9605c479d179acf3f371c0755d6ef69f45d",
            Convert.ToHexStringLower(SHA256.HashData(trajectory)));
    }

    private sealed class ShaftVideoFactAttribute : FactAttribute
    {
        public ShaftVideoFactAttribute()
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_SHAFT_VIDEO")))
                Skip = "Provide the paired B275 captures and display index.";
        }
    }

    [ShaftVideoFact]
    public void OriginalVideoMemoriesAndLastNmiProduceEachShaftDisplay()
    {
        string root = Environment.GetEnvironmentVariable("XSHARP_TEST_X2_SHAFT_VIDEO")!;
        byte[] index = File.ReadAllBytes(Path.Combine(root, "index.bin"));
        Assert.Equal(1016 * 32, index.Length);
        Assert.Equal("2fad8ceca25f79aa9256fc3273f3fcfc3b76d6890443e4e545312c5ef5440785",
            Convert.ToHexStringLower(SHA256.HashData(index)));
        string folder = Path.Combine(root, "normal");
        using var tiles = File.OpenRead(Path.Combine(folder, "VRAM.bin"));
        using var colors = File.OpenRead(Path.Combine(folder, "CGRAM.bin"));
        using var sprites = File.OpenRead(Path.Combine(folder, "OAM.bin"));
        var vram = new byte[65536];
        var cgram = new byte[512];
        var oam = new byte[544];
        var pixels = new uint[256 * 224];
        var rgb = new byte[pixels.Length * 3];
        var display = new X2Mode1Display();
        // The callback frame precedes the displayed frame. Some worker
        // passes write only TM, leaving scroll and fixed color latched.
        var writes = File.ReadLines(Path.Combine(folder, "ports.csv"))
            .Select(line => line.Split(','))
            .Where(r => int.Parse(r[0]) >= 3748)
            .Select(r => (Frame: int.Parse(r[0]), Port: int.Parse(r[3]) & 65535, Data: byte.Parse(r[4])))
            .Where(w => w.Port is >= 0x210D and <= 0x2110 or 0x212C or 0x2131 or 0x2132)
            .ToLookup(w => w.Frame);
        ushort x = 0, y = 0, bx = 0, by = 0;
        (byte Red, byte Green, byte Blue) shadow = default;
        int held = 0, subtracted = 0;
        for (int i = 0; i < 1016; i++)
        {
            int fc = 3748 + i;
            byte[] values = writes[fc].Select(w => w.Data).ToArray();
            Assert.Equal(0x13, values[^1]);
            if (values.Length == 1) held++;
            else
            {
                Assert.Equal(new[] { 0x210D, 0x210D, 0x210E, 0x210E, 0x210F, 0x210F, 0x2110, 0x2110,
                    0x2131, 0x2132, 0x2132, 0x2132, 0x212C }, writes[fc].Select(w => w.Port));
                x = BinaryPrimitives.ReadUInt16LittleEndian(values);
                y = BinaryPrimitives.ReadUInt16LittleEndian(values.AsSpan(2));
                bx = BinaryPrimitives.ReadUInt16LittleEndian(values.AsSpan(4));
                by = BinaryPrimitives.ReadUInt16LittleEndian(values.AsSpan(6));
                Assert.Equal(i < 828 ? 0 : i < 1013 ? 0x90 : 0x10, values[8]);
                shadow = ((byte)(values[9] & 31), (byte)(values[10] & 31), (byte)(values[11] & 31));
                Assert.Equal(new byte[] { (byte)(32 + shadow.Red), (byte)(64 + shadow.Green), (byte)(128 + shadow.Blue) },
                    values[9..12]);
                if (values[8] != 0x90) Assert.Equal(default, shadow);
            }
            if (shadow != default) subtracted++;
            tiles.ReadExactly(vram);
            colors.ReadExactly(cgram);
            sprites.ReadExactly(oam);
            display.Draw(pixels, vram, cgram, oam, x, y, bx, by, 15, showBg3: false,
                objectSubtraction: shadow);
            for (int j = 0; j < pixels.Length; j++)
            {
                rgb[j * 3] = (byte)(pixels[j] >> 16);
                rgb[j * 3 + 1] = (byte)(pixels[j] >> 8);
                rgb[j * 3 + 2] = (byte)pixels[j];
            }
            Assert.True(SHA256.HashData(rgb).AsSpan().SequenceEqual(index.AsSpan(i * 32, 32)),
                $"RGB24 mismatch at FC {fc + 1}.");
        }
        Assert.Equal((31, 174), (held, subtracted));
        Assert.Equal((-1, -1, -1), (tiles.ReadByte(), colors.ReadByte(), sprites.ReadByte()));
    }
}
