using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

/// <summary>Playable route, distinct from the calibrated comparisons in the
/// individual room tests. After loading, the only input to the stage is the pad.</summary>
[Collection("Engine singleton")]
public sealed class X3IntroCourseTests
{
    [MacRoomFact]
    public void ARenderedImpactCannotLeaveItsLastOffsetOnLaterUndrawnRoomVisits()
    {
        foreach (bool renderEveryFrame in new[] { true, false })
        {
            using var stage = new PackagedStage(false, keepFrames: true, nativeCameraBounds: true) { IncludePlayerBanks = true };
            stage.LoadX3(0, 2);
            for (int i = 0; i < 435; i++) stage.Tick();

            var game = stage.Game;
            var anchor = game.Camera.LeftTop;
            game.BeginX3ImpactShake(horizontal: true, duration: 10);
            game.BeginX3ImpactShake(horizontal: false, duration: 6);
            var previous = Vector.NULL_VECTOR;
            for (int i = 0; i < 12; i++)
            {
                // Publish a nonzero pulse in both runs. An undrawn step keeps
                // the preceding foreground for the next room's controller pass.
                bool draw = renderEveryFrame || i == 2;
                if (draw) stage.TickAndRender(Keys.NONE);
                else stage.Tick();

                var live = new Vector(i is 0 or 2 or 4 or 6 ? 3 : 0, i is 0 or 2 ? 3 : 0);
                Assert.Equal(anchor, game.Camera.LeftTop);
                Assert.Equal(anchor + live, game.ObserveForegroundScroll());
                Assert.Equal(anchor + (draw ? live : previous), game.WorldCameraLeftTop);
                Assert.Equal(i < 8, game.X3HorizontalImpactActive);
                previous = live;
            }
        }
    }

    [MacRoomFact]
    public void BothAllocatorsCanCompleteTheIntroFromTheFlight() => PlayFrom(0);

    [MacRoomFact]
    public void BothAllocatorsCanCompleteTheIntroFromTheFirstCheckpoint() => PlayFrom(1);

    private static void PlayFrom(ushort checkpoint)
    {
        foreach (bool originalSlots in new[] { true, false })
        {
            using var stage = new PackagedStage(originalSlots, nativeCameraBounds: true) { IncludePlayerBanks = true };
            int tick = 0;
            if (checkpoint == 0)
                X3MacStageTests.Arrival(stage);
            else
            {
                stage.LoadX3(0, checkpoint);
                while (tick < 500 && stage.Game.Player is not { Alive: true, InputLocked: false, PlayerSpawning: false })
                {
                    stage.Tick();
                    tick++;
                }
                Assert.True(tick < 500);
            }

            var player = stage.Game.Player;
            for (int step = 0; step < 4500 && !player.PlayingX3Zero; step++, tick++)
                stage.Tick(ReachMac(player, step));
            Assert.True(player.PlayingX3Zero && player.InputLocked);
            Assert.Equal(28, (int)player.Health);
            int turn = -1;
            for (int age = 1; age < 4000 && player.Origin.X < 6150; age++, tick++)
                stage.Tick(Climb(player, tick, age, ref turn));
            Assert.True(player.PlayingX3Zero && player.CrossingBossDoor);
            Rescue(stage);
            EnterArena(stage);
            DefeatMaoh(stage);
        }
    }

    // Pause above each shaft, descend, then turn back under the ledge.
    private static Keys ReachMac(Player player, int step)
    {
        int x = player.Origin.X.Floor(), y = player.Origin.Y.Floor();
        if (player.InputLocked && x > 4300) return Keys.SHOT;
        if (x is >= 3495 and < 3510 && y < 1312 || x is >= 4295 and < 4310 && y < 1568)
            return Keys.DOWN;

        bool turn = y is >= 1312 and < 1410 && x is > 3383 and < 3560 || y is >= 1568 and < 1650 && x > 4176;
        var buttons = turn ? Keys.LEFT : x < 4460 ? Keys.RIGHT : Keys.NONE;
        bool jump = (x is > 2810 and < 3344 or > 3600 and < 3740) && (step + 19) % 51 < 21
                 || x is >= 3817 and < 3876;
        bool hop = x < 3730 || x is > 3890 and < 4210 && y < 1568;
        if (!turn && (hop && player.Landed && (step + 4) % 6 < 2 || jump)) buttons |= Keys.JUMP;
        if (x < 4350 && y < 1568 && (step + 2) % 16 < 7) buttons |= Keys.SHOT;
        if (x > 4350 && y > 1650 && (step + 2) % 8 < 4) buttons |= Keys.DASH;
        return buttons;
    }

    private static Keys Climb(Player player, int tick, int age, ref int turn)
    {
        int x = player.Origin.X.Floor(), y = player.Origin.Y.Floor();
        if (age <= 260) return age <= 160 || age is 185 or 210 ? Keys.SHOT : Keys.NONE;
        if (turn < 0 && x >= 5536) turn = tick;
        int step = tick - turn;
        var buttons = age <= 280 ? Keys.NONE : Keys.RIGHT;
        if (turn >= 0)
        {
            // Dash from the right wall, grab the ladder and cross the gap.
            if (step >= 89) buttons = Keys.LEFT;
            if (step % 28 < 25) buttons |= Keys.JUMP;
            if (step is >= 82 and < 108) buttons |= Keys.DASH;
            if (step > 95 && x < 5500) buttons = x > 5435 ? Keys.LEFT : x < 5428 ? Keys.RIGHT : Keys.UP;
            if (y <= 1383 || y < 1520 && x > 5500)
            {
                buttons = Keys.RIGHT;
                if (x is >= 5656 and < 5800 && y > 1290) buttons |= Keys.DASH;
                if (x is >= 5688 and < 5800 && y > 1290) buttons |= Keys.JUMP;
                if (x is >= 5812 and < 5826 && y > 595 && step % 27 < 25) buttons |= Keys.JUMP;
                if (x >= 5900 && tick % 18 < 7) buttons |= Keys.SHOT;
            }
        }
        if (x < 5500 && y >= 1650 && tick % 14 < 6) buttons |= Keys.SHOT;
        return buttons;
    }

