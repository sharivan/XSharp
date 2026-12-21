using System.Globalization;
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class ArmorAirDashTests
{
    internal static Vector Velocity(int x, int y)
    {
        return new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(-y));
    }

    [Fact]
    public void SourceTracesPinMovementStoredVelocityEarlyReleaseAndRecovery()
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x2-air-dash.csv"))
            .Skip(1).Select(line => line.Split(',')).GroupBy(row => row[0]);
        int compared = 0;
        foreach (var group in rows.Where(group => group.Key != "no-boots"))
        {
            var trace = group.ToArray();
            var initial = trace.Single(row => row[1] == "13");
            int N(string[] row, int index) => int.Parse(row[index], CultureInfo.InvariantCulture);
            var control = new ArmorAirDashControl();
            Assert.True(control.TryBegin(new(OriginalGame.X2), FixedSingle.FromSubpixels(N(initial, 11)), true,
                Velocity(N(initial, 9), N(initial, 10))));
            var position = new Vector(FixedSingle.FromSubpixels(N(initial, 7)), FixedSingle.FromSubpixels(N(initial, 8)));
            foreach (var row in trace.Where(row => N(row, 1) >= 14))
            {
                Assert.Equal(0, N(row, 3)); // This source window has no skipped simulation updates.
                int buttons = N(row, 4);
                control.Advance((buttons & 2) != 0, false, (buttons & 8) != 0, false, 0.25, 6);
                position += control.Motion;
                Assert.Equal(N(row, 5), control.NativeState);
                Assert.Equal(N(row, 6), control.NativeSubstate);
                Assert.Equal(N(row, 12), control.Snapshot.Timer);
                Assert.Equal(Velocity(N(row, 9), N(row, 10)), control.Velocity);
                Assert.Equal(new Vector(FixedSingle.FromSubpixels(N(row, 7)), FixedSingle.FromSubpixels(N(row, 8))), position);
                compared++;
                // Save and resume at every update, including the dash/recovery boundary.
                var restored = new ArmorAirDashControl();
                restored.Restore(control.Snapshot);
                control = restored;
                if (!control.Active)
                    break;
            }
        }
        Assert.Equal(63, compared);
    }

    [Fact]
    public void DashJumpLatchAndMissingBootsRejectAnotherAirDash()
    {
        var c = new ArmorAirDashControl();
        Assert.False(c.TryBegin(null!, 1, true, default));
        Assert.False(c.TryBegin(new(OriginalGame.X1), 1, true, default));
        Assert.False(c.TryBegin(new(OriginalGame.X2), ArmorAirDashControl.Speed, true, default));
        Assert.True(c.TryBegin(new(OriginalGame.X2), 1, false, Velocity(0, 851)));
        c.Advance(true, false, false, false, 0.25, 6);
        Assert.Equal(-ArmorAirDashControl.Speed, c.Motion.X);
        Assert.Equal((FixedSingle) 0, c.Motion.Y);
        Assert.Equal(FixedSingle.FromSubpixels(173), c.Velocity.Y);
        c.Advance(true, true, true, false, 0.25, 6);
        Assert.Equal(Vector.NULL_VECTOR, c.Motion);
        Assert.Equal(ArmorAirDashPhase.Recovery, c.Phase);
        c.Advance(true, false, true, false, 0.25, 6);
        Assert.False(c.Active);
        Assert.Equal(Vector.NULL_VECTOR, c.Motion);
        c.Cancel();
        Assert.Equal(default, c.Snapshot);
        Assert.Throws<ArgumentException>(() => c.Restore(new(ArmorAirDashPhase.Dash, true, true, 17, 0, default, default)));
    }

    [Fact]
    public void X3OriginalTracesMatchHorizontalVerticalAndChipReuseWindows()
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x3-air-dash.csv"))
            .Skip(1).Select(line => line.Split(',')).GroupBy(row => row[0]);
        int compared = 0, starts = 0, rejections = 0;
        int N(string[] row, int index) => int.Parse(row[index], CultureInfo.InvariantCulture);
        foreach (var group in rows.Where(group => group.Key != "no-boots"))
        {
            var trace = group.ToArray();
            var control = new ArmorAirDashControl();
            var boots = new ArmorPartEquipment(OriginalGame.X3, group.Key.StartsWith("chip-"));
            var position = Vector.NULL_VECTOR;
            for (int i = 1; i < trace.Length; i++)
            {
                var row = trace[i];
                var before = trace[i - 1];
                int pad = N(row, 4);
                bool pressed = (pad & 2) != 0 && (N(before, 4) & 2) == 0;
                if (!control.Active && pressed && N(before, 5) is 6 or 8)
                {
                    bool accepted = control.TryBegin(boots, FixedSingle.FromSubpixels(N(before, 11)), true,
                        Velocity(N(before, 9), N(before, 10)), (pad & 4) != 0);
                    if (accepted)
                    {
                        starts++;
                        position = new(FixedSingle.FromSubpixels(N(before, 7)), FixedSingle.FromSubpixels(N(before, 8)));
                    }
                    else
                    {
                        rejections++;
                        Assert.DoesNotContain(N(row, 5), new[] { 84, 104 });
                    }
                }
                if (!control.Active)
                    continue;
                Assert.Equal(0, N(row, 3));
                control.Advance((pad & 2) != 0, false, (pad & 8) != 0, (N(before, 13) & 1) != 0, 0.25, 6, (N(before, 13) & 8) != 0);
                position += control.Motion;
                Assert.Equal(N(row, 5), control.NativeState);
                Assert.Equal(N(row, 6), control.NativeSubstate);
                Assert.Equal(N(row, 12), control.Snapshot.Timer);
                Assert.Equal((N(row, 15) & 1) != 0, control.ExtraDashReady);
                Assert.Equal(Velocity(N(row, 9), N(row, 10)), control.Velocity);
                Assert.Equal(new Vector(FixedSingle.FromSubpixels(N(row, 7)), FixedSingle.FromSubpixels(N(row, 8))), position);
                if (control.Upward && N(row, 5) == 104)
                    Assert.Equal(N(row, 16), control.UpwardAnimationFlags);
                compared++;
                var copy = new ArmorAirDashControl();
                copy.Restore(control.Snapshot);
                control = copy;
            }
        }
        Assert.Equal(9, starts);
        Assert.Equal(1, rejections);
        Assert.Equal(249, compared);
    }

    [Fact]
    public void X3ChipBudgetIsConsumedBeforeObstructionAndOnlySupportResetsIt()
    {
        var c = new ArmorAirDashControl();
        var boots = new ArmorPartEquipment(OriginalGame.X3, true);
        Assert.False(c.TryBegin(boots, ArmorAirDashControl.Speed, true, default, admissionBlocked: true));
        Assert.False(c.ExtraDashReady);
        c.Cancel();
        Assert.False(c.ExtraDashReady);
        Assert.False(c.TryBegin(boots, ArmorAirDashControl.Speed, true, default));
        c.ResetUsage();
        Assert.True(c.ExtraDashReady);
        Assert.True(c.TryBegin(boots, ArmorAirDashControl.Speed, true, default, upward: true));
        Assert.False(c.ExtraDashReady);
        int sounds = 0;
        for (int i = 0; i < 33; i++)
        {
            c.Advance(true, false, false, false, 0.25, 6);
            if (c.SoundRequested)
                sounds++;
        }
        Assert.Equal(2, sounds);
        Assert.Equal(ArmorAirDashPhase.Recovery, c.Phase);
        c.Cancel(resetBudget: true);
        Assert.True(c.ExtraDashReady);
    }
}

