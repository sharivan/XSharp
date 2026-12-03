using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Players;
using Xunit;
using Geometry = XSharp.Engine.Players.X3CapsuleCollisionControl;

namespace XSharp.Tests;

public sealed class X1CapsuleCollisionTests
{
    [Theory]
    [InlineData(false, false)] [InlineData(true, false)]
    [InlineData(false, true)] [InlineData(true, true)]
    public void BothSolidPassesAndExpandedSideFlagsMatchX1Opcodes(bool open, bool onFloor)
    {
        var player = new Geometry.Rectangle(0, -1, 6, 14);
        foreach (ushort origin in new ushort[] { 0, 1200, 65520 })
        foreach (int dx in new[] { -40, -32, -26, -25, -24, -18, -8, 0, 8, 18, 24, 25, 26, 32, 40 })
        foreach (int dy in new[] { -65, -46, -45, -44, -30, -18, -15, -8, 0, 8, 14, 20, 26, 27, 28, 37, 38, 47, 48, 49, 60, 61 })
        {
            ushort x = unchecked((ushort)(origin + dx)), y = unchecked((ushort)(origin + dy));
            var native = new NativeCapsuleCollisionMachine(origin, origin, default, x, y, player,
                onFloor, body: true, open: open, waiting: true, x1: true);
            native.Run();
            var actual = X1CapsuleCollisionControl.ResolveBody(origin, origin, x, y, player, open, onFloor);
            Assert.Equal((native.Dx, native.Dy, native.Rider, native.Crush),
                (actual.DeltaX, actual.DeltaY, actual.Rider, actual.CrushRequest));
            var sides = ((native.Flags & 1) != 0 ? Direction.RIGHT : Direction.NONE) |
                ((native.Flags & 2) != 0 ? Direction.LEFT : Direction.NONE) |
                ((native.Flags & 4) != 0 ? Direction.DOWN : Direction.NONE) |
                ((native.Flags & 8) != 0 ? Direction.UP : Direction.NONE);
            Assert.Equal(sides, actual.Contact.BlockingSides);
            var wall = (native.Flags & 128) == 0 ? Direction.NONE : (native.Flags & 64) == 0 ? Direction.RIGHT : Direction.LEFT;
            Assert.Equal(wall, actual.Contact.WallJumpSide);
            Assert.False(actual.CrushRequest);
        }
    }

    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(2)] [InlineData(3)]
    public void X1BoundedPushMatchesItsOwnNativeHelper(int rectangle)
    {
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/Armor/x1-capsule-world-source.json")));
        var table = receipt.RootElement.GetProperty("source").EnumerateArray().Single(e => e.GetProperty("address").GetString() == "86D316");
        var bytes = Convert.FromHexString(table.GetProperty("bytes").GetString()!);
        int at = rectangle * 4;
        var solid = new Geometry.Rectangle((sbyte)bytes[at], (sbyte)bytes[at + 1], bytes[at + 2], bytes[at + 3]);
        var player = new Geometry.Rectangle(0, -1, 6, 14);
        foreach (int dx in new[] { -32, -25, -18, -8, 0, 8, 18, 25, 32 })
        foreach (int dy in new[] { -46, -30, -15, -8, 0, 14, 27, 38, 48, 60 })
        {
            ushort x = unchecked((ushort)(1200 + dx)), y = unchecked((ushort)(1200 + dy));
            var native = new NativeCapsuleCollisionMachine(1200, 1200, solid, x, y, player, onFloor: true, x1: true);
            native.Run();
            var actual = Geometry.Resolve(Geometry.Intersect(1200, 1200, solid, x, y, player), playerWasOnFloor: true);
            Assert.Equal((native.Dx, native.Dy, native.Flags, native.Rider, native.Crush),
                (actual.DeltaX, actual.DeltaY, actual.PlayerFlags, actual.Rider, actual.CrushRequest));
        }
    }
}
