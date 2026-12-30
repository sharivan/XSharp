using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Flight = XSharp.Bosses.X2.OverdriveRocketControl.State;
using Ostrich = XSharp.Bosses.X2.OverdriveOstrichControl.State;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2OstrichShaftTests
{
    private static void Drive(PackagedStage stage, Keys input, int budget, Func<bool> reached)
    {
        for (int i = 0; i < budget && !reached(); i++)
            stage.Tick(input);
        Assert.True(reached(), $"Input {input}, position {stage.Game.Player?.Origin}, camera {stage.Game.Camera?.LeftTop}");
    }

    private static OverdriveRocket EnterShaft(PackagedStage stage)
    {
        stage.LoadX2(7, 2);
        var engine = stage.Game;
        for (int i = 0; i < 330; i++) stage.Tick();
        var camera = engine.Camera;
        var player = engine.Player;
        var rocket = Assert.Single(engine.Entities.OfType<OverdriveRocket>());
        Assert.False(rocket.Alive);

        // Start at the last door, past the $AB upload at the lower corridor.
        engine.ObjectTile = 11;
        engine.SetCameraConstraints((7296, 4992), Array.Empty<Vector>(),
            new CameraConstraintRequest(7168, 7424, 4864, 5088, CameraConstraintEdges.All));
        camera.FocusOn = null!;
        camera.StopMoving();
        player.Origin = (7376, 5040);
        player.Velocity = Vector.NULL_VECTOR;
        camera.SetOrigin((7296, 4992), false);
        camera.FocusOn = player;
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).RestartScan();
        engine.CompleteGameplaySpawns();
        Drive(stage, Keys.RIGHT, 120, () => player.CrossingBossDoor);
        Drive(stage, Keys.RIGHT, 500, () => player.Origin.X >= 7718 && player.Landed);
        Assert.False(player.CrossingBossDoor);
        Assert.Equal(Flight.WaitingForBoarding, rocket.Control.Mode);
        return rocket;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheShaftBlocksBothSidesAndTheNoseDoesNotLaunch(bool limited)
    {
        using var stage = new PackagedStage(limited, nativeCameraBounds: true);
        var rocket = EnterShaft(stage);
        var player = stage.Game.Player;
        foreach (var (dx, y, edge) in new[] { (-42, 5055, -38), (42, 5055, 38), (-26, 4950, -22), (26, 4950, 22) })
        {
            player.Origin = (7808 + dx, y);
            player.Velocity = Vector.NULL_VECTOR;
            for (int i = 0; i < 6; i++)
                stage.Tick(dx < 0 ? Keys.RIGHT : Keys.LEFT);
            Assert.Equal(edge, player.Origin.X.Floor() - 7808);
            Assert.True(dx < 0 ? player.BlockedRight : player.BlockedLeft);
            Assert.Equal(Flight.WaitingForBoarding, rocket.Control.Mode);
        }

        player.Origin = (7808, 4863);
        player.Velocity = Vector.NULL_VECTOR;
        for (int i = 0; i < 16; i++) stage.Tick();
        Assert.True(player.Landed);
        Assert.Equal(4871, player.Origin.Y.Floor());
        Assert.Equal(Flight.WaitingForBoarding, rocket.Control.Mode);
        Assert.False(player.InputLocked);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheFirstFallStartsTheEncounterAndDeathRetriesInTheArena(bool limited)
    {
        using var stage = new PackagedStage(limited, nativeCameraBounds: true);
        var rocket = EnterShaft(stage);
        var engine = stage.Game;
        var player = engine.Player;
        var camera = engine.Camera;
        var boss = Assert.Single(engine.Entities.OfType<OverdriveOstrich>());
        var control = rocket.Control;
        if (limited)
        {
            // Jump from the left shaft wall, then let go over the near shoulder.
            Drive(stage, Keys.LEFT | Keys.JUMP, 40, () => player.BlockedLeft && player.Origin.Y <= 5006);
            stage.Tick(Keys.LEFT);
            stage.Tick(Keys.LEFT);
            Drive(stage, Keys.LEFT | Keys.JUMP | Keys.DASH, 20, () => player.Velocity.X > 0);
            Drive(stage, Keys.RIGHT | Keys.JUMP, 60, () => player.Origin.X >= 7780);
        }
        else
        {
            // A fall onto the far shoulder must preserve the opposite screen offset.
            player.Origin = (7835, 4963);
            player.Velocity = Vector.NULL_VECTOR;
        }
        Drive(stage, Keys.NONE, 90, () => control.Mode == Flight.Countdown);
        Assert.Equal(limited ? Direction.RIGHT : Direction.LEFT, player.Direction);
        Assert.True(player.InputLocked);
        Assert.Equal(120, control.Timer);
        Assert.True(engine.TryUnlockWeapon(BaseEngine.CrystalHunterWeaponId));
        Assert.True(engine.TrySelectWeapon(BaseEngine.CrystalHunterWeaponId));
        var tip = Assert.Single(engine.Entities.OfType<OverdriveRocketNose>());
        int offset = player.Origin.X.Floor() - camera.Left.Floor();
        for (int tick = 1; tick < 695; tick++)
        {
            var before = player.PixelOrigin;
            stage.Tick();
            Assert.False(boss.Alive);
            if (tick == 120)
                Assert.Equal(BaseEngine.CrystalHunterWeaponId, engine.SelectedSpecialWeapon?.Id);
            if (tick == 121)
                Assert.Null(engine.SelectedSpecialWeapon);
            if (tick is >= 120 and <= 332)
            {
                bool firing = tick is >= 132 and <= 330;
                Assert.Equal(firing ? 1 : 0, player.shots);
                Assert.Equal(firing || tick == 331, player.Shooting);
                Assert.Equal(rocket.PixelOrigin.Y.Floor() - 18, player.PixelOrigin.Y.Floor());
                if (firing)
                {
                    // The standing muzzle hits the nose. A new slot is
                    // admitted before the previous impact is removed.
                    var shot = Assert.Single(engine.Entities.OfType<BusterLemon>(), s => s.Alive && !s.MarkedToRemove);
                    Assert.Equal(before + (limited ? 16 : -16, -3), shot.PixelOrigin);
                    int hits = (tick - 131) % 43;
                    Assert.Equal(127 - 3 * hits, tip.Health.Floor());
                    Assert.Equal(hits == 0 ? 6 : 8, (int)shot.X2OriginalState!.Value.Routine);
                    Assert.Equal("Shooting", player.CurrentAnimationName);
                }
            }
        }
        Assert.Equal(Flight.Whitening, control.Mode);
        Assert.Equal(2, engine.CurrentCheckpoint.Point);
        stage.Tick();
        Assert.Equal(Flight.Falling, control.Mode);
        Assert.Equal(1, engine.CurrentCheckpoint.Point);
        Assert.Equal(2, engine.Palette);
        Assert.Equal(new Vector(5984 + offset, 96), player.Origin);
        Assert.False(player.Static);
        Assert.False(player.InputLocked);
        var bounds = Assert.Single(engine.Entities.OfType<NativeCameraBoundsController>());
        Assert.Equal(6048, bounds.RequestedBounds.MinX);
        Assert.InRange(bounds.EffectiveBounds.MinX, 0, 6048);
        Assert.InRange(camera.Left.Floor(), 5976, 5992);

        // The next player pass used to clamp X back into the silo at 7688.
        stage.Tick();
        Assert.Equal(5984 + offset, player.Origin.X.Floor());
        Drive(stage, Keys.NONE, 180, () => boss.Alive);
        Assert.False(player.Landed);
        Assert.Equal(Ostrich.AwaitPlayer, boss.Control.Mode);
        Assert.Equal(1, engine.CurrentCheckpoint.Point);
        Drive(stage, Keys.NONE, 120, () => boss.Control.Mode == Ostrich.Approach);
        Assert.True(player.Landed);
        Assert.Equal(5984 + offset, player.Origin.X.Floor());
        Assert.Equal(new Vector(6048, 792), camera.LeftTop);
        Assert.Contains(engine.Entities.OfType<X2OstrichBands>(), b => b.Alive && b.ControlsBackground);
        Assert.Equal(3, engine.CurrentCheckpoint.Point);
        Drive(stage, Keys.NONE, 600, () => !player.InputLocked);
        Assert.True(engine.BossBattle);
        Assert.Equal(Flight.Finished, control.Mode);

        player.Die();
        Drive(stage, Keys.NONE, 650, () => engine.Player != player && engine.Player is { Alive: true, Landed: true });
        Assert.Equal(3, engine.CurrentCheckpoint.Point);
        Assert.Equal(6120, engine.Player.Origin.X.Floor());
        Assert.Equal(975, engine.Player.Origin.Y.Floor());
        Assert.Null(engine.Player.X2OstrichSkyScroll);
        Assert.DoesNotContain(engine.Entities.OfType<OverdriveRocket>(), r => r.Alive);
        Assert.Contains(engine.Entities.OfType<X2OstrichBands>(), b => b.Alive && b.ControlsBackground);
        Drive(stage, Keys.NONE, 100, () => engine.Boss is OverdriveOstrich { Control.Mode: Ostrich.Approach });
    }
}