public sealed partial class LadderGapPhysicsTests
{
    private void PrepareX2Boots(string profile = "x2")
    {
        var manager = new DemoGameManager("air-dash", new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.PlayerProfile = PlayerProfile.FromName(profile);
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X2));
    }

    [Theory]
    [InlineData("custom")]
    [InlineData("x1")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void RealPlayerAirDashFreezesHeightRetainsVelocityAndLeavesItsOwnRecovery(string profile)
    {
        PrepareX2Boots(profile);
        var player = CapturePlayer();
        player.ApplyConsolePhysics(engine.PlayerPhysics);
        player.Origin = (128, 160);
        player.ClearFloorContact();
        player.Fall();
        player.Velocity = ArmorAirDashTests.Velocity(0, 851);
        player.Direction = Direction.RIGHT;
        Vector origin = player.Origin;
        for (int i = 0; i < 17; i++)
        {
            player.Tick(Keys.DASH);
            Assert.Equal(origin + new Vector((i + 1) * ArmorAirDashControl.Speed, 0), player.Origin);
            Assert.Equal(FixedSingle.FromSubpixels(173), player.Velocity.Y);
        }
        Assert.True(player.RecoveringAirDash);
        Assert.False(player.AirDashing);
        for (int i = 1; i <= 7; i++)
        {
            player.Tick(Keys.NONE);
            Assert.Equal(origin.Y + FixedSingle.FromSubpixels(64 * i * (i + 1) / 2), player.Origin.Y);
            Assert.Equal(FixedSingle.FromSubpixels(64 * i), player.Velocity.Y);
        }
        var before = player.Origin;
        player.Tick(Keys.NONE);
        Assert.Equal(before, player.Origin);
        Assert.False(player.RecoveringAirDash);
        player.Tick(Keys.NONE);
        Assert.True(player.Origin.Y > before.Y);
    }

    [Theory]
    [InlineData("x3", 2)]
    [InlineData("x3", 5)]
    [InlineData("x3", 10)]
    [InlineData("x2", 5)]
    public void HorizontalDashDoesNotRenderThePreviousFallOverTheArmor(string profile, int fallingTicks)
    {
        PrepareX2Boots(profile);
        if (profile == "x3")
            engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
        var player = CapturePlayer();
        player.ApplyConsolePhysics(engine.PlayerPhysics);
        player.Origin = (128, 110);
        player.ClearFloorContact();
        player.Fall();
        player.Direction = Direction.RIGHT;
        for (int i = 0; i < fallingTicks; i++) player.Tick(Keys.NONE);
        Assert.NotNull(player.AirPresentation);
        for (int i = 0; i < 17; i++)
        {
            player.Tick(Keys.DASH);
            Assert.True(player.AirDashing || player.RecoveringAirDash);
            Assert.Null(player.AirPresentation);
            Assert.Equal(i < 3 ? "PreDashing" : "Dashing", player.HorizontalDashSequence);
        }
        for (int i = 0; i < 8; i++)
        {
            player.Tick(Keys.DASH);
            Assert.Null(player.AirPresentation);
            Assert.Equal("PostDashing", player.HorizontalDashSequence);
        }
        player.Tick(Keys.NONE);
        Assert.Null(player.HorizontalDashSequence);
        Assert.NotNull(player.AirPresentation);
    }

    [Fact]
    public void AirDashRuntimeSnapshotUsesRawScalarsAndOlderStatesClearTheController()
    {
        PrepareX2Boots();
        var player = CapturePlayer();
        player.ClearFloorContact();
        player.Fall();
        player.Origin = (128, 160);
        Set("player", engine.Entities.GetReferenceTo<XSharp.Engine.Entities.Player>(player));
        player.Tick(Keys.DASH);
        var expected = player.ArmorAirDashState;
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var capture = typeof(BaseEngine).GetMethod("CapturePlayerArmorRuntime", flags)!;
        var restore = typeof(BaseEngine).GetMethod("RestorePlayerArmorRuntime", flags)!;
        string json = (string) capture.Invoke(engine, null)!;
        using var document = JsonDocument.Parse(json);
        Assert.True(document.RootElement.TryGetProperty("Vx", out _));
        player.Tick(Keys.NONE);
        restore.Invoke(engine, [json]);
        Assert.Equal(expected, player.ArmorAirDashState);
        restore.Invoke(engine, [null]);
        Assert.Equal(default, player.ArmorAirDashState);
        Assert.Null(capture.Invoke(engine, null));
    }

    [Theory]
    [InlineData("custom")]
    [InlineData("x1")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void X3BootsUpwardDashAndChipWorkInEveryBasePlayerProfile(string profile)
    {
        PrepareX2Boots(profile);
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3, true));
        var player = CapturePlayer();
        player.ApplyConsolePhysics(engine.PlayerPhysics);
        player.Origin = (128, 400);
        player.ClearFloorContact();
        player.Fall();
        player.Direction = Direction.RIGHT;
        player.Velocity = (1, -3);
        var origin = player.Origin;
        for (int i = 0; i < 33; i++)
        {
            player.Tick(Keys.DASH | Keys.UP);
            int traveled = System.Math.Min(i + 1, 21) * 120 + System.Math.Max(0, i + 1 - 21) * 1280;
            Assert.Equal(origin - new Vector(0, FixedSingle.FromSubpixels(traveled)), player.Origin);
            Assert.Equal((FixedSingle) 1, player.Velocity.X);
            var before = player.ArmorAirDashState;
            Assert.True(player.TryGetNativeArmorPose(out var pose));
            Assert.Equal(new NativeArmorPose(OriginalGame.X3, true, (byte) (22 + before.AnimationEntry)), pose);
            Assert.True(NativeArmorPoseAtlas.Poses.ContainsKey(pose));
            Assert.Equal(before, player.ArmorAirDashState);
        }
        Assert.True(player.RecoveringAirDash);
        Assert.True(player.TryGetNativeArmorPose(out _)); // Retain the terminal dash pose on dispatcher exit.
        player.Tick(Keys.NONE);
        Assert.False(player.TryGetNativeArmorPose(out _));
        for (int i = 1; i < 8; i++)
            player.Tick(Keys.NONE);
        Assert.False(player.RecoveringAirDash);
        // The first air dash leaves +5C=0375. The chip admits exactly one more.
        player.Tick(Keys.DASH | Keys.UP);
        Assert.True(player.AirDashing);
        Assert.False(player.ArmorAirDashState.ExtraReady);
        Set("player", engine.Entities.GetReferenceTo<XSharp.Engine.Entities.Player>(player));
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        string json = (string) typeof(BaseEngine).GetMethod("CapturePlayerArmorRuntime", flags)!.Invoke(engine, null)!;
        var state = player.ArmorAirDashState;
        player.Tick(Keys.NONE);
        typeof(BaseEngine).GetMethod("RestorePlayerArmorRuntime", flags)!.Invoke(engine, [json]);
        Assert.Equal(state, player.ArmorAirDashState);
        Assert.True(player.ArmorAirDashState.Upward);
        Assert.Equal(OriginalGame.X3, player.ArmorAirDashState.Game);
    }
}
