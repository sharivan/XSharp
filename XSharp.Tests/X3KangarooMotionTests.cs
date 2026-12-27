using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private const BindingFlags KangarooMotionFlags = BindingFlags.Instance | BindingFlags.NonPublic;

    private (ChimeraRideArmor Armor, Action<Keys, Keys, Direction> Visit) PrepareKangarooMotion(
        ChimeraState phase = ChimeraState.Idle, Direction facing = Direction.RIGHT)
    {
        var pilot = PrepareFrostShield();
        PrepareRideArmorSprites();
        engine.UseOriginalObjectSlots = true;

        // Synthetic images expose selector changes and the two four-tick jump poses.
        var scripts = new byte[128];
        for (int i = 0; i <= (int)RidePose.Fall; i++) scripts[2 * i] = 64;
        scripts[64] = 255;
        scripts[2 * (int)RidePose.Walk] = 72;
        scripts[2 * (int)RidePose.Jump] = 80;
        scripts[2 * (int)RidePose.Land] = 96;
        scripts[2 * (int)RidePose.Fall] = 104;
        new byte[] { 1, 0, 1, 255, 128, 7 }.CopyTo(scripts, 72);
        new byte[] { 4, 0, 2, 4, 0, 3, 255, 129, 6 }.CopyTo(scripts, 80);
        new byte[] { 14, 0, 4, 255, 128, 5 }.CopyTo(scripts, 96);
        new byte[] { 255, 129, 6 }.CopyTo(scripts, 104);
        typeof(BaseEngine).GetProperty("RideArmorScripts", KangarooMotionFlags)!.SetValue(engine, scripts);

        var type = typeof(ChimeraRideArmor);
        var armor = engine.Entities.Create<ChimeraRideArmor>().Target;
        armor.Alive = true;
        armor.Health = 32;
        armor.Origin = (128, 159);
        armor.Direction = facing;
        type.GetField("rider", KangarooMotionFlags)!.SetValue(armor, engine.Entities.GetReferenceTo<Player>(pilot));
        type.GetProperty(nameof(ChimeraRideArmor.Model))!.SetValue(armor, RideArmorModels.Kangaroo);
        armor.CreateResources();
        type.GetMethod("Enter", KangarooMotionFlags)!.Invoke(armor, [phase]);
        var think = type.GetMethod("OnThink", KangarooMotionFlags)!;
        var physics = type.GetMethod("DoPhysics", KangarooMotionFlags)!;
        var sides = type.GetField("solidSides", KangarooMotionFlags)!;
        void Visit(Keys held, Keys edge, Direction contacts)
        {
            sides.SetValue(armor, contacts);
            armor.ReadRiderInput(pilot, held, edge);
            think.Invoke(armor, null);
            physics.Invoke(armor, null);
            Assert.False(armor.MarkedToRemove);
        }
        return (armor, Visit);
    }

    // X3 USA, b226f7ec59283b05c1e276e2f433893f45027cac. Native columns from
    // 0a765fea:docs/parity/native-kangaroo-{turns,inputs}/comparison.json and inputs/dash.csv.
    // Turn X is differenced from 4224*256. Blank fields were not recorded by that probe.
    private static IEnumerable<string[]> KangarooMotionRows() =>
        File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x3-kangaroo-motion.csv"))
            .Skip(1).Select(line => line.Split(','));

    public static IEnumerable<object[]> KangarooMotionCases()
    {
        foreach (var key in KangarooMotionRows().Select(r => (r[0], r[1], r[2], r[3])).Distinct())
            yield return [key.Item1, int.Parse(key.Item2), int.Parse(key.Item3), int.Parse(key.Item4)];
    }

    private static Keys KangarooButtons(int mask)
    {
        Keys keys = Keys.NONE;
        if ((mask & 0x8000) != 0) keys |= Keys.JUMP;
        if ((mask & 0x4000) != 0) keys |= Keys.SHOT;
        if ((mask & 0x0800) != 0) keys |= Keys.UP;
        if ((mask & 0x0200) != 0) keys |= Keys.LEFT;
        if ((mask & 0x0100) != 0) keys |= Keys.RIGHT;
        if ((mask & 0x0080) != 0) keys |= Keys.DASH;
        return keys;
    }

    [Theory]
    [MemberData(nameof(KangarooMotionCases))]
    public void KangarooMotionMatchesMappedNativeControls(string scenario, int facing, int mask, int pulse)
    {
        var rows = KangarooMotionRows().Where(r => r[0] == scenario && int.Parse(r[1]) == facing &&
            int.Parse(r[2]) == mask && int.Parse(r[3]) == pulse).ToArray();
        Assert.Equal(scenario == "turn" ? 3 : scenario == "land" ? 1 : 14, rows.Length);
        var (armor, visit) = PrepareKangarooMotion(scenario == "land" ? ChimeraState.Falling : ChimeraState.Idle,
            facing == 0 ? Direction.LEFT : Direction.RIGHT);
        var ticks = typeof(ChimeraRideArmor).GetField("ticks", KangarooMotionFlags)!;
        var buttons = KangarooButtons(mask);
        if (scenario == "land")
            for (int t = 54; t < pulse; t++) visit(Keys.NONE, Keys.NONE, Direction.DOWN);

        foreach (var r in rows)
        {
            int t = int.Parse(r[4]);
            var held = scenario != "dash" ? buttons : t < pulse ? Keys.DASH : t == pulse ? buttons | Keys.JUMP : buttons;
            var before = armor.Origin;
            visit(held, t == pulse || t == 1 ? held : Keys.NONE,
                scenario == "dash" && t > pulse ? Direction.NONE : Direction.DOWN);
            Assert.Equal(int.Parse(r[5]) switch
            {
                2 => ChimeraState.Idle, 4 => ChimeraState.Walking, 6 => ChimeraState.Punch,
                8 => ChimeraState.Jumping, 10 => ChimeraState.Landing, 14 => ChimeraState.Dashing,
                22 => ChimeraState.Dismounting, _ => throw new InvalidDataException()
            }, armor.Phase);
            int age = (int)ticks.GetValue(armor)!;
            Assert.Equal(int.Parse(r[6]), age == 0 ? 0 : armor.Phase != ChimeraState.Jumping ? 1 : age <= 8 ? 2 : 4);
            if (r[7] != "") Assert.Equal(r[7] == "0" ? Direction.LEFT : Direction.RIGHT, armor.Direction);
            int dx = int.Parse(r[8]);
            int dy = r[9] == "" ? 0 : int.Parse(r[9]);
            Assert.Equal(before + new Vector(FixedSingle.FromSubpixels(dx), FixedSingle.FromSubpixels(dy)), armor.Origin);

            if (scenario == "dash")
            {
                int vx = t < 13 ? 1024 : mask == 256 ? 1024 : mask == 512 ? -1024 : 0;
                Assert.Equal(FixedSingle.FromSubpixels(vx), armor.Velocity.X);
                Assert.Equal(FixedSingle.FromSubpixels(t is >= 5 and <= 12 ? -1363 : dy), armor.Velocity.Y);
            }
            else if (dx != 0) Assert.Equal(FixedSingle.FromSubpixels(dx), armor.Velocity.X);
        }
    }

    // 0a765fea:tools/parity/test_x3_vehicle_controls.py, history[1..33].
    [Fact]
    public void KangarooMotionArmsJumpOnDispatchAndResetsVelocityOnTheFirstFallVisit()
    {
        var (armor, visit) = PrepareKangarooMotion();
        var start = armor.Origin;
        for (int t = 1; t <= 33; t++)
        {
            var edge = t == 1 ? Keys.JUMP : Keys.NONE;
            visit(edge, edge, t == 1 ? Direction.DOWN : Direction.NONE);
            Assert.Equal(t < 32 ? ChimeraState.Jumping : ChimeraState.Falling, armor.Phase);
            int vy = t switch { 1 => 0, <= 9 => -1363, <= 31 => -1363 + (t - 9) * 64, 32 => 45, _ => 64 };
            Assert.Equal(FixedSingle.FromSubpixels(vy), armor.Velocity.Y);
            if (t <= 9) Assert.Equal(start, armor.Origin);
            if (t >= 2) Assert.Equal(t < 6 ? 2 : t < 10 ? 3 : 6, armor.CurrentAnimation.CurrentFrame);
            if (t >= 30)
                Assert.Equal(start.Y + FixedSingle.FromSubpixels(t switch
                    { 30 => -13839, 31 or 32 => -13794, _ => -13730 }), armor.Origin.Y);
        }
    }

    [Theory]
    [InlineData(Keys.NONE, ChimeraState.Idle)]
    [InlineData(Keys.RIGHT | Keys.SHOT, ChimeraState.Idle)]
    [InlineData(Keys.RIGHT | Keys.JUMP, ChimeraState.Idle)]
    [InlineData(Keys.LEFT | Keys.JUMP | Keys.SHOT, ChimeraState.Jumping)]
    [InlineData(Keys.LEFT | Keys.SHOT, ChimeraState.Punch)]
    public void KangarooMotionWalkingRequiresAnAcceptedDirectionBeforeButtons(Keys keys, ChimeraState phase)
    {
        var (armor, visit) = PrepareKangarooMotion(ChimeraState.Walking, Direction.LEFT);
        var before = armor.Origin;
        visit(keys, keys, Direction.DOWN);
        Assert.Equal(phase, armor.Phase);
        Assert.Equal(keys.HasRight() ? Direction.RIGHT : Direction.LEFT, armor.Direction);
        Assert.Equal(before, armor.Origin);
        Assert.Equal(1, armor.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void KangarooMotionLandingTurnsInPlaceThenSteersUntilTheTerminalVisit()
    {
        var (armor, visit) = PrepareKangarooMotion(ChimeraState.Landing, Direction.LEFT);
        var before = armor.Origin;
        visit(Keys.RIGHT, Keys.RIGHT, Direction.NONE); // Entry supplies support.
        Assert.Equal(Direction.RIGHT, armor.Direction);
        Assert.Equal(before, armor.Origin);
        for (int t = 2; t <= 14; t++)
        {
            visit(Keys.RIGHT, Keys.NONE, Direction.DOWN);
            Assert.Equal(ChimeraState.Landing, armor.Phase);
            Assert.Equal(before.X + FixedSingle.FromSubpixels((t - 1) * 304), armor.Origin.X);
            Assert.Equal(t == 14 ? 5 : 4, armor.CurrentAnimation.CurrentFrame);
        }
        before = armor.Origin;
        visit(Keys.LEFT | Keys.SHOT, Keys.LEFT | Keys.SHOT, Direction.NONE);
        Assert.Equal(ChimeraState.Idle, armor.Phase);
        Assert.Equal(Direction.RIGHT, armor.Direction);
        Assert.Equal(before, armor.Origin);
        Assert.Equal(5, armor.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(Keys.SHOT | Keys.UP | Keys.JUMP, ChimeraState.AirPunch)]
    [InlineData(Keys.UP | Keys.JUMP, ChimeraState.Dismounting)]
    public void KangarooMotionTakeoffRetainsFirstIntegrationOnEarlyExit(Keys buttons, ChimeraState action)
    {
        var (armor, visit) = PrepareKangarooMotion();
        visit(Keys.DASH, Keys.DASH, Direction.DOWN);
        visit(Keys.JUMP, Keys.JUMP, Direction.DOWN);
        for (int t = 0; t < 8; t++) visit(Keys.NONE, Keys.NONE, Direction.NONE);
        var before = armor.Origin;
        visit(buttons, buttons, Direction.NONE);
        Assert.Equal(action, armor.Phase);
        Assert.Equal(before + new Vector(4, 0), armor.Origin);
        Assert.Equal(new Vector(4, FixedSingle.FromSubpixels(-1363)), armor.Velocity);
        Assert.Equal(6, armor.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void KangarooMotionLeftDashAndFirstRightReversalUseIndependentVelocities()
    {
        var (armor, visit) = PrepareKangarooMotion(ChimeraState.Idle, Direction.LEFT);
        visit(Keys.DASH, Keys.DASH, Direction.DOWN);
        visit(Keys.JUMP, Keys.JUMP, Direction.DOWN);
        for (int t = 0; t < 8; t++) visit(Keys.NONE, Keys.NONE, Direction.NONE);
        var before = armor.Origin;
        visit(Keys.RIGHT, Keys.RIGHT, Direction.NONE);
        Assert.Equal(Direction.RIGHT, armor.Direction);
        Assert.Equal(before.X - 4, armor.Origin.X);
        Assert.Equal((FixedSingle)0, armor.Velocity.X);
        visit(Keys.RIGHT, Keys.NONE, Direction.NONE);
        Assert.Equal(before.X, armor.Origin.X);
        Assert.Equal((FixedSingle)4, armor.Velocity.X);
    }
}
