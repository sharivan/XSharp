using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(1, true, true)]
    [InlineData(1, true, false)]
    [InlineData(1, false, true)]
    [InlineData(1, false, false)]
    [InlineData(-1, true, true)]
    [InlineData(-1, true, false)]
    [InlineData(-1, false, true)]
    [InlineData(-1, false, false)]
    public void SnailDashCombinesPriorSlopeDriftWithPlayerMotion(int dir, bool sampled, bool burner)
    {
        bool right = dir == 1;
        int x0 = right ? 648 : 1880, y0 = right ? 644 : 1268;
        int tx = right ? 512 : 1744, ty = right ? 384 : 1008;
        var layout = engine.World.ForegroundLayout;
        void Tile(int x, int y, int id) => layout.AddMap((x - tx, y - ty), (CollisionData)id);
        if (right)
        {
            for (int n = 0; n < 4; ++n)
            {
                int x = 640 + n * 32, y = 640 + n * 16;
                Tile(x, y, 0x84);
                Tile(x + 16, y, 0x83);
                Tile(x, y + 16, 0xBA);
                Tile(x + 16, y + 16, 0xBA);
            }
        }
        else
        {
            Tile(1856, 1264, 0x81);
            Tile(1872, 1264, 0x82);
            Tile(1856, 1280, 0xB9);
            Tile(1872, 1280, 0xB9);
            for (int x = 1808; x < 1856; x += 16)
                Tile(x, 1280, 0x3B);
        }

        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Origin = (x0 - tx + 0.25, y0 - ty - 17);
        var top = Functions.GetMapBoundingBoxFromPos((x0 - tx, 256)).Top;
        player.Origin += (0, top + (y0 - ty - 256) + FixedSingle.HALF - player.CollisionBox.Bottom);
        player.ConfirmFloorContact();
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var slope = typeof(Player).GetField("iceSlopeSpeed", flags)!;
        player.Direction = right ? Direction.RIGHT : Direction.LEFT;
        if (sampled) slope.SetValue(player, dir * 1024);
        var control = new X2SpeedBurnerDashControl();
        control.Begin(true, right, 0);
        var source = burner ? SceneSource(default) : null;
        var keys = (right ? Keys.RIGHT : Keys.LEFT) | Keys.DASH;
        string key = $"{dir},{(sampled ? 1 : 0)},{(burner ? 1 : 0)},";
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures/X2/snail-motion.csv"))
            .Where(line => line.StartsWith(key, StringComparison.Ordinal))
            .Select(line => line.Split(',').Skip(3).Select(int.Parse).ToArray()).ToArray();
        Assert.NotEmpty(rows);
        foreach (var row in rows)
        {
            int t = row[0];
            if (source != null && control.Active)
            {
                control.Step(new(player.HasFloorContact, false, false, false));
                if (control.Active)
                {
                    player.AdvanceSpeedBurnerAction(t == 0);
                    source.Frame = new(control.Velocity, control.Motion, PlayerState.DASH, t == 0);
                }
                else
                    source.Frame = player.FinishSpeedBurnerAction(control.Exit, control.Velocity);
            }
            else if (source != null)
                source.Active = false;
            player.Tick(keys);
            int x = (player.Origin.X.RawValue >> 8) + tx * 256;
            int bottom = ((player.CollisionBox.Bottom - top).RawValue >> 8) + (ty + 256) * 256;
            Assert.True(row[1] == x && row[2] == bottom, $"t{t} expected ({row[1]}, {row[2]}) got ({x}, {bottom})");
            Assert.Equal(row[3], player.Velocity.X.RawValue >> 8);
            Assert.Equal(row[4], (int)slope.GetValue(player)!);
            Assert.Equal(row[5] == 8, player.Falling);
            Assert.Equal(row[6] == 4, player.HasFloorContact);
        }
    }
}
