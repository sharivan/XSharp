using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Players;
using Xunit;
using Control = XSharp.Engine.Players.X3CapsuleCollisionControl;

namespace XSharp.Tests;

public sealed class X3CapsuleCollisionTests
{
    private static readonly Dictionary<int, byte> Code = LoadSource();
    private static Dictionary<int, byte> LoadSource()
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Armor/x3-capsule-world-source.json")));
        var result = new Dictionary<int, byte>();
        foreach (var span in doc.RootElement.GetProperty("source").EnumerateArray())
        {
            int address = Convert.ToInt32(span.GetProperty("address").GetString(), 16) & 0x7FFFFF;
            foreach (byte value in Convert.FromHexString(span.GetProperty("bytes").GetString()!)) result[address++] = value;
        }
        return result;
    }
    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(2)] [InlineData(3)]
    public void BoundedDisplacementMatchesOriginalContactAndResolutionOpcodes(int rectangle)
    {
        int source = 0x86CC96 + rectangle * 4;
        byte Byte(int address)
        {
            int key = address & 0x7FFFFF;
            Assert.True(Code.ContainsKey(key), $"Missing original collision byte {key:X6}.");
            return Code[key];
        }
        var box = new Control.Rectangle((sbyte)Byte(source), (sbyte)Byte(source + 1), Byte(source + 2), Byte(source + 3));
        var player = new Control.Rectangle(0, -1, 6, 14);
        foreach (ushort origin in new ushort[] { 0, 1200, 65520 })
        foreach (int dx in new[] { -40, -32, -26, -25, -24, -18, -8, 0, 8, 18, 24, 25, 26, 32, 40 })
        foreach (int dy in new[] { -65, -46, -45, -44, -30, -18, -15, -8, 0, 8, 14, 20, 26, 27, 28, 37, 38, 47, 48, 49, 60, 61 })
        {
            ushort x = unchecked((ushort)(origin + dx)), y = unchecked((ushort)(origin + dy));
            var native = new NativeCapsuleCollisionMachine(origin, origin, box, x, y, player, onFloor: true);
            native.Run();
            var contact = Control.Intersect(origin, origin, box, x, y, player);
            var actual = Control.Resolve(contact, playerWasOnFloor: true);
            Assert.Equal((native.Dx, native.Dy, native.Flags, native.Rider, native.Crush),
                (actual.DeltaX, actual.DeltaY, actual.PlayerFlags, actual.Rider, actual.CrushRequest));
        }
    }

    [Fact]
    public void SuppressionAndZeroDepthEdgesDoNotInventDisplacementOrCrushing()
    {
        Assert.Equal(default, Control.Resolve(default));
        var edge = new Control.Contact(true, -1, -1, 1, 1);
        Assert.Equal(new Control.Resolution(0, 0, 4, true, false), Control.Resolve(edge));
        var underside = new Control.Contact(true, 8, 3, 8, 3);
        Assert.False(Control.Resolve(underside, true, true).CrushRequest);
        Assert.False(Control.Resolve(underside, false).CrushRequest);
        Assert.True(Control.Resolve(underside, true).CrushRequest);
    }

    [Theory]
    [InlineData(false, false)] [InlineData(true, false)]
    [InlineData(false, true)] [InlineData(true, true)]
    public void UndersideCrushRequiresPreviousFloorAndActorPermission(bool onFloor, bool suppressCrush)
    {
        var actor = new Control.Rectangle(0, 14, 18, 32);
        var player = new Control.Rectangle(0, -1, 6, 14);
        var native = new NativeCapsuleCollisionMachine(1200, 1200, actor, 1200, 1258, player, onFloor, suppressCrush);
        native.Run();
        var actual = Control.Resolve(Control.Intersect(1200, 1200, actor, 1200, 1258, player), onFloor, suppressCrush);
        Assert.Equal((native.Dx, native.Dy, native.Flags, native.Rider, native.Crush),
            (actual.DeltaX, actual.DeltaY, actual.PlayerFlags, actual.Rider, actual.CrushRequest));
        Assert.Equal(onFloor && !suppressCrush, actual.CrushRequest);
    }

    [Theory]
    [InlineData(false, false, false)] [InlineData(false, false, true)]
    [InlineData(false, true, false)] [InlineData(false, true, true)]
    [InlineData(true, false, false)] [InlineData(true, false, true)]
    [InlineData(true, true, false)] [InlineData(true, true, true)]
    public void WholeBodyDispatchMatchesOriginalPushOrderSideFlagsAndCrushSuppression(bool open, bool waiting, bool onFloor)
    {
        var player = new Control.Rectangle(0, -1, 6, 14);
        foreach (ushort origin in new ushort[] { 0, 1200, 65520 })
        foreach (int dx in new[] { -40, -32, -26, -25, -24, -18, -8, 0, 8, 18, 24, 25, 26, 32, 40 })
        foreach (int dy in new[] { -65, -46, -45, -44, -30, -18, -15, -8, 0, 8, 14, 20, 26, 27, 28, 37, 38, 47, 48, 49, 60, 61 })
        {
            ushort x = unchecked((ushort)(origin + dx)), y = unchecked((ushort)(origin + dy));
            var native = new NativeCapsuleCollisionMachine(origin, origin, default, x, y, player, onFloor,
                body: true, open: open, waiting: waiting);
            native.Run();
            var actual = Control.ResolveBody(origin, origin, x, y, player, open, waiting, onFloor);
            Assert.Equal((native.Dx, native.Dy, native.Rider, native.Crush),
                (actual.DeltaX, actual.DeltaY, actual.Rider, actual.CrushRequest));
            Assert.Equal((native.Flags & 1) != 0, actual.Contact.BlockingSides.HasFlag(Direction.RIGHT));
            Assert.Equal((native.Flags & 2) != 0, actual.Contact.BlockingSides.HasFlag(Direction.LEFT));
            Assert.Equal((native.Flags & 4) != 0, actual.Contact.BlockingSides.HasFlag(Direction.DOWN));
            Assert.Equal((native.Flags & 8) != 0, actual.Contact.BlockingSides.HasFlag(Direction.UP));
            var wall = (native.Flags & 128) == 0 ? Direction.NONE : (native.Flags & 64) == 0 ? Direction.RIGHT : Direction.LEFT;
            Assert.Equal(wall, actual.Contact.WallJumpSide);
            Assert.False(actual.CrushRequest); //13:C0BC sets80 before any helper.
        }
    }
}
