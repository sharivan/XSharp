using System.Globalization;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;
namespace XSharp.Tests;

public sealed class X2BusterControlTests
{
    [Theory]
    [InlineData(1, 2, new int[] { 16, 16, 0, 0, 0, 0, 0, 0, 0, 0, 14, 14, 9, 0, 14, 14, 0 })]
    [InlineData(1, 8, new int[] { 16, 0, 0, 0, 0, 0, 16, 0, 16, 0, 0 })]
    [InlineData(1, 4, new int[] { 16, 0, 0, 0, 16, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 })]
    [InlineData(3, 2, new int[] { 0, 9, 3, 0, 3, 0, 12, 0, 12, 0, 11, 0, 12, 0, 12, 0, 11 })]
    [InlineData(3, 8, new int[] { 9, 0, 0, 0, 0, 9, 0, 9, 0 })]
    [InlineData(3, 4, new int[] { 12, 0, 0, 0, 12, 0, 0, 0, 8, 0, 0, 0, 0, 0, 0 })]
    public void PoseTransfersAdvanceTheQueueBeforeBossDispatch(byte id, int routine, int[] expected)
    {
        var shot = new X2BusterControl();
        shot.Initialize(id, 2, true, (125.5, 94.25));
        Vector player = (100, 100);
        if (routine != 2)
        {
            shot.Step(player, 0, 0);
            shot.Step(player, 0, 0);
            if (routine == 4) Assert.True(shot.Reflect((112, 93)));
            else shot.Hit(false, (112, 93));
        }
        var actual = new List<int>();
        for (int i = 0; i < expected.Length; i++)
        {
            if (routine != 2 || i != 0) shot.Step(player, 0, 0);
            actual.Add(shot.TransferUnits);
        }
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SemiContactKeepsThePreparationBoxOnTheTransitionVisit(bool right)
    {
        int sign = right ? 1 : -1;
        var shot = new X2BusterControl();
        Vector player = (100, 100);
        var muzzle = new Vector(100.5 + sign * 25, 94.25);
        shot.Initialize(1, 2, right, muzzle);
        for (int visit = 1; visit <= 10; visit++)
        {
            shot.Step(player, 0, 0);
            if (visit < 8) continue;
            var state = shot.OriginalState;
            Assert.Equal(visit == 8 ? 0 : 2, state.State);
            Assert.Equal(visit == 9 ? 0 : 1, state.Substate);
            Assert.Equal(visit == 10 ? 0 : 140, state.AnimationFlags);
            Assert.Equal(visit == 8 ? 2 : 1, state.AnimationRemaining);
            Assert.Equal(visit == 10 ? muzzle + (sign * 6, 0) : muzzle, shot.Origin);
            var hitbox = shot.Hitbox + shot.Origin;
            int dx = visit == 10 ? 5 : 6;
            Assert.Equal(shot.Origin + (sign * dx, 0), hitbox.Center);
            Assert.Equal(visit == 10 ? 44 : 38, hitbox.Width.Floor());
            Assert.Equal(visit == 10 ? 24 : 18, hitbox.Height.Floor());
            // $08:D865 checks the receiver later in the same sweep, with inclusive integer edges.
            bool Hit(int forward, int y) => X2BusterControl.Intersects(hitbox,
                new Box((100 + sign * (forward - 100), y), (-9, -9), (9, 9)));
            Assert.True(Hit(159, 94));
            Assert.Equal(visit == 10, Hit(160, 94));
            Assert.Equal(visit == 10, Hit(161, 94));
            Assert.Equal(visit == 10, Hit(162, 94));
            Assert.True(Hit(125, 112));
            Assert.Equal(visit == 10, Hit(125, 113));
        }
    }

    [Theory]
    [InlineData(157, 0, true)]
    [InlineData(158, 0, false)]
    [InlineData(-162, 0, true)]
    [InlineData(-163, 0, false)]
    [InlineData(0, 110, true)]
    [InlineData(0, 111, false)]
    [InlineData(0, -145, true)]
    [InlineData(0, -146, false)]
    public void FullChargeFirstFlightVisitChecksCameraBoundsWithoutMoving(int left, int top, bool visible)
    {
        var shot = new X2BusterControl();
        Vector muzzle = (125.5, 94.25);
        shot.Initialize(3, 2, true, muzzle);
        for (int i = 0; i < 5; i++) shot.Step((100, 100), 0, 0);
        Assert.Equal(2, shot.OriginalState.State);
        Assert.Equal(0, shot.OriginalState.Substate);
        shot.Step((100, 100), left, top);
        Assert.True(shot.Alive);
        Assert.Equal(muzzle, shot.Origin);
        Assert.Equal(1, shot.OriginalState.Substate);
        Assert.Equal(visible ? 2 : 8, shot.OriginalState.Routine);
        Assert.Equal(visible ? 2 : 4, shot.OriginalState.State);
        Assert.Equal(visible, shot.CanDamage);
        shot.Step((100, 100), 0, 0);
        Assert.Equal(visible, shot.Alive);
        Assert.Equal(visible ? muzzle + (8, 0) : muzzle, shot.Origin);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NormalReflectionInitializesReversedVelocityThenMovesUpwardWithoutAcceleration(bool right)
    {
        var model = new X2BusterControl();
        model.Initialize(0, 0, right, (128, 100));
        model.Step((128, 100), 0, 0);
        var before = model.Origin;
        var vx = model.Velocity.X;
        Assert.True(model.Reflect());
        Assert.False(model.CanDamage);
        Assert.False(model.Reflect());
        model.Step((128, 100), 0, 0);
        Assert.Equal(before, model.Origin);
        Assert.Equal(-vx, model.Velocity.X);
        Assert.Equal((FixedSingle) (-3), model.Velocity.Y);
        model.Step((128, 100), 0, 0);
        Assert.Equal(before + new Vector(-vx, -3), model.Origin);
        Assert.Equal(-vx, model.Velocity.X);
    }
    private static Vector Position(int x, int y)
    {
        return new(FixedSingle.FromRawValue(x << 8), FixedSingle.FromRawValue(y << 8));
    }

    [Fact]
    public void NativeFlightMatchesIndependentOriginalMovieStates()
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "buster-flight-gap.csv")).Skip(1)
            .Select(line => line.Split(',').Select(value => int.Parse(value, CultureInfo.InvariantCulture)).ToArray());
        int count = 0;
        foreach (var group in rows.GroupBy(row => row[0]))
        {
            var model = new X2BusterControl();
            foreach (var r in group)
            {
                bool first = r[0] == r[1];
                if (first)
                    model.Initialize((byte) r[3], (byte) r[4], r[5] != 0, Position(r[6], r[7]));
                else
                    model.Step(Position(r[15], r[16]), r[17], r[18]);
                string context = $"frame {r[1]} weapon {r[3]}";
                Assert.True(Position(r[6], r[7]) == model.Origin, $"{context} origin: expected {Position(r[6], r[7])}, actual {model.Origin}");
                if (!(first && r[3] == 3))
                {
                    Assert.Equal(r[8], model.Velocity.X.RawValue >> 8);
                    var state = model.OriginalState;
                    Assert.True(r[9] == state.State && r[10] == state.Substate && r[11] == state.AnimationRemaining && r[12] == state.AnimationFlags && r[13] == state.AnimationFrame && r[14] == state.AnimationScript,
                        $"{context} controller: expected {string.Join(',', r.Skip(9).Take(6))}, actual {state}");
                }
                count++;
            }
        }
        Assert.True(count > 200);
    }

    [Fact]
    public void GunPlacementUsesNativePlayerCoordinatesAndDoesNotAddTerrainOffset()
    {
        Assert.Equal(new Vector(75, 94), X2BusterControl.GunOrigin((100.75, 100.5), 2, false));
        Assert.Equal(new Vector(125, 94), X2BusterControl.GunOrigin((100.75, 100.5), 2, true));
    }

    [Fact]
    public void NativeCollisionIncludesTheSharedIntegerEdgeWithIndependentFractions()
    {
        Box body = new((5783.48046875, 115.88671875), (-20, -13), (20, 13));
        Box shot = new((5807.75, 99), (-4, -4), (4, 4));
        Assert.True(X2BusterControl.Intersects(shot, body));
        Assert.True(X2BusterControl.Intersects(body, shot));
        Assert.False(X2BusterControl.Intersects(shot + (1, 0), body));
        Assert.False(X2BusterControl.Intersects(shot - (0, 2), body));
    }

    [Fact]
    public void EveryOriginalGunPlacementUsesTheUnresolvedPlayerPosition()
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "buster-placement-gap.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).ToArray();
        Assert.Equal(35, rows.Length);
        foreach (var r in rows)
        {
            var origin = X2BusterControl.GunOrigin(Position(r[5], r[6]), (byte) r[3], r[4] != 0);
            Assert.True(origin.X.Floor() == r[7] >> 8 && origin.Y.Floor() == r[8] >> 8,
                $"Native initial placement frame {r[0]}: expected {r[7] >> 8},{r[8] >> 8}, actual {origin}");
        }
    }

    [Fact]
    public void ChargedImpactUsesTheNativeHalfOverlapPositionAndPreservesSlotFractions()
    {
        Box enemy = new((5783.48046875, 115.88671875), (-20, -13), (20, 13));
        Box shot = new((5809.5, 118), (-13, -9), (13, 9));
        Vector contact = X2BusterControl.ContactPoint(enemy, shot, (5812.5, 118));
        Assert.Equal(new Vector(5799, 118), contact);
        var control = new X2BusterControl();
        control.Initialize(3, 2, false, (5812.5, 118));
        control.Step((5837, 130), 5632, 0);
        control.Hit(false, contact);
        Assert.Equal(0, control.OriginalState.Substate);
        control.Step((5837, 130), 5632, 0);
        Assert.Equal(new Vector(5799.5, 118), control.Origin);
    }

    [Fact]
    public void AShotOnTheFirstDashUpdateUsesTheNewDashPhase()
    {
        var clock = new X2GunPoseClock();
        for (int i = 0; i < 10; i++)
        {
            clock.BeforeUpdate(XSharp.Engine.Entities.PlayerState.GOING_UP, -1);
            clock.AfterMotion(XSharp.Engine.Entities.PlayerState.GOING_UP, -1);
        }
        clock.BeforeUpdate(XSharp.Engine.Entities.PlayerState.WALK, 0);
        Assert.Equal(38, clock.Capture(XSharp.Engine.Entities.PlayerState.PRE_DASH));
    }

    [Theory]
    [InlineData(0, 1088)]
    [InlineData(6, 1536)]
    public void SimpleShotsMoveOnlyAfterInitializationAndKeepAccelerationOrder(byte id, int speed)
    {
        var model = new X2BusterControl();
        model.Initialize(id, 2, true, (100.5, 100));
        Assert.Equal(new Vector(100.5, 100), model.Origin);
        model.Step((0, 0), 0, 0);
        Assert.Equal(FixedSingle.FromRawValue((100 * 256 + 128 + speed) << 8), model.Origin.X);
        model.Hit(false, model.Origin);
        Assert.False(model.CanDamage);
        model.Step((0, 0), 0, 0);
        Assert.False(model.Alive);
    }

    [Fact]
    public void FullChargeDefersDamageAndStateRestorationPreservesSubsequentMotion()
    {
        var model = new X2BusterControl();
        model.Initialize(3, 2, true, (120.5, 100.25));
        Assert.False(model.CanDamage);
        model.Step((100, 100), 0, 0);
        Assert.True(model.CanDamage);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(model);
        stream.Position = 0;
        var restored = (X2BusterControl) serializer.ReadObject();
        for (int i = 0; i < 20; i++)
        {
            model.Step((100, 100), 0, 0);
            restored.Step((100, 100), 0, 0);
            Assert.Equal(model.Origin, restored.Origin);
            Assert.Equal(model.OriginalState, restored.OriginalState);
        }
    }
}
