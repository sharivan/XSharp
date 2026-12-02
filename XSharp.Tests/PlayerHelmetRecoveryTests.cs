using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private void PrepareHelmetFlashResources()
    {
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var sheets = (List<SpriteSheet>) typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>) typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        var sheet = new Sheet();
        var sequence = sheet.AddFrameSquence("Flash");
        for (int i = 0; i < 21; i++)
            sequence.AddFrame(new XSharp.Math.Fixed.Geometry.Box(-31, -31, 64, 64), XSharp.Math.Fixed.Geometry.Box.EMPTY_BOX);
        names["X3 Helmet Recovery"] = sheets.Count;
        sheets.Add(sheet);
        var actions = (Dictionary<string, PrecacheAction>) typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        actions[typeof(X3HelmetRecoveryFlashEffect).AssemblyQualifiedName!] = new PrecacheAction(typeof(X3HelmetRecoveryFlashEffect)) { Called = true };
    }
    [Theory]
    [InlineData("custom")]
    [InlineData("x1")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void EquippedHeadChipHealsWithoutFreezeThenFillsReservesUsingX3SoundEvenWithMixedProfiles(string profile)
    {
        PrepareHelmetFlashResources();
        engine.PlayerProfile = PlayerProfile.FromName(profile);
        engine.CommonAudio = CommonAudioProfile.X1;
        var manager = new CampaignGameManager("helmet", [new LevelDefinition("stage", () => new MemoryStream())], "stage");
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.EquipArmor(ArmorParts.Helmet, new(OriginalGame.X3, true));
        engine.HealthCapacity = 28;
        var player = CapturePlayer();
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        player.Health = 27;
        manager.TryCollect(PersistentItemKind.SubTank, "first");
        manager.Context.SubTankEnergy["first"] = 13;
        manager.TryCollect(PersistentItemKind.SubTank, "second");
        manager.Context.SubTankEnergy.Remove("second");
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        player.PushKeys(Keys.NONE);
        for (int i = 0; i < 307; i++)
            player.AdvanceHelmetRecovery();
        Assert.Equal(27, player.Health.Floor());
        Assert.Empty(cues);
        player.AdvanceHelmetRecovery();
        Assert.Equal(28, player.Health.Floor());
        for (int i = 0; i < 180; i++)
            player.AdvanceHelmetRecovery();
        Assert.Equal(14, manager.Context.GetSubTankEnergy("first"));
        Assert.Equal(0, manager.Context.GetSubTankEnergy("second"));
        for (int i = 0; i < 180; i++)
            player.AdvanceHelmetRecovery();
        Assert.Equal(1, manager.Context.GetSubTankEnergy("second"));
        Assert.Equal(3, cues.Count);
        Assert.All(cues, cue => { Assert.Equal(OriginalGame.X3, cue.Game); Assert.Equal(0x16, cue.Command); });
        Assert.False(engine.Freezing);
        Assert.False(engine.Paused);
        engine.EquipArmor(ArmorParts.Helmet, new(OriginalGame.X3));
        Assert.Equal(default, player.HelmetRecoveryState);
        for (int i = 0; i < 500; i++)
            player.AdvanceHelmetRecovery();
        Assert.Equal(3, cues.Count);
    }

    [Fact]
    public void PausePreservesTheClockButHeldInputStillResetsItWhenControlsAreLocked()
    {
        var manager = new DemoGameManager("helmet", new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.EquipArmor(ArmorParts.Helmet, new(OriginalGame.X3, true));
        var player = CapturePlayer();
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        player.PushKeys(Keys.NONE);
        player.AdvanceHelmetRecovery();
        var expected = player.HelmetRecoveryState;
        Set("paused", true);
        player.AdvanceHelmetRecovery();
        Assert.Equal(expected, player.HelmetRecoveryState);
        Set("paused", false);
        player.PushKeys(Keys.UP);
        player.InputLocked = true;
        player.AdvanceHelmetRecovery();
        Assert.Equal(default, player.HelmetRecoveryState);
    }

    [Fact]
    public void HelmetClockRoundTripsAndOldOrInvalidExtensionsAreHandledWithoutPartialMutation()
    {
        var manager = new DemoGameManager("helmet", new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.EquipArmor(ArmorParts.Helmet, new(OriginalGame.X3, true));
        var player = CapturePlayer();
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        player.PushKeys(Keys.NONE);
        player.AdvanceHelmetRecovery();
        var expected = player.HelmetRecoveryState;
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var capture = typeof(BaseEngine).GetMethod("CapturePlayerArmorRuntime", flags)!;
        var restore = typeof(BaseEngine).GetMethod("RestorePlayerArmorRuntime", flags)!;
        string json = (string) capture.Invoke(engine, null)!;
        player.AdvanceHelmetRecovery();
        restore.Invoke(engine, [json]);
        Assert.Equal(expected, player.HelmetRecoveryState);
        string corrupt = json.Replace("\"Helmet\":{\"Initialized\":true,\"Remaining\":307}", "\"Helmet\":{\"Initialized\":true,\"Remaining\":999}");
        Assert.NotEqual(json, corrupt);
        Assert.IsType<InvalidDataException>(Assert.Throws<TargetInvocationException>(() => restore.Invoke(engine, [corrupt])).InnerException);
        Assert.Equal(expected, player.HelmetRecoveryState);
        restore.Invoke(engine, ["{}"]);
        Assert.Equal(default, player.HelmetRecoveryState);
        restore.Invoke(engine, [null]);
        Assert.Null(capture.Invoke(engine, null));
    }
}
