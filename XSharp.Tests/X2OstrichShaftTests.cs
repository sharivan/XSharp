using System.IO;
using System.Security.Cryptography;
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
    [InlineData(false, 7781)]
    [InlineData(true, 7835)]
    public void BoardingReleasesTheFiringPoseWithoutChangingWeapon(bool special, int x)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var rocket = EnterShaft(stage);
        var game = stage.Game;
        var player = game.Player;
        if (special)
        {
            Assert.True(game.TryUnlockWeapon(BaseEngine.MagnetMineWeaponId));
            Assert.True(game.TrySelectWeapon(BaseEngine.MagnetMineWeaponId));
        }
        player.Origin = (x, 4963);
        player.Velocity = Vector.NULL_VECTOR;
        stage.Tick(Keys.SHOT);
        Assert.True(player.Shooting);
        Drive(stage, Keys.NONE, 15, () => rocket.Control.Mode == Flight.Countdown);
        for (int tick = 0; tick < 119; tick++)
        {
            stage.Tick();
            Assert.True(player.InputLocked);
            Assert.False(player.Shooting);
            Assert.Equal("Stand", player.CurrentAnimationName);
            Assert.Equal(special ? BaseEngine.MagnetMineWeaponId : null, game.SelectedSpecialWeapon?.Id);
        }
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
        var fractions = player.Origin - player.PixelOrigin;
        var impact = player.Velocity.YVector;
        Assert.True(impact.Y > 0);
        // $09CC at boarding on the checkpoint-two reference route.
        X2EnemyFactories.EnsureDispatcher(engine).AlignLogicClock(80);
        using var samples = new MemoryStream();
        using var capture = new BinaryWriter(samples);
        for (int tick = 1; tick < 695; tick++)
        {
            var before = player.PixelOrigin;
            stage.Tick();
            Assert.False(boss.Alive);
            Assert.Equal(impact, player.Velocity);
            if (tick == 1)
                Assert.True(player.Standing);
            if (tick >= 120)
            {
                // The two shoulder offsets share a vertical program. Compare
                // $09E0, $1E60, $1E7C and the live $00:E135 pulse every visit.
                var scroll = engine.ObserveForegroundScroll();
                Assert.Equal(scroll, camera.EventScroll);
                capture.Write((ushort)player.PixelOrigin.Y.Floor());
                capture.Write((ushort)scroll.Y.Floor());
                capture.Write((ushort)camera.PreviousScroll.Y.Floor());
                capture.Write((byte)rocket.CameraShakeOffset.Y.Floor());
                if (tick == 299)
                    Assert.Equal(-3, (player.PixelOrigin.Y - scroll.Y).Floor());
            }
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
        Assert.Equal("FA984D3AFD755B5DECB483218A86EC7149543B7E469B3B0C4838C688BBE154B7",
            Convert.ToHexString(SHA256.HashData(samples.ToArray())));
        Assert.Equal(Flight.Whitening, control.Mode);
        Assert.Equal(2, engine.CurrentCheckpoint.Point);
        stage.Tick();
        Assert.Equal(Flight.Falling, control.Mode);
        Assert.Equal(1, engine.CurrentCheckpoint.Point);
        Assert.Equal(2, engine.Palette);
        var arrival = new Vector(5984 + offset, 96) + fractions;
        Assert.Equal(arrival, player.Origin);
        Assert.Equal(impact, player.Velocity);
        Assert.False(player.Static);
        Assert.False(player.InputLocked);
        var bounds = Assert.Single(engine.Entities.OfType<NativeCameraBoundsController>());
        Assert.Equal(6048, bounds.RequestedBounds.MinX);
        Assert.InRange(bounds.EffectiveBounds.MinX, 0, 6048);
        Assert.InRange(camera.Left.Floor(), 5976, 5992);

        // A held pad used to let X jump and shoot behind the white screen,
        // overshoot the arena and miss the checkpoint-three encounter.
        var held = limited ? Keys.RIGHT | Keys.JUMP | Keys.DASH | Keys.SHOT : Keys.NONE;
        bool sawBoss = false;
        int distance = 0;
        for (int tick = 696; tick <= 861; tick++)
        {
            stage.Tick(held);
            Assert.Equal(arrival.X, player.Origin.X);
            Assert.Equal(0, player.shots);
            Assert.False(player.Shooting);
            if (tick <= 697)
            {
                Assert.True(player.Standing);
                Assert.Equal(impact, player.Velocity);
                Assert.Equal(arrival, player.Origin);
            }
            else if (!player.Landed)
            {
                int speed = (tick - 698) * 64;
                distance += System.Math.Min(1472, speed);
                Assert.Equal(arrival.Y + XSharp.Math.Fixed.FixedSingle.FromSubpixels(distance), player.Origin.Y);
                Assert.Equal(System.Math.Min(1408, speed), player.Velocity.Y.RawValue >> 8);
                Assert.True(player.Falling);
            }
            if (tick < 861)
                Assert.False(player.Landed);
            if (boss.Alive)
            {
                sawBoss = true;
                Assert.Equal(Ostrich.AwaitPlayer, boss.Control.Mode);
                Assert.Equal(1, engine.CurrentCheckpoint.Point);
            }
        }
        Assert.True(sawBoss);
        Assert.True(player.Landed);
        Assert.True(player.Falling);
        Assert.Equal(975 + fractions.Y, player.Origin.Y);
        Assert.Equal(1408, player.Velocity.Y.RawValue >> 8);
        Assert.Equal(11, engine.ObjectTile);
        stage.Tick(held);
        Assert.True(player.Standing);
        Assert.True(player.InputLocked);
        Assert.Equal(0, engine.ObjectTile);
        Assert.Equal(1, engine.CurrentCheckpoint.Point);
        Drive(stage, Keys.NONE, 120, () => boss.Control.Mode == Ostrich.Approach);
        Assert.True(player.Landed);
        Assert.Equal(5984 + offset, player.Origin.X.Floor());
        Assert.Equal(new Vector(6048, 792), camera.LeftTop);
        Assert.Contains(engine.Entities.OfType<X2OstrichBands>(), b => b.Alive && b.ControlsBackground);
        Assert.Equal(3, engine.CurrentCheckpoint.Point);
        Assert.Equal(0, engine.ObjectTile);
        Assert.Equal(2, engine.Palette);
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
