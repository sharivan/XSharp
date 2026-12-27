using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // Age here is the station-supplied selector age before the pilot tick.
    [Theory]
    [InlineData((int)RidePose.Walk, 12, 6, false)]
    [InlineData((int)RidePose.Drill, 0, 25, true)]
    [InlineData((int)RidePose.DrillDash, 0, 25, true)]
    [InlineData((int)RidePose.DashShot, 4, 44, false)]
    [InlineData((int)RidePose.Dash, 15, 46, true)]
    [InlineData((int)RidePose.DashEnd, 0, 46, true)]
    public void X3RideArmorPilotAlignsShouldersIndependentlyOfTheHelmet(
        int selector, int age, int image, bool shifted)
    {
        using var chassis = new PilotSheet();
        using var art = new PilotSheet();
        var armor = PrepareRideArmorPilot(chassis, art);
        var select = typeof(ChimeraRideArmor).GetMethod("SelectPilotPose", PilotFlags)!;
        var chip = new ArmorPartEquipment(OriginalGame.X3, true);
        int frames = art.FrameCount;
        foreach (var direction in new[] { Direction.RIGHT, Direction.LEFT })
        foreach (bool x3Arms in new[] { false, true })
        foreach (bool x3Body in new[] { false, true })
        {
            armor.Direction = direction;
            Assert.True(armor.DeployAtStation(armor.Rider, RideArmorModels.Kangaroo, armor.Origin));
            engine.EquipArmor(new ArmorLoadout
            {
                Helmet = chip, Legs = chip,
                Arms = x3Arms ? chip : new(OriginalGame.X2),
                Body = x3Body ? chip : new(OriginalGame.X1)
            });
            select.Invoke(armor, [(RidePose)selector, age]);
            Assert.Equal(image, armor.PilotImage);
            var draws = DrawRideArmor(armor);
            Assert.Equal(4, draws.Length);
            var head = draws[0].Box;
            Assert.Equal(18, head.Width.Floor());
            Assert.Equal(shifted && x3Arms ? 15 : 18, draws[1].Box.Width.Floor());
            // Existing right-facing crop before mirroring. The shifted arm
            // starts three columns later and has its pivot one pixel right.
            Assert.Equal(head.LeftTop + new Vector(shifted && x3Arms ? 2 : 0, 0), draws[1].Box.LeftTop);
            Assert.Equal(head.LeftTop + new Vector(shifted && x3Body ? -1 : 0, 0), draws[2].Box.LeftTop);
            Assert.All(draws.Take(3), draw => Assert.Equal(direction == Direction.LEFT, draw.Transform.M11 < 0));
            Assert.Equal(frames, art.FrameCount);
        }
    }

    [ContactSourceFact]
    public void X3PilotNarrowArmsAndChestRetainTheirTilesAtTwoRelativePositions()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        var heads = SpriteExtractor.Frames(rom, 0x6A).Frames;
        SpritePart Head(int image) => heads[image].Parts.Single(p => p.Size == 16);
        foreach (int sheet in new[] { 0x6C, 0x6D })
        {
            var frames = SpriteExtractor.Frames(rom, sheet).Frames;
            foreach (int image in new[] { 6, 7, 11, 25, 38, 41, 44, 46 })
            {
                int offset = image is 25 or 46 ? 1 : 0;
                var parts = frames[image].Parts;
                Assert.Equal(frames[6].Parts.Count, parts.Count);
                for (int j = 0; j < parts.Count; j++)
                {
                    var reference = frames[6].Parts[j];
                    Assert.Equal(reference with
                    {
                        X = reference.X + Head(image).X - Head(6).X + offset,
                        Y = reference.Y + Head(image).Y - Head(6).Y
                    }, parts[j]);
                }
            }
        }
    }
}
