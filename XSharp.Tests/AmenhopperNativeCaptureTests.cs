using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed class AmenhopperNativeCaptureTests
{
    private static Dictionary<string, int>[] Read(string context, string part)
    {
        var lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, $"Fixtures/Enemies/amenhopper-{context}-{part}.csv"));
        var header = lines[0].Split(',');
        return lines.Skip(1).Where(s => s.Length > 0)
            .Select(s => s.Split(',').Select((v, i) => (header[i], int.Parse(v))).ToDictionary(x => x.Item1, x => x.Item2)).ToArray();
    }
    [Theory]
    [InlineData("ground", 1800, 349, 9, 6, 0, 0, false)]
    [InlineData("water", 1800, 1250, 20, 5, 2, 2, false)]
    [InlineData("ground", 1800, 349, 9, 6, 0, 0, true)]
    public void BodyMatchesEveryNativeUpdateUsingRecordedTerrainAndAllocatorContexts(
        string contextName, int expectedRows, int expectedTerrain, int expectedRng, int expectedShots, int expectedSplashes, int expectedPoints, bool resolveTerrain)
    {
        var rows = Read(contextName, "actors");
        var first = rows[0];
        var contexts = Read(contextName, "contexts").ToDictionary(r => r["frame"]);
        var inputs = Read(contextName, "terrain-inputs").ToDictionary(r => r["frame"]);
        var results = Read(contextName, "terrain-results").ToDictionary(r => r["frame"]);
        var randoms = Read(contextName, "random").GroupBy(r => r["frame"]).ToDictionary(g => g.Key, g => g.ToArray());
        var allocations = Read(contextName, "allocations").GroupBy(r => r["frame"]).ToDictionary(g => g.Key, g => g.ToArray());
        var points = contextName == "water" ? Read(contextName, "point-terrain").ToDictionary(r => r["frame"]) : [];
        var serviceInputs = resolveTerrain ? Read("terrain", "service-inputs").ToDictionary(r => r["frame"]) : [];
        var serviceSamples = resolveTerrain ? Read("terrain", "service-tiles").GroupBy(r => r["query"]).ToDictionary(g => g.Key, g => g.ToArray()) : [];
        var body = new AmenhopperMotion((FixedSingle.FromSubpixels(first["x"]), FixedSingle.FromSubpixels(first["y"])),
            (first["resourceFlags"] & 64) != 0 ? Direction.RIGHT : Direction.LEFT);
        int terrainCalls = 0, rngCalls = 0, projectiles = 0, splashes = 0, pointCalls = 0;
        byte below = 0, side = 0;
        foreach (var row in rows)
        {
            int frame = row["frame"];
            var context = contexts[frame];
            Assert.Equal(body.Mode, context["mode"]);
            var rng = new Queue<Dictionary<string, int>>(randoms.GetValueOrDefault(frame, []));
            var shots = new Queue<Dictionary<string, int>>(allocations.GetValueOrDefault(frame, []));
            body.Advance((ushort) context["playerX"], (byte) context["water"], q =>
            {
                terrainCalls++;
                var input = inputs[frame];
                var result = results[frame];
                Assert.Equal(input["x"], q.Moved.X.RawValue >> 8);
                Assert.Equal(input["y"], q.Moved.Y.RawValue >> 8);
                Assert.Equal(input["vx"], unchecked((ushort) q.Horizontal));
                Assert.Equal(input["upward"], unchecked((ushort) q.Upward));
                Assert.Equal(input["gravity"], q.Gravity);
                Assert.Equal(input["airborne"] != 0, q.Airborne);
                if (resolveTerrain)
                {
                    var service = serviceInputs[frame];
                    Assert.Equal(service["previousX"], q.Previous.X.Floor());
                    Assert.Equal(service["previousY"], q.Previous.Y.Floor());
                    var samples = new Queue<Dictionary<string, int>>(serviceSamples[service["query"]]);
                    var resolved = X1EnemyTerrain.Resolve(q.Moved, (ushort) q.Previous.X.Floor(), (ushort) q.Previous.Y.Floor(),
                        q.Upward, q.Gravity, q.Airborne ? (byte) 255 : (byte) 0, body.Facing == Direction.RIGHT, new(-1, -4, 17, 10, 12), p =>
                        {
                            Assert.NotEmpty(samples);
                            var sample = samples.Dequeue();
                            Assert.Equal(new[] { sample["phase"], sample["x"], sample["y"] }, new[] { (int) p.Phase, p.X, p.Y });
                            return (byte) sample["code"];
                        }, below, side);
                    Assert.Empty(samples);
                    below = resolved.Below;
                    side = resolved.Side;
                    Assert.Equal(result["x"], resolved.Origin.X.RawValue >> 8);
                    Assert.Equal(result["y"], resolved.Origin.Y.RawValue >> 8);
                    Assert.Equal(result["contact"], resolved.Contact);
                    Assert.Equal(result["below"], resolved.Below);
                    Assert.Equal(result["airborne"] != 0, resolved.Airborne != 0);
                    return new(resolved.Origin, resolved.Contact, resolved.Below, resolved.Airborne != 0);
                }
                return new((FixedSingle.FromSubpixels(result["x"]), FixedSingle.FromSubpixels(result["y"])),
                    (byte) result["contact"], (byte) result["below"], result["airborne"] != 0);
            }, p =>
            {
                pointCalls++;
                var point = points[frame];
                Assert.Equal(point["x"], p.X.Floor());
                Assert.Equal(point["y"], p.Y.Floor());
                return (byte) point["value"];
            }, () =>
            {
                rngCalls++;
                Assert.NotEmpty(rng);
                return (ushort) rng.Dequeue()["value"];
            }, p =>
            {
                splashes++;
                Assert.NotEmpty(shots);
                var splash = shots.Dequeue();
                Assert.Equal(1, splash["kind"]);
                Assert.Equal(splash["x"], p.X.Floor());
                Assert.Equal(splash["y"], p.Y.Floor());
                return splash["success"] != 0;
            }, p =>
            {
                projectiles++;
                Assert.NotEmpty(shots);
                var shot = shots.Dequeue();
                Assert.Equal(2, shot["kind"]);
                Assert.Equal(shot["x"], p.X.Floor());
                Assert.Equal(shot["y"], p.Y.Floor());
                return shot["success"] != 0;
            });
            Assert.Empty(rng);
            Assert.Empty(shots);
            int[] want = [row["mode"], row["step"], row["x"], row["y"], row["vx"], row["upward"], row["gravity"], row["drag"], row["wait"], row["dropClock"], row["anchor"], row["jumped"], row["airborne"] != 0 ? 1 : 0, row["anim"], row["remaining"], row["pose"] & 127, row["flags"]];
            int[] actual = [body.Mode, body.Step, body.Origin.X.RawValue >> 8, body.Origin.Y.RawValue >> 8, unchecked((ushort) body.Horizontal), unchecked((ushort) body.Upward), body.Gravity, body.Drag, body.Wait, body.DropClock, body.AnchorX, body.JumpedFromLand ? 1 : 0, body.Airborne ? 1 : 0, body.Animation.ScriptAddress, body.Animation.Remaining, body.Animation.Frame, body.Animation.Flags];
            Assert.True(want.SequenceEqual(actual), $"Amenhopper frame{frame}: expected [{string.Join(',', want)}], actual [{string.Join(',', actual)}]");
        }
        Assert.Equal(expectedRows, rows.Length);
        Assert.Equal(expectedTerrain, terrainCalls);
        Assert.Equal(expectedRng, rngCalls);
        Assert.Equal(expectedShots, projectiles);
        Assert.Equal(expectedSplashes, splashes);
        Assert.Equal(expectedPoints, pointCalls);
    }
}
