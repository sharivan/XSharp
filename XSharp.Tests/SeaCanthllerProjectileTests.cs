using System.Globalization;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class SeaCanthllerProjectileTests
{
    [Fact]
    public void ProjectileMotionAndPosesMatchBothNativeDispatchers()
    {
        var projectiles = new Dictionary<int, SeaCanthllerProjectileMotion>();
        string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", "sea-canthller-projectiles.csv");
        int compared = 0, homingUpdates = 0;
        foreach (string line in File.ReadLines(path).Skip(1))
        {
            int[] row = line.Split(',').Select(value => int.Parse(value, CultureInfo.InvariantCulture)).ToArray();
            int track = row[0], frame = row[2];
            bool volley = row[3] == 0x13;
            if (row[1] != 0)
            {
                var initial = new SeaCanthllerProjectileMotion();
                initial.Initialize(volley, row[4], Subpixels(row[5], row[6]), Subpixels(row[7], row[8]));
                projectiles.Add(track, initial);
            }
            else
            {
                var shot = projectiles[track];
                Assert.True(shot.TickLifetime());
                if (volley)
                    shot.MoveVolley((row[16], row[17]));
                else
                {
                    shot.MoveBubble();
                    shot.AdvanceBubbleAnimation();
                }
                compared++;
            }

            var motion = projectiles[track];
            var expected = (Subpixels(row[5], row[6]), Subpixels(row[7], row[8]),
                row[9], row[10], row[11], row[12]);
            var actual = (motion.Origin, motion.Velocity, (int) motion.Animation.Frame,
                (int) motion.Animation.ScriptAddress, (int) motion.Animation.Remaining, (int) motion.Animation.Flags);
            Assert.True(expected == actual, $"Track {track}, frame {frame}: expected {expected}, observed {actual}.");
            if (volley)
            {
                Assert.Equal(row[13], motion.Life);
                Assert.Equal(row[14], motion.Heading);
                Assert.Equal(row[18] == 2, motion.Homing);
                if (motion.Homing)
                {
                    Assert.Equal(row[15], motion.SteeringTimer);
                    homingUpdates++;
                }
            }
        }
        Assert.Equal(1678, compared);
        Assert.Equal(314, homingUpdates);
        Assert.Contains(projectiles.Values, shot => shot.IsVolley);
        Assert.Contains(projectiles.Values, shot => !shot.IsVolley);
    }

    private static Vector Subpixels(int x, int y)
    {
        return (FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    }
}
