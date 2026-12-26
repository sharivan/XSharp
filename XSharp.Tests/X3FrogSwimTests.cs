using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private const BindingFlags FrogFlags = BindingFlags.Instance | BindingFlags.NonPublic;

    private (ChimeraRideArmor Armor, X3RideArmorMotion Motion, Action<Keys> Visit) PrepareFrogSwim(int x, int y)
    {
        var pilot = PrepareFrostShield();
        PrepareRideArmorSprites();
        var level = new Moq.Mock<IRomLevelRuntime>();
        level.SetupGet(r => r.Type).Returns((byte)OriginalGame.X3);
        Set("mmx", level.Object);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)4);
        engine.Camera.SetOrigin((x + 128, y + 96), false);
        Assert.Equal(OriginalGame.X3, engine.CurrentGame);
        Assert.Equal(960, X3Water.Surface(engine.CurrentStage, x - 128, true));

        // Synthetic one-tick poses make skipped script advances observable.
        var script = new byte[96];
        script[2 * (int)RidePose.Idle] = 80;
        script[2 * (int)RidePose.Swim] = 64;
        script[2 * (int)RidePose.Fall] = 80;
        new byte[] { 1, 0, 1, 1, 0, 2, 1, 0, 3, 1, 128, 4, 244 }.CopyTo(script, 64);
        new byte[] { 255, 0, 5 }.CopyTo(script, 80);
        typeof(BaseEngine).GetProperty("RideArmorScripts", FrogFlags)!.SetValue(engine, script);

        var armor = engine.Entities.Create<ChimeraRideArmor>().Target;
        armor.Alive = true;
        armor.Origin = (x, y);
        armor.Direction = Direction.RIGHT;
        armor.Health = 32;
        var type = typeof(ChimeraRideArmor);
        type.GetField("rider", FrogFlags)!.SetValue(armor, engine.Entities.GetReferenceTo<Player>(pilot));
        type.GetProperty(nameof(ChimeraRideArmor.Model))!.SetValue(armor, RideArmorModels.Frog);
        armor.CreateResources();
        type.GetMethod("Enter", FrogFlags)!.Invoke(armor, [ChimeraState.Idle]);
        armor.ApplySolidContact(pilot, Direction.DOWN, 0, 0);
        Assert.True(armor.Landed);
        var motion = (X3RideArmorMotion)type.GetField("motion", FrogFlags)!.GetValue(armor)!;
        var think = type.GetMethod("OnThink", FrogFlags)!;
        var physics = type.GetMethod("DoPhysics", FrogFlags)!;
        var contacts = type.GetField("solidSides", FrogFlags)!;
        void Visit(Keys edge)
        {
            armor.ReadRiderInput(pilot, edge, edge);
            think.Invoke(armor, null);
            physics.Invoke(armor, null);
            contacts.SetValue(armor, Direction.NONE);
            Assert.False(armor.MarkedToRemove);
        }
        return (armor, motion, Visit);
    }

    private static int FrogCounter(X3RideArmorMotion motion, string name) =>
        (int)typeof(X3RideArmorMotion).GetField(name, FrogFlags)!.GetValue(motion)!;

    public static IEnumerable<object[]> FrogSwimCases()
    {
        yield return [384, 0];
        yield return [6080, 0];
        for (int pulse = 27; pulse <= 46; pulse++)
            yield return [384, pulse];
    }

    // X3 USA, $03:9815. The 806 rows of 1b09fbe2:docs/parity/native-frog-swim/native.csv
    // share the deep control's pre-pulse history. Keep both controls and all 20 pulse endpoints.
    [Theory]
    [MemberData(nameof(FrogSwimCases))]
    public void FrogSwimMatchesNativeVisitsThroughSurfaceAndRenewal(int x, int pulse)
    {
        var (armor, motion, visit) = PrepareFrogSwim(x, x == 384 ? 1759 : 991);
        var gravity = typeof(ChimeraRideArmor).GetProperty("VehicleGravity", FrogFlags)!;
        var file = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x3-frog-swim.csv");
        var rows = File.ReadLines(file).Skip(1).Select(line => line.Split(','))
            .Where(r => r[0] == $"frog-{x}-0" && (pulse == 0 || int.Parse(r[1]) < pulse) ||
                        pulse != 0 && r[0] == $"frog-{x}-{pulse}").ToArray();
        Assert.Equal(pulse != 0 ? pulse : x == 384 ? 46 : 30, rows.Length);
        int pose = 0;
        for (int i = 0; i < rows.Length; i++)
        {
            var r = rows[i].Skip(1).Select(int.Parse).ToArray();
            Assert.Equal(i + 1, r[0]);
            bool falling = armor.Phase == ChimeraState.Falling;
            int previous = FrogCounter(motion, "strokes");
            visit(i == 0 || i + 1 == pulse ? Keys.DASH : Keys.NONE);

            Assert.Equal(r[1] == 36 ? ChimeraState.Swimming : ChimeraState.Falling, armor.Phase);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(r[2]), FixedSingle.FromSubpixels(r[3])), armor.Origin);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(r[4]), FixedSingle.FromSubpixels(r[5])), armor.Velocity);
            Assert.Equal(FixedSingle.FromSubpixels(r[6]), (FixedSingle)gravity.GetValue(armor)!);
            Assert.Equal(r[7] == 1, motion.Submerged);
            int strokes = FrogCounter(motion, "strokes");
            Assert.Equal(r[8], strokes);
            Assert.Equal(r[9], FrogCounter(motion, "thrustTicks"));
            bool renewed = r[10] == 1;
            Assert.Equal(renewed, previous == strokes + 1 && armor.Velocity.Y < 0);
            if (i != 0 && r[1] == 36 && !renewed) pose++;
            Assert.Equal(falling ? 5 : 1 + pose % 4, armor.CurrentAnimation.CurrentFrame);
        }
    }

    // Repeated first- and last-eligible Dash edges from test_x3_frog_motion.py.
    [Theory]
    [InlineData(28, 10152, -10368, 169)]
    [InlineData(43, 15792, -6048, 244)]
    public void FrogSwimAllowsFiveRenewalsWithoutAdvancingPositionOrPose(int spacing, int dx, int dy, int end)
    {
        var (armor, motion, visit) = PrepareFrogSwim(384, 1759);
        for (int t = 1; t <= end; t++)
        {
            engine.Camera.SetOrigin(armor.Origin.RoundToFloor() + (128, 96), false);
            int previous = t > 1 ? armor.CurrentAnimation.CurrentFrame : 0;
            bool edge = (t - 1) % spacing == 0 || t == end;
            visit(edge ? Keys.DASH : Keys.NONE);
            Assert.True(motion.Submerged);
            Assert.Equal(t < end ? ChimeraState.Swimming : ChimeraState.Falling, armor.Phase);
            if (!edge || t == 1 || t == end) continue;
            int n = (t - 1) / spacing;
            Assert.Equal(5 - n, FrogCounter(motion, "strokes"));
            Assert.Equal(16, FrogCounter(motion, "thrustTicks"));
            Assert.Equal(new Vector(384 + FixedSingle.FromSubpixels(n * dx), 1759 + FixedSingle.FromSubpixels(n * dy)), armor.Origin);
            Assert.Equal(previous, armor.CurrentAnimation.CurrentFrame);
            Assert.Equal(FixedSingle.FromSubpixels(-832), armor.Velocity.Y);
        }
    }

    [Theory]
    [InlineData(Direction.DOWN, ChimeraState.Landing, 0)]
    [InlineData(Direction.UP, ChimeraState.Swimming, 32)]
    [InlineData(Direction.BOTH_VERTICAL, ChimeraState.Swimming, 32)]
    [InlineData(Direction.NONE, ChimeraState.Swimming, -224)]
    public void FrogSwimTestsCeilingBeforeSupportAndDescent(Direction contacts, ChimeraState phase, int dy)
    {
        var (armor, motion, visit) = PrepareFrogSwim(384, 1759);
        visit(Keys.DASH);
        for (int t = 2; t <= 19; t++) visit(Keys.NONE);
        Assert.Equal(FixedSingle.FromSubpixels(-256), armor.Velocity.Y);
        var before = armor.Origin;
        if (contacts != Direction.NONE) armor.ApplySolidContact(armor.Rider, contacts, 0, 0);
        visit(Keys.DASH);
        Assert.Equal(phase, armor.Phase);
        Assert.Equal(before.Y + FixedSingle.FromSubpixels(dy), armor.Origin.Y);
        Assert.Equal(5, FrogCounter(motion, "strokes"));
        Assert.Equal(16, FrogCounter(motion, "thrustTicks"));
    }
}