    private static void Rescue(PackagedStage stage)
    {
        var game = stage.Game;
        var player = game.Player;
        for (int i = 0; i < 400 && player.InputLocked; i++) stage.Tick(Keys.SHOT);
        var scene = Assert.Single(game.Entities.OfType<X3RescueScene>(), e => e.Alive);
        var mac = Assert.IsType<X3MacArena>(scene.Fighter);
        var hanger = Assert.IsType<Hangerter>(scene.Holder);
        Assert.True(mac.Active && scene.BlocksRoomDoor);
        Assert.Equal(new Vector(6144, 512), game.WorldCameraLeftTop);
        Assert.Equal(new Vector(6320, 671), mac.Origin.RoundToFloor());
        Assert.Equal(32, (int)mac.Health);
        for (int age = 0; age < 1600 && mac.Alive; age++)
        {
            int x = player.Origin.X.Floor();
            var buttons = age % 13 < 5 ? Keys.SHOT : Keys.NONE;
            if (mac.Health > 0 && mac.Origin.X < x + 44) buttons |= Keys.RIGHT;
            if (mac.Health > 0 && x >= 6310) buttons |= Keys.LEFT;
            stage.Tick(buttons);
        }
        Assert.False(mac.Alive);
        Assert.True(scene.BlocksRoomDoor && hanger.Alive && player.PlayingX3Zero);
        Assert.Equal(5, (int)hanger.Health);
        bool hit = false, spoke = false;
        for (int age = 0; age < 500 && hanger.Alive; age++)
        {
            int y = player.Origin.Y.Floor();
            var buttons = Keys.RIGHT;
            if (age > 44 && age % 27 < 25 && y > 564) buttons |= Keys.JUMP;
            if (y < 585 && age % 12 < 5) buttons |= Keys.SHOT;
            stage.Tick(buttons);
            hit |= hanger.Health == 2;
        }
        Assert.True(hit && !hanger.Alive);
        for (int i = 0; i < 850 && (player.PlayingX3Zero || player.InputLocked); i++)
        {
            stage.Tick(Keys.SHOT);
            spoke |= game.Entities.OfType<X3CapsuleDialogueHUD>().Any(h => h.Alive && h.InitialMessageId == 0x3B);
        }
        Assert.True(spoke && !scene.BlocksRoomDoor);
        Assert.False(player.PlayingX3Zero || player.InputLocked);
        Assert.Equal(16, (int)player.Health);
    }

    private static void EnterArena(PackagedStage stage)
    {
        var game = stage.Game;
        var player = game.Player;
        for (int i = 0; i < 1200 && !game.BossBattle; i++)
        {
            var buttons = player.InputLocked ? Keys.SHOT : Keys.RIGHT;
            if (!player.InputLocked && player.Origin.X.Floor() is >= 6554 and <= 6698 && i % 25 < 23)
                buttons |= Keys.JUMP;
            stage.Tick(buttons);
        }
        Assert.True(game.BossIntroducing && player.InputLocked);
        Assert.Equal(2, game.CurrentCheckpoint.Point);
        var boss = Assert.Single(game.Entities.OfType<Maoh>());
        int entrance = player.Origin.X.Floor();
        bool rose = false;
        for (int i = 0; i < 650 && (game.BossIntroducing || player.InputLocked); i++)
        {
            stage.Tick();
            if (boss.Control.State != MaohControl.Phase.Rising) continue;
            Assert.True(player.InputLocked && player.Origin.X.Floor() >= MaohControl.Home - 2);
            rose = true;
        }
        Assert.True(rose && entrance < player.Origin.X && game.BossBattle && !game.BossIntroducing);
        Assert.True(boss.HealthHUD.Visible && !player.InputLocked);
        Assert.Equal(32, (int)boss.Health);
    }

    private static void DefeatMaoh(PackagedStage stage)
    {
        var game = stage.Game;
        var player = game.Player;
        var boss = Assert.Single(game.Entities.OfType<Maoh>());
        bool hitBeforeFirstJump = false;
        for (int i = 0; i < 4000 && !boss.Exploding; i++)
        {
            // The seed is free. After an opening hit move to the left platform
            // earlier. For a long fight jump right across the broken floor.
            if (i < 30 && player.Health < 16) hitBeforeFirstJump = true;
            int pass = i < 2583 ? i : i - 2553;
            var keys = pass < 2546
                ? MaohStageTests.Pilot(1035 + pass, player.Origin.X.Floor())
                : pass < 2578 ? Keys.RIGHT | Keys.JUMP : Keys.RIGHT;
            if (hitBeforeFirstJump && i >= 735)
                keys = MaohStageTests.Pilot(2601 + i - 735, player.Origin.X.Floor());
            stage.Tick(keys);
            Assert.True(player.Alive && !player.Dying);
        }
        Assert.True(boss.Exploding);
        bool victory = false, teleport = false, fade = false;
        for (int i = 0; i < 2000 && game.Player == player; i++)
        {
            stage.Tick(i is > 894 and <= 1369 ? Keys.SHOT : Keys.NONE);
            victory |= player.VictoryTimer > 0;
            teleport |= player.Teleporting;
            fade |= game.FadingControl.Fading;
        }
        Assert.True(victory && teleport && fade);
        Assert.NotSame(player, game.Player);
    }
}
