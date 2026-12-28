using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Gameplay.X1;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class WeaponOriginAuditTests
{
    // The fixture is independently checked by tools/parity/test_weapon_origins.py.
    [Theory]
    [InlineData("X1", 34, 34)]
    [InlineData("X2", 73, 73)]
    [InlineData("X3", 100, 36)]
    public void OriginalLaunchAndRetainedSubpixelsForEverySelector(string game, int count, int accepted)
    {
        var rows = JsonSerializer.Deserialize<Dictionary<string, int[]?[]>>(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "weapon-origins.json")))![game];
        Assert.Equal(count, rows.Length);
        Assert.Equal(accepted, rows.Count(row => row != null));
        Vector player = new(217.5, 749.25);
        Vector slot = new(FixedSingle.FromSubpixels(0x9A), FixedSingle.FromSubpixels(0x6B));
        for (int i = 0; i < count; i++)
        foreach (bool right in new[] { false, true })
        {
            var pair = rows[i];
            var expected = pair == null ? default : new Vector(217 + (right ? pair[0] : -pair[0]), 749 + pair[1]);
            byte pose = (byte)(i * 2);
            if (game == "X1")
            {
                Assert.Equal(expected, X1ArmBusterControl.GunOrigin(player, pose, right));
                Assert.Equal(expected, X1ShotgunIceControl.Muzzle(player, i, right));
                Assert.Equal(expected + slot, X1ArmBusterControl.GunOrigin(player, pose, right, slot));
            }
            else if (game == "X2")
            {
                Assert.Equal(expected, X2BusterControl.GunOrigin(player, pose, right));
                Assert.Equal(expected + slot, X2ArmBusterControl.GunOrigin(player, pose, right, slot));
            }
            else
            {
                foreach (int modifier in new[] { 0, 128 })
                {
                    Assert.Equal(pair != null, X3BusterControl.TryGunOrigin(player, (byte)(i | modifier), right, out var actual));
                    Assert.Equal(expected, actual);
                }
            }
        }
    }
}

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void FiringAndMotionCellsKeepTheOriginalPivotThroughAllArmorLayers()
    {
        var frames = JsonSerializer.Deserialize<Dictionary<int, int[]>>(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "weapon-frame-origins.json")))!;
        Assert.Equal(51, frames.Count);
        var sheet = new Sheet();
        Player.AddPlayerSequences(sheet);
        foreach (var (image, values) in frames)
        {
            var cells = Enumerable.Range(0, sheet.FrameCount).Select(sheet.GetFrame)
                .Where(cell => cell.SourceBox.Left == values[0] && cell.SourceBox.Top == values[1]).ToArray();
            Assert.NotEmpty(cells);
            foreach (var cell in cells)
            {
                var box = cell.SourceBox;
                Assert.Equal((image, new Vector(values[2], values[3])), (image, box.Origin - box.LeftTop));
                foreach (var (game, column) in new[] { (OriginalGame.X1, 0), (OriginalGame.X2, 473), (OriginalGame.X3, 947) })
                foreach (var (slot, row) in new[] { (ArmorParts.Helmet, 369), (ArmorParts.Arms, 738),
                    (ArmorParts.Legs, 1107), (ArmorParts.Body, 1476) })
                {
                    Assert.True(ArmorSpriteAtlas.TrySource(box, slot, game, out var part));
                    Assert.Equal(box.Origin + new Vector(column, row), part.Origin);
                }
            }
        }
    }
}
