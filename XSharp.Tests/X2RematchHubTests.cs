using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using XSharp.Bosses.X2;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2RematchHubTests
{
    // The CPU fixture in test_x2_rematch_continuation.py plays the final
    // battle. Here we isolate the same completion notification and explicitly
    // match its incoming clock and seed before the first hub visit.
    private static CampaignContext ReturnFromOstrich(PackagedStage stage, byte clock)
    {
        stage.LoadX2(12, 1, levelTest: false);
        return LastReturn(stage, clock);
    }

    private static CampaignContext LastReturn(PackagedStage stage, byte clock, int? spares = null)
    {
        var game = stage.Game;
        for (int i = 0; i < 330; i++) stage.Tick();
        var campaign = Assert.IsType<CampaignContext>(game.GameManager.Context);
        campaign.NativeStageVariant = 3;
        game.X2RematchMask = 0xBF;
        Assert.True(game.TryReloadRoom(8));
        for (int i = 0; i < 800; i++)
        {
            stage.Tick();
            if (game.Boss is X2Maverick { Health: var hp } && hp == 32 && !game.Player.InputLocked) break;
        }
        var boss = Assert.IsType<OverdriveOstrich>(game.Boss);
        Assert.False(game.Player.InputLocked);
        game.Player.Invincible = true;
        for (int i = 0; i < 256 && (byte)(game.FrameCounter + 1) != clock; i++) stage.Tick();
        if (spares.HasValue) game.Player.Lives = spares.Value;
        typeof(Boss).GetMethod("NotifyDefeated", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(boss, null);
        Assert.Equal(0xBF, game.X2RematchMask);
        stage.Tick();
        Assert.Equal(1, game.CurrentCheckpoint.Point);
        Assert.Equal(0xFF, game.X2RematchMask);
        Assert.Equal(clock, (byte)ILogicClockSource.GetTick(game.Camera));
        game.RNG.UpdateSeed(clock == 108 ? (ushort)0xFFA7 : (ushort)0x9459);
        return campaign;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EighthClearWaitsForThePasswordThenRequiresANewMapConfirmation(bool selected)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var game = stage.Game;
        if (!selected)
            stage.LoadX2(12, 1, levelTest: false);
        else
        {
            var bytes = X2SelectedStageTests.Progress();
            bytes[0x1FAE - X2StageProgress.Address] = 3;
            for (int i = 0; i < 8; i++)
                bytes[0x1FBB - X2StageProgress.Address + i * 2] = 0x40;
            var entry = X2SelectedStageTests.Select(bytes, moveLeft: false).PrepareStage(X2SelectedStageTests.LevelDirectory());
            Assert.Equal(12, entry.Handoff.Stage);
            Assert.Equal(0, entry.Handoff.Checkpoint);
            stage.MountData(OriginalGame.X2);
            game.PlayerProfile = PlayerProfile.X2;
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(game, entry.CreateCampaign("last"));
            game.LoadLevel(entry.Level, entry.Handoff.Checkpoint);
        }
        var campaign = LastReturn(stage, 108, selected ? 0 : 5);
        var before = game.Player;
        if (selected)
        {
            campaign.WeaponEnergy[BaseEngine.CrystalHunterWeaponId] = 37;
            campaign.ZeroParts = X2ZeroParts.All;
        }
        var commands = new List<byte>();
        game.NativeMusicRequested += (g, command) => { if (g == OriginalGame.X2) commands.Add(command); };
        for (int t = 0; t <= 398; t++)
            stage.Tick(before.EncounterHeld ? Keys.START : Keys.NONE);
        Assert.False(before.Visible);
        Assert.Equal(0xBE5D, game.RNG.Value);
        for (int t = 0; t < 240; t++)
            stage.Tick(Keys.RIGHT);
        Assert.Null(game.Player);
        Assert.False(game.Stage.Gameplay.Active);
        Assert.Equal(0xFF, campaign.X2RematchMask);
        Assert.Equal(0x3B98, game.RNG.Value);
        var menu = Assert.IsType<X2StageReturnHUD>(game.RematchMenu).Screen;
        Assert.True(menu.AcceptsInput);
        Assert.Equal(selected ? X2RematchReturn.Display(0x42, 0x80, false, new(128, 128, 128), 0x3B98) :
            "7561385435248281", menu.Password);
        Assert.Equal([0x1E], commands);
        // Held confirmation clears the password but cannot select a stage.
        for (int t = 0; t < (selected ? 122 : 240); t++)
            stage.Tick(Keys.START);
        Assert.Null(game.Player);
        Assert.Equal([0x1E, 0x23], commands);
        Assert.Equal(10, menu.Selector!.Phase);
        if (!selected)
        {
            // An edge during map travel only brings it to the endpoint.
            stage.Tick();
            stage.Tick(Keys.JUMP);
            Assert.Equal(10, menu.Selector.Phase);
            Assert.Equal(0xFF, menu.Selector.Map.Latch);
            stage.Tick();
        }
        stage.Tick(Keys.JUMP);
        Assert.Equal(12, menu.Selector.Phase);
        for (int t = 0; t < 49; t++)
            stage.Tick();
        Assert.Same(campaign, game.GameManager.Context);
        Assert.Equal(5, game.CurrentStage);
        Assert.Equal(0, game.CurrentCheckpoint.Point);
        Assert.Equal(4, campaign.NativeStageVariant);
        Assert.Equal(0xFF, campaign.X2RematchMask);
        Assert.True(game.Stage.Gameplay.Active);
        Assert.True(game.X2FinalStage);
        Assert.Equal(selected, game.X2RecoveredZero);
        Assert.Null(game.RematchMenu);
        Assert.Equal(new Vector(0, 272), game.Camera.LeftTop);
        if (selected)
        {
            Assert.Equal(8, campaign.WeaponEnergy.Count);
            Assert.All(campaign.WeaponEnergy.Values, energy => Assert.Equal(28 * 256, energy));
            Assert.Equal(3, ((X2StageCampaign)game.GameManager).Selection!.Progress[1]);
            Assert.True(game.GameManager.HasDefeatedAllMavericks(OriginalGame.X2));
        }

        // READY admits the first stationary beam visit at host update 272.
        for (int t = -272; t <= 71; t++)
        {
            stage.Tick(t >= 70 ? Keys.RIGHT : Keys.NONE);
            var player = game.Player;
            if (t is 0 or 1 or 2)
            {
                Assert.Equal(new Vector(128, t == 2 ? 280 : 272), player.Origin);
                Assert.Equal(t == 2 ? new Vector(0, 8) : Vector.NULL_VECTOR, player.Velocity);
            }
            if (t < 69) continue;
            Assert.Equal(t == 69 ? PlayerState.STAND : PlayerState.PRE_WALK, player.State);
            int dx = t == 71 ? 1 : 0;
            Assert.Equal(new Vector(128 + dx, 415), player.Origin);
            Assert.Equal(new Vector(dx, 0), player.Velocity);
            Assert.Equal(new Vector(dx, 280), game.Camera.LeftTop);
            Assert.Equal(selected ? 0 : 5, player.Lives);
        }
        Assert.Equal([0x1E, 0x23, 0x2B], commands);
    }

    [Fact]
    public void AuthoredMapTakesPriorityAfterTheDisplayAndUsesTheSameProgress()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        stage.MountData(OriginalGame.X2);
        game.PlayerProfile = PlayerProfile.X2;
        var hub = LevelDefinition.FromFile(Path.Combine(X2SelectedStageTests.LevelDirectory(), "12.xlevel"));
        var map = LevelDefinition.FromFile(Path.Combine(X2SelectedStageTests.LevelDirectory(), "07.xlevel"));
        var manager = new X2StageCampaign("authored", [hub, map], hub.Id) { StageSelectionLevelId = map.Id };
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(game, manager);
        game.LoadLevel(hub, 1);
        var campaign = LastReturn(stage, 108, 6);
        for (int t = 0; t < 520; t++)
            stage.Tick(game.Player is { EncounterHeld: true } ? Keys.START : Keys.NONE);
        var menu = Assert.IsType<X2StageReturnHUD>(game.RematchMenu);
        Assert.True(menu.Screen.AcceptsInput);
        Assert.Same(hub, game.CurrentLevelDefinition);
        stage.TickAndRender(Keys.NONE);
        Assert.True(Moq.Mock.Get(game).Invocations.Count(i => i.Method.Name == nameof(BaseEngine.FillRectangle)) >= 17);
        for (int t = 0; t < 34; t++)
        {
            stage.Tick(Keys.DASH);
            Assert.Same(hub, game.CurrentLevelDefinition);
            Assert.Null(menu.Screen.Selector);
        }
        stage.Tick();
        Assert.Same(map, game.CurrentLevelDefinition);
        Assert.Equal(7, game.CurrentStage);
        Assert.Equal(0, game.CurrentCheckpoint.Point);
        Assert.Same(campaign, game.GameManager.Context);
        Assert.True(campaign.CompletedStages.Contains(hub.Id));
        Assert.Equal(0, campaign.X2RematchMask);
        Assert.Equal(6, campaign.Lives);
        Assert.Null(game.RematchMenu);
    }

    [Theory]
    [InlineData(true, 108, Keys.START, 333, 187, "6FED538D9D9479BF94AD37605D2EC04EE7847EFC4C23BEE94A44F092AC7CC4B1")]
    [InlineData(false, 108, Keys.START, 333, 187, "461A3D6A2EE925069D24C274EBEC49BC37E2E270B6F42551EA5584119B739C32")]
    // B405 controls from the earlier transporter, with a different seed and phase.
    [InlineData(true, 139, Keys.START, 333, 187, "ABD822B491A54DF2775870748159DC7CAA60681564463051BA4939A280C85312")]
    [InlineData(true, 139, Keys.SHOT, 488, 264, "B89142DF271461D2A8B1C64381B10AB5A789100E10430187849F228BCB149645")]
    [InlineData(true, 139, Keys.NONE, 1102, 571, "5D92E3386B9C70F52D917C66AE4974FECC561E6CBA5A0C4629706D5BC24803D4")]
    public void EighthReturnHoldsXThroughTheLastGlyphAndContinuesTheStormThroughDeparture(
        bool limited, byte clock, Keys speed, int exit, int count, string digest)
    {
        using var stage = new PackagedStage(limited, nativeCameraBounds: true);
        var game = stage.Game;
        var campaign = ReturnFromOstrich(stage, clock);
        var player = game.Player;
        var seen = new HashSet<X2EnemyExplosion>();
        var births = new StringBuilder();
        int firstShake = clock == 108 ? 83 : 52;
        bool pinPulse = (clock + exit + 2) % 2 == 1;
        for (int t = 0; t <= exit + 65; t++)
        {
            if (clock == 139)
            {
                // Exercise the three separate text-task schedules measured by the CPU.
                var active = game.Entities.OfType<X2CapsuleDialogueHUD>().FirstOrDefault(e => e.Alive && !e.MarkedToRemove);
                if (active != null)
                    active.InputOverride = speed == Keys.NONE && active.TextState?.Phase == X3CapsuleDialogueTextControl.Phase.PageWait
                        ? Keys.SHOT : speed;
            }
            stage.Tick(clock == 108 && player.EncounterHeld ? Keys.START : Keys.NONE);
            int d = t - exit;
            if (t >= 24)
            {
                int age = (clock + t + 1) & 63;
                int pulse = t > firstShake && age < 63 && age % 2 == 1 ? 3 : 0;
                int offset = pinPulse && d >= 3 ? (d == 3 ? 2 : 3) : 0;
                Assert.Equal(784 + pulse + offset, game.Camera.EventScroll.Y.Floor());
            }
            Assert.False(game.Paused);
            Assert.Same(player, game.Player);
            Assert.Equal(0xFF, game.X2RematchMask);
            Assert.Equal(d >= 0 ? 4 : 3, campaign.NativeStageVariant);
            Assert.Equal(t >= 24 && d < 0, player.EncounterHeld);
            Assert.Equal(d >= 0, player.X2VictoryActive);
            Assert.NotEqual(PlayerState.VICTORY, player.State);
            if (t < 2) Assert.Equal(new Vector(512, 768), player.Origin);
            if (t == 2) Assert.Equal(new Vector(512, 776), player.Origin);
            if (t == 23) Assert.Equal(PlayerState.SPAWN, player.State);
            if (t >= 24 && d <= 44) Assert.Equal(new Vector(512, 943), player.Origin);
            if (t >= 24)
            {
                var gate = Assert.Single(game.Entities.OfType<X2RematchExit>());
                Assert.Equal(d < 0 ? X2RematchExit.Phase.Message : X2RematchExit.Phase.Complete, gate.Step);
            }
            var hud = game.Entities.OfType<X2CapsuleDialogueHUD>().SingleOrDefault(e => e.Alive && !e.MarkedToRemove);
            if (t == 117) Assert.Equal(X3CapsuleDialogueWindowControl.Phase.WaitForText, hud!.WindowState!.Value.Phase);
            if (d == -51) Assert.Equal(X3CapsuleDialogueTextControl.Phase.Finished, hud!.TextState!.Value.Phase);
            if (d == -50) Assert.Equal(X3CapsuleDialogueWindowControl.Phase.Closing, hud!.WindowState!.Value.Phase);
            if (d == -1) Assert.False(hud!.DialogueSignals.Printing);
            if (d >= 0) Assert.Null(hud);
            if (d == 36) Assert.Equal(PlayerState.PRE_TELEPORTING, player.State);
            if (d == 44) Assert.Equal(PlayerState.TELEPORTING, player.State);
            if (d == 45) Assert.Equal(FixedSingle.FromSubpixels(932 * 256 + 90), player.Origin.Y);
            if (d == 65) Assert.Equal(FixedSingle.FromSubpixels(719 * 256 + 98), player.Origin.Y);
            Assert.Equal(d < 65, player.Visible);
            var born = game.Entities.OfType<X2EnemyExplosion>().Where(e => seen.Add(e)).ToArray();
            if (t >= 25 && (clock + t + 1) % 2 == 0)
            {
                var burst = Assert.Single(born);
                if (t == 25) Assert.Equal(new Vector(486, 1021), burst.PixelOrigin);
                if (clock == 108 && t == 333) Assert.Equal(new Vector(469, 838), burst.PixelOrigin);
                if (clock == 108 && t == 397) Assert.Equal(new Vector(543, 861), burst.PixelOrigin);
                births.Append($"{t},{burst.PixelOrigin.X.Floor()},{burst.PixelOrigin.Y.Floor()}");
                if (limited) births.Append($",{burst.NativeSlotAddress}");
                births.Append('\n');
            }
            else Assert.Empty(born);
        }
        Assert.Equal(count, seen.Count);
        ushort finalSeed = game.RNG.Value;
        if (clock == 108) Assert.Equal(0xBE5D, finalSeed);
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(births.ToString()))));
        for (int i = 0; i < 5; i++)
        {
            stage.Tick();
            Assert.DoesNotContain(game.Entities.OfType<X2EnemyExplosion>(), e => !seen.Contains(e));
            Assert.Equal(finalSeed, game.RNG.Value);
        }
    }
}
