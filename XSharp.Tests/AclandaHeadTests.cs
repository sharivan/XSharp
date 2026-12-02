using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Math.Fixed.Physics;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class AclandaHeadTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void HeadBodyProtocolMatchesEveryUpdateOfBothNativeAttackBranches(int caseId)
    {
        var body = ReadyBody();
        var head = new AclandaHead();
        head.Reset();
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "aclanda-head-protocol.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).Where(row => row[0] == caseId).ToArray();
        Assert.Equal(60, rows.Length);
        var shots = new List<int>();
        foreach (var row in rows)
        {
            body.Step(row[3], row[5], row[2] != 0, () => throw new Exception("Head control must not draw RNG."));
            if (head.Step(body, row[3], row[4], row[5], row[6], row[2] != 0) != null)
                shots.Add(row[1]);
            int[] observed = [(int)body.Attack, body.Substate, body.Timer, head.Attack, head.Substate,
                head.Animation.Remaining, head.Animation.Flags, head.Animation.Frame, head.Animation.ScriptAddress];
            Assert.True(row[7..].SequenceEqual(observed),
                $"Native head case {caseId}, update {row[1]}: expected {string.Join(',', row[7..])}; got {string.Join(',', observed)}.");
        }
        Assert.Equal(new[] { 59 }, shots);
    }

    [Fact]
    public void IdleHeadAnimationMatches448OriginalObservations()
    {
        var head = new AclandaHead();
        head.Reset();
        var body = new AclandaBody();
        body.Reset();
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "aclanda-head-idle-gap.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).ToArray();
        Assert.Equal(448, rows.Length);
        foreach (var row in rows)
        {
            Assert.Null(head.Step(body, row[1], row[2], row[3], row[4], false));
            Assert.Equal(new[] { row[5], row[6], row[7], row[8], row[9], row[10] },
                new[] { (int) head.Attack, head.Substate, head.Animation.Remaining, head.Animation.Flags, head.Animation.Frame, head.Animation.ScriptAddress });
        }
    }

    [Fact]
    public void BallisticAimMatchesFiftyExecutedNativeCases()
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "aclanda-aim.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).ToArray();
        Assert.Equal(50, rows.Length);
        foreach (var row in rows)
        {
            Assert.Equal(0x580, row[6]);
            var result = MovementUtil.GetObliqueLaunchVelocity(new Vector(row[4], row[5]), new Vector(row[2], row[3]),
                5.5, 0.25, AclandaAimData.Coefficients);
            Assert.Equal(FixedSingle.FromSubpixels(row[7]), result.X);
            Assert.Equal(-FixedSingle.FromSubpixels(row[8]), result.Y);
        }
    }

    private static AclandaBody ReadyBody()
    {
        var body = new AclandaBody();
        body.Reset();
        for (int tick = 0; tick < 30; tick++)
            body.Step(1000, 800, false, () => 15);
        Assert.Equal(AclandaAttack.HeadShot, body.Attack);
        return body;
    }

    [Theory]
    [InlineData(false, 63)]
    [InlineData(false, 64)]
    [InlineData(true, 63)]
    [InlineData(true, 64)]
    public void HeadSelectsTheNativeDistanceBoundaryFiresAndCompletesOnTheNextUpdate(bool right, int distance)
    {
        var body = ReadyBody();
        var head = new AclandaHead();
        head.Reset();
        int playerX = right ? 1000 + distance : 1000 - distance;
        AclandaHeadShot? shot = null;
        for (int tick = 0; tick < 300 && shot == null; tick++)
            shot = head.Step(body, 1000, 200, playerX, 200, right);
        Assert.NotNull(shot);
        Assert.Equal((byte) 8, head.Substate);
        Assert.Equal(AclandaAttack.HeadShot, body.Attack);
        Assert.Equal(distance < 64 ? (right ? -7 : 7) : (right ? -10 : 10), shot.Value.OffsetX);
        Assert.Equal(distance < 64 ? -44 : -51, shot.Value.OffsetY);
        Assert.Equal(distance < 64 ? new Vector(right ? 4 : -4, 0) :
            MovementUtil.GetObliqueLaunchVelocity(new Vector(1000 + shot.Value.OffsetX, 149), new Vector(playerX, 200),
                5.5, 0.25, AclandaAimData.Coefficients), shot.Value.Velocity);
        byte timer = head.Animation.Remaining;
        Assert.Null(head.Step(body, 1000, 200, playerX, 200, right));
        Assert.Equal(AclandaAttack.Waiting, body.Attack);
        Assert.Equal(30, body.Timer);
        Assert.Equal(0, head.Attack);
        Assert.Equal(timer, head.Animation.Remaining); // $B318 does not advance the cursor.
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(20)]
    [InlineData(60)]
    [InlineData(90)]
    public void SaveRestoresBodyAndHeadProtocolWithTheAnimationCursor(int capture)
    {
        var body = ReadyBody();
        var head = new AclandaHead();
        head.Reset();
        for (int tick = 0; tick < capture; tick++)
        {
            body.Step(1000, 800, false, () => 15);
            head.Step(body, 1000, 200, 800, 200, false);
        }
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(body);
        serializer.WriteObject(head);
        stream.Position = 0;
        var restoredBody = (AclandaBody) serializer.ReadObject();
        var restoredHead = (AclandaHead) serializer.ReadObject();
        for (int tick = 0; tick < 300; tick++)
        {
            body.Step(1000, 800, false, () => 15);
            restoredBody.Step(1000, 800, false, () => 15);
            Assert.Equal(head.Step(body, 1000, 200, 800, 200, false), restoredHead.Step(restoredBody, 1000, 200, 800, 200, false));
            Assert.Equal((body.Attack, body.Timer, head.Attack, head.Substate, head.Animation.ScriptAddress, head.Animation.Remaining),
                (restoredBody.Attack, restoredBody.Timer, restoredHead.Attack, restoredHead.Substate, restoredHead.Animation.ScriptAddress, restoredHead.Animation.Remaining));
        }
    }
}
