using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class AclandaBodyTests
{
    private static string Fixture(string name)
    {
        return Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", name);
    }

    [Fact]
    public void BodyAiAndAnimationMatch726OriginalMovieFrames()
    {
        using var provenance = JsonDocument.Parse(File.ReadAllText(Fixture("aclanda-body-source.json")));
        string csv = File.ReadAllText(Fixture("aclanda-body-gap.csv")).Replace("\r\n", "\n");
        Assert.Equal(provenance.RootElement.GetProperty("fixture_sha256").GetString(),
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(csv))));
        var rows = csv.Split('\n', StringSplitOptions.RemoveEmptyEntries).Skip(1)
            .Select(line => line.Split(',').Select(value => int.Parse(value, CultureInfo.InvariantCulture)).ToArray()).ToArray();
        Assert.Equal(726, rows.Length);
        var body = new AclandaBody();
        body.Reset();
        // This isolates the actor's one draw, starting at its measured incoming seed.
        // It does not feed the engine a per-frame seed or certify whole-scene RNG cadence.
        var rng = new RNG(49299);
        var draws = new List<int>();
        var shots = new List<(int Frame, AclandaBodyShot Shot)>();
        foreach (var row in rows)
        {
            int frame = row[0];
            var shot = body.Step(row[2], row[1], row[3] != 0, () => { draws.Add(frame); return rng.NextValue(); });
            if (shot is { } request)
                shots.Add((frame, request));
            // The child runs after the parent and marks its loss on 1055.
            if (row[7] != 0)
                body.LoseHead();
            int[] actual = [(int)body.Attack, body.Substate, body.Timer, body.HeadLost ? 1 : 0,
                body.Animation.Remaining, body.Animation.Flags, body.Animation.Frame, body.Animation.ScriptAddress];
            Assert.True(row[4..].SequenceEqual(actual),
                $"Original Aclanda frame {frame}: expected {string.Join(',', row[4..])}, got {string.Join(',', actual)}.");
        }
        Assert.Equal(new[] { 635 }, draws);
        Assert.Equal((ushort) 16852, rng.Value);
        Assert.Equal(new[] { (704, new AclandaBodyShot(AclandaProjectileKind.WideBody, -22, -12)), (764, new AclandaBodyShot(AclandaProjectileKind.WideBody, -10, -12)) }, shots);
    }

    [Theory]
    [InlineData(false, 149, 4, 5, 7)]
    [InlineData(false, 150, 3, 3, 10)]
    [InlineData(true, 149, 4, 5, 7)]
    [InlineData(true, 150, 3, 3, 10)]
    public void DistanceBoundaryAndBothDirectionsUseAllSixteenOriginalChoices(bool right, int distance, int single, int doubleShot, int head)
    {
        var counts = new Dictionary<AclandaAttack, int>();
        for (ushort lowNibble = 0; lowNibble < 16; lowNibble++)
        {
            var body = Choose(lowNibble, right, distance);
            counts[body.Attack] = counts.GetValueOrDefault(body.Attack) + 1;
        }
        Assert.Equal(single, counts[AclandaAttack.BodyShot]);
        Assert.Equal(doubleShot, counts[AclandaAttack.DoubleBodyShot]);
        Assert.Equal(head, counts[AclandaAttack.HeadShot]);
    }

    private static AclandaBody Choose(ushort randomValue, bool right = false, int distance = 200)
    {
        var body = new AclandaBody();
        body.Reset();
        int draws = 0;
        for (int tick = 1; tick <= 30; tick++)
        {
            Assert.Null(body.Step(1000, right ? 1000 + distance : 1000 - distance, right,
                () => { draws++; return randomValue; }));
            Assert.Equal(tick == 30 ? 30 : 30 - tick, body.Timer);
            Assert.Equal(tick == 30 ? 1 : 0, draws);
        }
        return body;
    }

    [Theory]
    [InlineData(false, 0, 1)]
    [InlineData(true, 0, 0)]
    [InlineData(false, 1, 0)]
    [InlineData(true, -1, 0)]
    public void FacingTestIncludesEqualityOnlyOnTheLeft(bool right, int playerOffset, int expectedDraws)
    {
        var body = new AclandaBody();
        body.Reset();
        int draws = 0;
        for (int tick = 0; tick < 30; tick++)
            body.Step(1000, 1000 + playerOffset, right, () => { draws++; return 0; });
        Assert.Equal(expectedDraws, draws);
        Assert.Equal(expectedDraws == 0 ? AclandaAttack.Waiting : AclandaAttack.BodyShot, body.Attack);
    }

    [Fact]
    public void HeadLossSkipsRandomSelectionAndBreaksAnOutstandingHeadAttack()
    {
        var body = Choose(15);
        Assert.Equal(AclandaAttack.HeadShot, body.Attack);
        for (int tick = 0; tick < 100; tick++)
            Assert.Null(body.Step(1000, 800, false, () => throw new Exception("Unexpected draw.")));
        body.LoseHead();
        body.Step(1000, 800, false, () => throw new Exception("Unexpected draw."));
        Assert.Equal(AclandaAttack.Waiting, body.Attack);
        Assert.Equal(30, body.Timer);
        for (int tick = 0; tick < 30; tick++)
            body.Step(1000, 800, false, () => throw new Exception("Headless selection must not draw RNG."));
        Assert.Equal(AclandaAttack.DoubleBodyShot, body.Attack);
    }

    [Theory]
    [InlineData(false, 0, 63, 123, AclandaProjectileKind.NarrowBody)]
    [InlineData(true, 0, 63, 123, AclandaProjectileKind.NarrowBody)]
    [InlineData(false, 4, 69, 129, AclandaProjectileKind.WideBody)]
    [InlineData(true, 4, 69, 129, AclandaProjectileKind.WideBody)]
    public void AttacksEmitTwoRequestsAtOriginalAnimationAndTimerBoundaries(bool right, ushort choice, int first, int second, AclandaProjectileKind kind)
    {
        var body = Choose(choice, right);
        var requests = new List<(int Tick, AclandaBodyShot Shot)>();
        for (int tick = 1; tick <= (kind == AclandaProjectileKind.NarrowBody ? 123 : 159); tick++)
        {
            var shot = body.Step(1000, right ? 1200 : 800, right, () => throw new Exception("Unexpected draw during attack."));
            if (shot is { } request)
                requests.Add((tick, request));
        }
        Assert.Equal(new[] { (first, new AclandaBodyShot(kind, right ? 22 : -22, -12)),
            (second, new AclandaBodyShot(kind, right ? 10 : -10, -12)) }, requests);
        Assert.Equal(AclandaAttack.Waiting, body.Attack);
        Assert.Equal(30, body.Timer);
        Assert.Equal(kind == AclandaProjectileKind.NarrowBody ? 0 : 6, body.Animation.Id);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(62)]
    [InlineData(63)]
    [InlineData(68)]
    [InlineData(69)]
    [InlineData(128)]
    [InlineData(129)]
    [InlineData(158)]
    public void SaveStateRestoresAttackCursorTimersAndShotRequests(int captureTick)
    {
        var body = Choose(4);
        for (int tick = 0; tick < captureTick; tick++)
            body.Step(1000, 800, false, () => 4);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(body);
        stream.Position = 0;
        var restored = (AclandaBody) serializer.ReadObject();
        for (int tick = 0; tick < 600; tick++)
        {
            Assert.Equal(body.Step(1000, 800, false, () => 4), restored.Step(1000, 800, false, () => 4));
            Assert.Equal(body.Attack, restored.Attack);
            Assert.Equal(body.Substate, restored.Substate);
            Assert.Equal(body.Timer, restored.Timer);
            Assert.Equal(body.HeadLost, restored.HeadLost);
            Assert.Equal(body.Animation.ScriptAddress, restored.Animation.ScriptAddress);
            Assert.Equal(body.Animation.Remaining, restored.Animation.Remaining);
            Assert.Equal(body.Animation.Frame, restored.Animation.Frame);
        }
    }

    [Fact]
    public void HeadCompletionRestartsTheThirtyUpdateWaitWithoutChangingBodyAnimation()
    {
        var body = Choose(15);
        body.FinishHeadAttack();
        Assert.Equal(AclandaAttack.Waiting, body.Attack);
        Assert.Equal(0, body.Substate);
        Assert.Equal(30, body.Timer);
        Assert.False(body.HeadLost);
        Assert.Equal(0, body.Animation.Id);
    }

    [Fact]
    public void ResetClearsHeadLossAndPreviousAnimationAndAttack()
    {
        var body = Choose(4);
        body.Step(1000, 800, false, () => 4);
        body.LoseHead();
        body.Reset();
        Assert.Equal(AclandaAttack.Waiting, body.Attack);
        Assert.Equal(0, body.Substate);
        Assert.False(body.HeadLost);
        Assert.Equal(30, body.Timer);
        Assert.Equal(0, body.Animation.Id);
        Assert.Equal(1, body.Animation.Remaining);
        Assert.True(body.Animation.EndMarker);
    }
}
