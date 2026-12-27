using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(7, 1024, true)]
    [InlineData(7, 880, false)]
    [InlineData(6, 1024, false)]
    public void X1ElevatorBoardingClosesOnlyTheTwoEntranceStrips(int stage, int maps, bool closes)
    {
        var (player, lift) = PrepareKuwangerElevator();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)stage);
        var layout = engine.World.ForegroundLayout;
        for (int index = 0; index < maps; index++)
            layout.AddMap(index >= 0x370 || index is 0xE4 or 0xE8 ? CollisionData.SOLID : CollisionData.NONE);
        var top = Consts.WORLD_OFFSET + (0x500, 0x1120);
        var open = layout.GetMapByID(0x69);
        layout.SetMapLocal(top, open);
        layout.SetMapLocal(top + (32, 0), open);
        player.Origin = (1408, 4447);
        TickKuwangerElevator(lift);
        Assert.Same(open, layout.GetMapFrom(top));

        player.Origin = (1408, 4448);
        TickKuwangerElevator(lift);
        Assert.Same(open, layout.GetMapFrom(top + (32, 0)));
        if (!closes)
        {
            Assert.Same(open, layout.GetMapFrom(top));
            Assert.Null(layout.GetMapFrom(top + (16, 48)));
            return;
        }

        // X1 Rev 1 $84:C870 uses two four-cell vertical strips.
        int[] expected = [0x370, 0x371, 0x372, 0x373, 0x374, 0x375, 0xE4, 0xE8];
        for (int i = 0; i < expected.Length; i++)
        {
            Vector position = top + ((i & 1) * 16, (i >> 1) * 16);
            Assert.Same(layout.GetMapByID(expected[i]), layout.GetMapFrom(position));
            Assert.Equal(CollisionData.SOLID, layout.GetMapFrom(position).CollisionData);
        }

        layout.SetMapLocal(top, open);
        TickKuwangerElevator(lift);
        Assert.Same(open, layout.GetMapFrom(top));
    }
}
