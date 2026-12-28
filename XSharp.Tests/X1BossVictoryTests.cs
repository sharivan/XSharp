using System.Globalization;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe X1VictoryPlayer()
    {
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        PutCommandPlayerOnFloor(player);
        return player;
    }

    // USA v1.0 $84:AA15 precedes the health test at $84:AA18. The host
    // keeps HP separately from the high bit of the native health byte.
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void X1VictoryRecordsTheClearButRequestsDepartureOnlyWithHealth(int hp)
    {
        var player = X1VictoryPlayer();
        var stage = new LevelDefinition("ice", () => new MemoryStream());
        var campaign = new CampaignGameManager("x1", [stage], stage.Id) { SourceGame = OriginalGame.X1 };
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort) 8);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelDefinition))!.SetValue(engine, stage);
        player.Health = hp;
        campaign.OnBossDefeated(engine, player);

        Assert.Contains(stage.Id, campaign.Context.CompletedStages);
        Assert.Contains(8, campaign.Context.DefeatedMavericks[OriginalGame.X1]);
        Assert.Equal(hp != 0, player.StageExitActive);
        Assert.Equal(hp == 0 ? Player.X1VictoryPhase.None : Player.X1VictoryPhase.Request, player.VictoryPhase);
        Assert.Null(engine.DelayedAction);
    }

    [Theory]
    [InlineData(0, 16, -1, "homing_torpedo", OriginalGame.X1, false)]
    [InlineData(1, 16, -1, "homing_torpedo", OriginalGame.X1, true)]
    [InlineData(1, 16, -1, "homing_torpedo", OriginalGame.X2, false)]
    [InlineData(8, 0, -1, "shotgun_ice", OriginalGame.X1, true)]
    [InlineData(8, 8, 7, "shotgun_ice", OriginalGame.X1, true)]
    [InlineData(9, 16, -1, "shotgun_ice", OriginalGame.X1, false)]
    public void X1VictorySetsOnlyTheNativeWeaponFlagBeforeDeparture(
        int stage, int hp, int existing, string id, OriginalGame source, bool owns)
    {
        var session = InventoryManager(demo: false).Context;
        engine.RegisterSpecialWeapon(new(id, "Test", 28, 1) { SourceGame = source }, _ => false);
        engine.RegisterSpecialWeapon(new("other", "Other", 28, 1), _ => false);
        Assert.True(engine.TryUnlockWeapon("other"));
        Assert.True(engine.TrySelectWeapon("other"));
        if (existing >= 0)
            session.WeaponEnergy[id] = existing;
        var player = X1VictoryPlayer();
        var boss = DefeatRoom(player);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)stage);
        player.Health = hp;
        var finish = typeof(BaseEngine).GetMethod("OnBossDefeated", BindingFlags.NonPublic | BindingFlags.Instance)!
            .CreateDelegate<XSharp.Engine.Entities.Enemies.Bosses.BossDefeatedEvent>(engine);
        finish(boss, player);

        Assert.Equal(owns, session.WeaponEnergy.ContainsKey(id));
        if (owns)
            Assert.Equal(System.Math.Max(existing, 0), session.WeaponEnergy[id]);
        Assert.Equal("other", session.SelectedWeaponId);
        Assert.Equal(hp > 0, player.StageExitActive);
    }

    // $81:8263 ignores a still-positive request once $1A is selected.
    // $81:8C47 tests the integer coordinate before moving, including at +/-2.
    [Theory]
    [InlineData(-2, 376, 376)]
    [InlineData(-1, 376, 0)]
    [InlineData(0, -376, 0)]
    [InlineData(1, -376, 0)]
    [InlineData(2, -376, -376)]
    public void X1VictoryRetainsItsSubstateWhenTheRequestPersists(int dx, int speed, int displacement)
    {
        var player = X1VictoryPlayer();
        player.Origin = (engine.Camera.Center.X + dx + FixedSingle.FromSubpixels(48), player.Origin.Y);
        var start = player.Origin;
        DefeatBoss(player);
        player.Tick(Keys.NONE);
        player.BeginX1Victory();
        player.Tick(Keys.NONE);
        Assert.Equal(Player.X1VictoryPhase.Walk, player.VictoryPhase);
        Assert.Equal(start, player.Origin);
        Assert.Equal(speed > 0 ? Direction.RIGHT : Direction.LEFT, player.Direction);
        Assert.Equal(FixedSingle.FromSubpixels(speed), player.ControllerVelocity.X);
        player.BeginX1Victory();
        player.Tick(Keys.NONE);
        Assert.Equal(displacement == 0 ? Player.X1VictoryPhase.Centered : Player.X1VictoryPhase.Walk, player.VictoryPhase);
        Assert.Equal(start.X + FixedSingle.FromSubpixels(displacement), player.Origin.X);
    }

    // USA v1.0 $81:96DC, $81:8BBC, $81:8C25. The request keeps the
    // incoming registers. The next visit loads $86:B9FF without motion.
    [Fact]
    public void X1VictoryRequestsBeforeFallingAndReinitializesOnceOnFloorContact()
    {
        var player = X1VictoryPlayer();
        player.Origin -= new Vector(0, 32);
        player.Fall();
        player.Velocity = (2, -1);
        var origin = player.Origin;
        DefeatBoss(player);
        Assert.Equal(Player.X1VictoryPhase.Request, player.VictoryPhase);

        player.Tick(Keys.NONE);
        Assert.Equal(Player.X1VictoryPhase.Initialize, player.VictoryPhase);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(new Vector(2, -1), player.ControllerVelocity);
        player.Tick(Keys.NONE);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.ControllerVelocity);

        for (int step = 1; step <= 2; step++)
        {
            player.Tick(Keys.NONE);
            Assert.Equal(Player.X1VictoryPhase.AwaitLanding, player.VictoryPhase);
            Assert.Equal(FixedSingle.FromSubpixels(64 * step), player.ControllerVelocity.Y);
            Assert.Equal(origin.Y + FixedSingle.FromSubpixels(step == 1 ? 64 : 192), player.Origin.Y);
        }
        for (int i = 0; i < 60 && !player.HasFloorContact; i++)
            player.Tick(Keys.NONE);
        Assert.True(player.HasFloorContact);
        Assert.Equal(origin.X, player.Origin.X);
        var landing = player.Origin;
        var speed = player.ControllerVelocity.Y;
        player.Tick(Keys.NONE);
        Assert.Equal(Player.X1VictoryPhase.Initialize, player.VictoryPhase);
        Assert.Equal(landing, player.Origin);
        player.Tick(Keys.NONE);
        Assert.Equal(Player.X1VictoryPhase.Walk, player.VictoryPhase);
        Assert.Equal(landing, player.Origin);
        Assert.Equal(speed, player.ControllerVelocity.Y);
        player.Tick(Keys.NONE);
        Assert.Equal(landing + new Vector(FixedSingle.FromSubpixels(376), 0), player.Origin);
    }

    // Penguin Fight, USA Rev 1. Translate the room once onto the fixture
    // floor. Then compare every visit through the upper viewport crossing.
    [Fact]
    public void X1VictoryPreservesThePenguinExitThroughTheCueHoldAndRise()
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X1", "penguin-fight.csv"))
            .Skip(1 + 2676).Take(472)
            .Select(line => line.Split(',').Take(14).Select(s => int.Parse(s, CultureInfo.InvariantCulture)).ToArray())
            .ToArray();
        Assert.Equal(472, rows.Length);
        var first = rows[0];
        var player = X1VictoryPlayer();
        var camera = engine.Camera;
        camera.SetOrigin(new Vector(camera.Center.X, camera.Width / 2 + player.Origin.Y.Floor()
            - (first[5] / 256 - first[13])), false);
        player.Origin = (camera.Center.X + FixedSingle.FromSubpixels(first[4] - (first[12] + 128) * 256), player.Origin.Y);
        var start = player.Origin;
        player.Velocity = (FixedSingle.FromSubpixels(first[6]), FixedSingle.FromSubpixels(-first[7]));
        player.BeginBossDefeatHold(true);
        DefeatBoss(player);
        var music = engine.GetSoundChannelByIndex(3);
        for (int i = 0; i < rows.Length; i++)
        {
            var row = rows[i];
            Assert.Equal(2676 + i, row[0]);
            Assert.Equal(0, row[1]);
            if (i != 0)
                player.Tick(Keys.LEFT);

            var phase = (row[8], row[9]) switch
            {
                (0x1E, 4) => Player.X1VictoryPhase.Request,
                (0x1A, 0) => Player.X1VictoryPhase.Initialize,
                (0x1A, 4) => Player.X1VictoryPhase.Walk,
                (0x1A, 6) => Player.X1VictoryPhase.Centered,
                (0x1A, 8) => Player.X1VictoryPhase.Wait,
                (0x1A, 10) => Player.X1VictoryPhase.Pose,
                (0x1A, 12) => Player.X1VictoryPhase.Depart,
                (0x1A, 14) => Player.X1VictoryPhase.Rise,
                (0x18, 0) => Player.X1VictoryPhase.Gone,
                _ => throw new InvalidDataException($"Unexpected Penguin action at {row[0]}")
            };
            Assert.Equal(phase, player.VictoryPhase);
            Assert.Equal(row[0] is >= 2682 and < 2698, player.WaitingForX1VictoryCue);
            Assert.Equal(start.X + FixedSingle.FromSubpixels(row[4] - first[4]), player.Origin.X);
            Assert.Equal(start.Y + FixedSingle.FromSubpixels(row[5] - first[5]), player.Origin.Y);
            Assert.Equal(FixedSingle.FromSubpixels(row[6]), player.ControllerVelocity.X);
            Assert.Equal(FixedSingle.FromSubpixels(-row[7]), player.ControllerVelocity.Y);
            Assert.Equal(row[0] < 2682 ? 0L : 1L, music.PlaybackRevision);
            if (phase is Player.X1VictoryPhase.Centered or Player.X1VictoryPhase.Wait)
                Assert.Equal(System.Math.Min(360, 3058 - row[0]), player.VictoryTimer);
        }
    }

    // Older snapshots stored the cue dispatch and its hold in Wait.
    [Theory]
    [InlineData(377, 1)]
    [InlineData(376, 0)]
    [InlineData(361, 0)]
    [InlineData(360, 0)]
    public void X1VictoryResumesOldWaitWithoutRepeatingTheCue(int remaining, int cues)
    {
        var player = X1VictoryPlayer();
        DefeatBoss(player);
        const BindingFlags fields = BindingFlags.NonPublic | BindingFlags.Instance;
        typeof(Player).GetField("victoryPhase", fields)!.SetValue(player, Player.X1VictoryPhase.Wait);
        typeof(Player).GetField("victoryTimer", fields)!.SetValue(player, remaining);
        for (int i = remaining; i > 0; i--)
        {
            Assert.Equal(Player.X1VictoryPhase.Wait, player.VictoryPhase);
            Assert.Equal(System.Math.Min(i, 360), player.VictoryTimer);
            Assert.Equal(i is >= 361 and <= 376, player.WaitingForX1VictoryCue);
            player.Tick(Keys.NONE);
        }
        Assert.Equal(Player.X1VictoryPhase.Pose, player.VictoryPhase);
        Assert.Equal((long) cues, engine.GetSoundChannelByIndex(3).PlaybackRevision);
    }
}
