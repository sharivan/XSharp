using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Tools.Enemies;
using Xunit;
using Texture = XSharp.Tests.LevelReaderTests.MemoryTexture;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2HelmetTeleportTests
{
    [Fact]
    public void X2HelmetTeleportUsesTheTerminalCutAndRaisesOneTileInBothDirections()
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        stage.LoadX2(3, 1);
        var game = stage.Game;
        var source = game.GetSpriteSheetByName("X");
        var fullyEquipped = ArmorLoadout.FromParts(
            ArmorParts.Helmet | ArmorParts.Arms | ArmorParts.Legs | ArmorParts.Body, OriginalGame.X2);
        var helmet = ArmorLoadout.FromParts(ArmorParts.Helmet, OriginalGame.X2);
        var terminal = source.GetFrameSequence("SpawnEnd")[7];
        foreach (var equipment in new[] { helmet, fullyEquipped })
        {
            Assert.True(game.TryGetPlayerArmorLayers(terminal, equipment, out var idle));
            Assert.False(game.TryGetX2HelmetTeleportLayers(source, equipment, 0x3E, out _));
            Assert.False(game.TryGetX2HelmetTeleportLayers(source, equipment, 0x43, out _));
            foreach (byte image in new byte[] { 0x42, 0x41, 0x40, 0x3F, 0x40, 0x41, 0x42 })
            {
                Assert.True(game.TryGetX2HelmetTeleportLayers(source, equipment, image, out var frame));
                Assert.Same(idle.Arms, frame.Arms);
                Assert.Same(idle.Legs, frame.Legs);
                Assert.Same(idle.Body, frame.Body);
                if (image == 0x3F)
                {
                    Assert.Same(idle.Base, frame.Base);
                    continue;
                }

                Assert.Equal(idle.Base.SourceBox, frame.Base.SourceBox);
                var before = Assert.IsType<Texture>(idle.Base.Texture);
                var after = Assert.IsType<Texture>(frame.Base.Texture);
                Assert.Equal((30, 33), (before.Width, before.Height));
                Assert.NotSame(before, after);
                for (int y = 0; y < before.Height; ++y)
                    for (int x = 0; x < before.Width; ++x)
                    {
                        int sourceY = x is >= 1 and <= 8 && y is >= 9 and <= 16 ? y + 1 : y;
                        Assert.Equal(before.Bytes[sourceY * before.Pitch + x], after.Bytes[y * after.Pitch + x]);
                    }
            }
        }

        foreach (var equipment in new[] { ArmorLoadout.Empty, helmet with { Arms = new(OriginalGame.X1) },
            helmet with { Helmet = new(OriginalGame.X3) } })
            Assert.False(game.TryGetX2HelmetTeleportLayers(source, equipment, 0x42, out _));
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the reviewed X2 source.";
        }
    }

    [SourceFact]
    public void X2HelmetTeleportAndBareTeleportUseDifferentComponentLists()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("x2", rom.Profile.Game);
        (byte Tile, byte Flags, sbyte X, sbyte Y)[] Parts(byte group, byte image)
        {
            var data = Cx4SpriteWork.ComponentData(rom.Data.Span, group, image);
            var result = new (byte Tile, byte Flags, sbyte X, sbyte Y)[data[0]];
            for (int i = 0; i < result.Length; ++i)
            {
                int p = 1 + i * 4;
                result[i] = (data[p + 3], data[p], (sbyte)data[p + 1], (sbyte)data[p + 2]);
            }
            Array.Sort(result);
            return result;
        }

        var end = Parts(0x18, 0x3E);
        Assert.Equal(8, end.Length);
        Assert.Contains(((byte)0x12, (byte)0, (sbyte)5, (sbyte)-7), end);
        int[] bare = [7, 14, 14, 21, 27];
        for (byte image = 0x3E; image <= 0x42; ++image)
        {
            Assert.Equal(bare[image - 0x3E], Parts(0, image).Length);
            var expected = end.ToArray();
            if (image >= 0x40)
                expected[Array.FindIndex(expected, p => p.Tile == 0x12)].Y--;
            Assert.Equal(expected, Parts(0x18, image));
            foreach (byte group in new byte[] { 0x5D, 0x5E, 0x5F })
                Assert.Equal(Parts(group, 0x3E), Parts(group, image));
        }
    }
}
