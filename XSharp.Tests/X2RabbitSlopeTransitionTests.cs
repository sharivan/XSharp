using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    public static TheoryData<bool, bool, bool, bool> RabbitRamps
    {
        get
        {
            TheoryData<bool, bool, bool, bool> data = new();
            foreach (bool shallow in new[] { false, true })
                foreach (bool ascending in new[] { false, true })
                    foreach (bool movingRight in new[] { false, true })
                        foreach (bool dash in new[] { false, true })
                            data.Add(shallow, ascending, movingRight, dash);
            return data;
        }
    }

    // Synthetic X2 terrain exercised by the singleton probe in test_x2_rabbit_dispatch.py.
    // The low half needs a slope base underneath it when the lookahead crosses a row.
    [Theory, MemberData(nameof(RabbitRamps))]
    public void X2RabbitTracksCenterHeightAndKeepsBothFractionsAcrossRampSeams(
        bool shallow, bool ascending, bool movingRight, bool dash)
    {
        int[] slopes = shallow ? (ascending ? [5, 6, 7, 8] : [12, 11, 10, 9]) :
            (ascending ? [1, 2] : [4, 3]);
        const int left = 160;
        int right = left + slopes.Length * 16;
        var layout = engine.World.ForegroundLayout;
        for (int x = 16; x < 384; x += 16)
        {
            var support = CollisionData.SOLID;
            if (x >= left && x < right)
            {
                int index = (x - left) / 16;
                layout.AddMap((x, 320), (CollisionData)slopes[index]);
                if ((index < slopes.Length / 2) == ascending)
                    support = ascending ? CollisionData.UP_SLOPE_BASE : CollisionData.DOWN_SLOPE_BASE;
            }
            else if ((x >= right) == ascending)
                layout.AddMap((x, 320), CollisionData.SOLID);
            layout.AddMap((x, 336), support);
        }
        var startX = FixedSingle.FromSubpixels(256 * (movingRight ? left - 16 : right + 15) + 24);
        var origin = new Vector(startX, ascending == movingRight ? 308.5 : 292.5);
        var (player, armor) = RabbitArena(marker: false, placement: origin);
        player.Origin = origin.RoundToFloor() + new Vector(0.5, 0.25);
        for (int t = 0; t < 100 && armor.Phase != RabbitRideArmorState.Standing; t++)
            AdvanceRabbit(armor);
        Assert.Same(armor, player.MountedVehicle);
        Assert.Equal(RabbitRideArmorState.Standing, armor.Phase);
        PrepareRabbitFrame(player, armor);
        int speed = (movingRight ? 1 : -1) * (dash ? 0x400 : 0x178);
        int count = dash ? 8 * slopes.Length + 7 : 13 * slopes.Length + 20;
        for (int i = 0; i < count; i++)
        {
            var input = movingRight ? Keys.RIGHT : Keys.LEFT;
            if (dash && i > 0)
                input |= Keys.DASH;
            RabbitFrame(player, armor, input);
            var x = startX + FixedSingle.FromSubpixels(speed * i);
            int u = System.Math.Clamp((int)x.Floor() - left + 1, 0, right - left);
            int rise = u / slopes.Length;
            var expected = new Vector(x, ascending ? 308.5 - rise : 292.5 + rise);
            Assert.True(expected == armor.Origin, $"Visit {i}, expected {expected}, got {armor.Origin} ({armor.Phase}).");
            Assert.True(armor.Landed, $"No floor on visit {i} at {expected} down={armor.WorldCollider.DownMaskFlags} base={armor.WorldCollider.Box.Bottom} center={armor.WorldCollider.Box.Origin} v={armor.Velocity} phase={armor.Phase}.");
            Assert.Equal(expected.RoundToFloor() + new Vector(0.5, 0.25), player.Origin);
        }
    }
}
