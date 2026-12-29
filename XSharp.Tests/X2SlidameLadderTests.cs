using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // X2 $08:B337. Start in free fall before either wall has closed.
    // The two inputs split only after the first 26 Up visits.
    [Theory]
    [InlineData(56, 0, 63, 6, 47, 315, 6584, 26,
        "4B22FBB56A96AAF7265E074821D154F5BE831435A649D1B4C48C2310A058B886")]
    [InlineData(56, 0, 63, 6, 47, 315, 6584, 64,
        "F9A88C6C6662D48B71617CC7B68FE9C5614D92EDF6FF7A830FD2F5498A7331C8")]
    [InlineData(55, -40, 15, 6, 53, 364, 1432, 26,
        "B51A23581C52E8CCDF5014DB1FD7C7D6672ED6275DE46606A635D06E6E230F0D")]
    [InlineData(55, -40, 15, 6, 53, 364, 1432, 64,
        "52F05995529DAF774A0856FD78624CAD291956A5C4B9BB427AB6C8A039F9DFBA")]
    [InlineData(40, -40, 31, 241, 253, 385, 872, 26,
        "7F0382B4A41EC2175EC2977C7EE99F6C11F5D80C9BFE25BC81D400BE5CC84047")]
    [InlineData(40, -40, 31, 241, 253, 385, 872, 64,
        "BC49F18BAB16AF14BAD1B250015C09C3AB1997F06AE5AA581E8881E6FCD7AF5D")]
    public void SlidameChecksTheRewrittenCellBeforeAscending(
        int index, int dx, int dy, int walk, int down, int parked, int ladder, int up, string reference)
    {
        var (body, player) = LoadSlidamePlacement(index);
        var marker = body.PixelOrigin;
        engine.Camera.LeftTop = marker - (128, 112);
        FallAtX2Encounter(player, marker + (dx, dy), Direction.LEFT);
        player.Health = 16;
        int top = marker.Y.Floor() + dy + 17;
        var layout = engine.World.ForegroundLayout;
        byte Cell(int y) => (byte)(layout.GetMapAtCell(y >> 4, ladder >> 4)?.CollisionData ?? 0);
        using var visits = new MemoryStream();
        using var output = new BinaryWriter(visits);
        for (int t = 0; t <= parked + up + 2; t++)
        {
            Keys input = t < walk ? Keys.NONE : t < down ? Keys.RIGHT : t < down + 44 ? Keys.DOWN :
                t <= parked ? Keys.NONE : t <= parked + up ? Keys.UP : Keys.JUMP;
            var previous = player.Origin;
            StepSlidamePlayer(body, player, (index == 40 ? 115 : 51) + t, input);
            if (t == parked + 24)
            {
                Assert.Equal(FixedSingle.FromSubpixels(-376), player.Velocity.Y);
                Assert.Equal(0x13, Cell(previous.Y.Floor() - 22));
            }
            if (t >= parked + 25 && t <= parked + up)
            {
                Assert.Equal(0x3B, Cell(previous.Y.Floor() - 22));
                Assert.Equal(previous, player.Origin);
                Assert.True(player.OnLadderOnly);
                Assert.Equal(0, player.Velocity.Y.RawValue);
            }
            if (t == parked + up + 2)
            {
                Assert.True(player.Falling);
                Assert.Equal(FixedSingle.FromSubpixels(64), player.Velocity.Y);
            }
            foreach (var value in new[] { player.Origin.X, player.Origin.Y, player.ControllerVelocity.X, player.ControllerVelocity.Y })
            {
                Assert.Equal(0, value.RawValue % 256);
                output.Write((int)(value.RawValue / 256));
            }
            output.Write(player.State.ToString());
            output.Write((byte)player.Health.Floor());
            output.Write(Cell(top - 16));
            output.Write(Cell(top));
            output.Write(Cell(top + 16));
        }
        Assert.Equal(reference, Convert.ToHexString(SHA256.HashData(visits.ToArray())));
    }
}
