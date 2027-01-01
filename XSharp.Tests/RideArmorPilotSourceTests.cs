using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class RideArmorPilotSourceTests
{
    private sealed class PilotSourceAttribute : FactAttribute
    {
        public PilotSourceAttribute(string game)
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_" + game)))
                Skip = $"Set XSHARP_TEST_ROM_{game} to the supplied {game} image.";
        }
    }

    [PilotSource("X1")]
    public void X1PilotFollowsAllTwentyThreeRiderImagesIncludingBoardingAndPunches()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Check(rom, OriginalGame.X1, 23, 23);
    }

    [PilotSource("X3")]
    public void X3PilotUsesEachNativeHeadPivotAndTheSameScriptsAsAllFourModels()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        foreach (int group in new[] { 0x1E, 0x22, 0x3B, 0x3C, 0x6A, 0x6B, 0x6C, 0x6D })
            Assert.Equal(0x3FD589, rom.Number(0x3F8000 + 3 * group, 3));
        Check(rom, OriginalGame.X3, 47, 47);
    }

    [PilotSource("X2")]
    public void X2PilotUsesItsOwnHeadPivotsAndStopsAtTheFirstVehicleEffect()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Check(rom, OriginalGame.X2, 56, 36);
    }

    private static void Check(RomImage rom, OriginalGame game, int count, int poses)
    {
        var (_, frames) = SpriteExtractor.Frames(rom, 0x6A);
        Assert.Equal(count, frames.Count);
        foreach (var frame in frames)
        {
            Assert.Equal(frame.Index < poses, RideArmorPilotPose.TryGet(game, frame.Index, out var pose));
            if (frame.Index >= poses)
                continue;
            var pieces = frame.Parts;
            bool Has(int tile) => pieces.Any(p => p.Tile == tile);
            bool punching = Has(2);
            var expected = punching
                ? Has(18) ? PilotCell.Windup : game == OriginalGame.X3 ? PilotCell.StrikeX3 : PilotCell.StrikeX2
                : Has(21) ? PilotCell.Wide : Has(5) ? PilotCell.Middle : PilotCell.Narrow;
            Assert.Equal(expected, pose.Cell);
            // Two strike images split the central 16x16 piece into 8x8 pieces.
            var head = pieces.SingleOrDefault(p => p.Size == 16) ?? pieces.Single(p => p.Tile == 0);
            int x = head.X + 8;
            int y = pieces.Min(p => p.Y) + (punching ? 6 : 0);
            Assert.Equal(new Vector(112 + x, 80 + y), pose.Pivot((112, 80), Direction.LEFT));
            Assert.Equal(new Vector(112 - x, 80 + y), pose.Pivot((112, 80), Direction.RIGHT));
        }
        Assert.False(RideArmorPilotPose.TryGet(game, -1, out _));
        Assert.False(RideArmorPilotPose.TryGet(game, count, out _));
    }

    [Fact]
    public void EveryVehicleSelectorUsesAnAvailablePilotPose()
    {
        using var data = GetType().Assembly.GetManifestResourceStream("Objects/X3/RideArmor.bin");
        var art = new RideArmorArt(data!);
        var seen = new HashSet<PilotCell>();
        foreach (var selector in Enum.GetValues<RidePose>())
        for (int age = 0; age < 128; age++)
        {
            int image = RideArmorArt.Image(art.Scripts, selector, age);
            Assert.True(RideArmorPilotPose.TryGet(OriginalGame.X3, image, out var pose));
            seen.Add(pose.Cell);
        }
        Assert.Equal(5, seen.Count);
        Assert.DoesNotContain(PilotCell.StrikeX2, seen);
        for (int image = 0; image < 36; image++)
        {
            Assert.True(RideArmorPilotPose.TryGet(OriginalGame.X2, image, out var pose));
            Assert.NotEqual(PilotCell.StrikeX3, pose.Cell);
        }
        for (int image = 0; image < 23; image++)
        {
            Assert.True(RideArmorPilotPose.TryGet(OriginalGame.X1, image, out var pose));
            Assert.NotEqual(PilotCell.StrikeX3, pose.Cell);
        }
        Assert.False(RideArmorPilotPose.TryGet(OriginalGame.X1, 23, out _));
        Assert.False(RideArmorPilotPose.TryGet(OriginalGame.X2, 36, out _));
        Assert.False(RideArmorPilotPose.TryGet(OriginalGame.X3, 47, out _));
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X1PilotAtlasSilhouettesMatchTheOriginalRiderInBothDirections()
    {
        string root = NativeLevelAnimationTests.Root;
        string rider = Path.Combine(root, "XSharp.Objects.X1", "Assets", "Objects", "RideArmorRider");
        var frames = System.Text.Json.JsonSerializer.Deserialize<XSharp.Objects.Common.OriginalObjectArt>(
            File.ReadAllBytes(rider + ".json"))!.Frames;
        using var png = File.OpenRead(rider + ".png");
        using var sheet = File.OpenRead(Path.Combine(root, "XSharp", "Assets", "Sprites", "X", "X.png"));
        byte[] native = RgbSheetReader.ReadRgba(png, 192, 72);
        byte[] atlas = RgbSheetReader.ReadRgba(sheet, 1420, 3294);
        using var art = new MemorySheet();
        engine.BuildNativePlayerArmorGraphics(art);

        Assert.Equal(23, frames.Length);
        for (int image = 0; image < frames.Length; image++)
        {
            Assert.True(RideArmorPilotPose.TryGet(OriginalGame.X1, image, out var pose));
            Assert.True(engine.TryGetRideArmorPilotLayers(pose.Cell, ArmorLoadout.Empty, out var layers));
            var crop = layers.Base.SourceBox;
            var frame = frames[image];
            foreach (var facing in new[] { Direction.LEFT, Direction.RIGHT })
            {
                var expected = new HashSet<(int, int)>();
                var actual = new HashSet<(int, int)>();
                for (int y = 0; y < frame.Height; y++)
                for (int x = 0; x < frame.Width; x++)
                {
                    if (native[4 * ((frame.Top + y) * 192 + frame.Left + x) + 3] == 0) continue;
                    int dx = x - frame.OriginX;
                    expected.Add((facing == Direction.LEFT ? dx : -1 - dx, y - frame.OriginY));
                }
                var pivot = pose.Pivot(Vector.NULL_VECTOR, facing);
                for (int y = crop.Top.Floor(); y < crop.Bottom.Floor(); y++)
                for (int x = crop.Left.Floor(); x < crop.Right.Floor(); x++)
                {
                    if (atlas[4 * (y * 1420 + x) + 3] == 0) continue;
                    int dx = x - crop.Origin.X.Floor();
                    actual.Add((pivot.X.Floor() + (facing == Direction.RIGHT ? dx : -1 - dx),
                        pivot.Y.Floor() + y - crop.Origin.Y.Floor()));
                }
                Assert.True(expected.SetEquals(actual), $"Image {image} facing {facing}");
            }
        }
    }

    [Fact]
    public void RideArmorPilotSupportsAllMixedArmorCombinationsWithoutRebuildingTheAtlas()
    {
        using var art = new MemorySheet();
        engine.BuildNativePlayerArmorGraphics(art);
        int count = art.FrameCount;
        ArmorPartEquipment? Part(int selection) => selection == 0 ? null : new((OriginalGame)(selection - 1));
        foreach (var cell in Enum.GetValues<PilotCell>())
        for (int mask = 0; mask < 256; mask++)
        {
            var equipment = new ArmorLoadout
            {
                Helmet = Part(mask & 3), Arms = Part(mask >> 2 & 3),
                Legs = Part(mask >> 4 & 3), Body = Part(mask >> 6 & 3)
            };
            Assert.True(engine.TryGetRideArmorPilotLayers(cell, equipment, out var layers));
            Assert.Null(layers.Legs);
            Assert.Equal(equipment.Arms != null, layers.Arms != null);
            Assert.Equal(equipment.Body != null, layers.Body != null);
            Assert.Equal(305 + (equipment.Helmet == null ? 0 : 369), layers.Base.SourceBox.Top.Floor());
            foreach (var layer in new[] { layers.Arms, layers.Body })
            {
                if (layer == null) continue;
                Assert.Equal(layers.Base.SourceBox.Mins, layer.SourceBox.Mins);
                Assert.Equal(layers.Base.SourceBox.Maxs, layer.SourceBox.Maxs);
            }
        }
        Assert.Equal(count, art.FrameCount);
    }
}
