using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    public static IEnumerable<object[]> LadderEquipmentCases()
    {
        foreach (string profile in new[] { "custom", "x1", "x2", "x3" })
            foreach (OriginalGame arms in Enum.GetValues<OriginalGame>())
                foreach (OriginalGame legs in Enum.GetValues<OriginalGame>())
                    foreach (bool up in new[] { false, true })
                        yield return new object[] { profile, arms, legs, up };
    }

    [Theory]
    [MemberData(nameof(LadderEquipmentCases))]
    public void MixedPartsChangeRealLadderMovementAndRemovalImmediatelyRestoresNormalSpeed(
        string profile, OriginalGame arms, OriginalGame legs, bool up)
    {
        PrepareX2Boots(profile);
        engine.EquipArmor(new ArmorLoadout { Arms = new(arms), Legs = new(legs) });
        var player = CapturePlayer();
        player.ApplyConsolePhysics(engine.PlayerPhysics);
        for (int y = 64; y < 288; y += 16)
            engine.World.ForegroundLayout.AddMap((64, y), CollisionData.LADDER);
        player.Origin = (72, 160);
        player.ClearFloorContact();
        player.ClingToLadder();
        Keys keys = up ? Keys.UP : Keys.DOWN;
        // Preload the held direction; profiles can retain a one-update input latency.
        player.PushKeys(keys);
        int multiplier = arms != OriginalGame.X1 && legs != OriginalGame.X1 ? 2 : 1;
        FixedSingle speed = player.Physics.LadderSpeed * (up ? -1 : 1);
        for (int step = 0; step < 4; step++)
        {
            Vector before = player.Origin;
            player.Tick(keys);
            Assert.True(player.OnLadderOnly);
            Assert.Equal(speed * multiplier, player.Velocity.Y);
            Assert.Equal(before + new Vector(0, speed * multiplier), player.Origin);
        }
        engine.EquipArmor(ArmorParts.Arms, null);
        Vector last = player.Origin;
        player.Tick(keys);
        Assert.Equal(speed, player.Velocity.Y);
        Assert.Equal(last + new Vector(0, speed), player.Origin);
    }

    [Theory]
    [InlineData("custom", 1)]
    [InlineData("x1", 1)]
    [InlineData("x2", 2)]
    [InlineData("x3", 2)]
    public void LegacyMaskResolvesNativeFamilyWithoutChangingUntypedCustomPhysics(string profile, int multiplier)
    {
        PrepareX2Boots(profile);
        engine.GameManager.Context.Armor = ArmorParts.Arms | ArmorParts.Legs;
        Assert.Equal(FixedSingle.FromSubpixels(376 * multiplier),
            engine.GetArmoredLadderSpeed(FixedSingle.FromSubpixels(376)));
    }

    [Fact]
    public void X3ChipsDoNotStackTheCombinedLadderBonus()
    {
        var enhanced = new ArmorLoadout { Arms = new(OriginalGame.X3, true), Legs = new(OriginalGame.X3, true) };
        Assert.Equal(FixedSingle.FromSubpixels(752), ArmorProfile.X3.LadderSpeed(enhanced, FixedSingle.FromSubpixels(376)));
        Assert.Equal(FixedSingle.FromSubpixels(376), ArmorProfile.X3.LadderSpeed(enhanced with
        {
            Legs = null
        }, FixedSingle.FromSubpixels(376)));
    }
}
