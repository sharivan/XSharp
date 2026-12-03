using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, false)] [InlineData(true, false)] [InlineData(true, true)]
    public void ConsoleSnapshotDoesNotTurnTemporaryInvincibilityIntoPermanentGod(bool cheats, bool god)
    {
        var player = CapturePlayer();
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var c = ConsoleForTest();
        if (cheats) Execute(c, "sv_cheats 1");
        if (god) Execute(c, "sv_god 1");
        player.MakeInvincible(60, true);
        var timer = typeof(Sprite).GetField("invincibilityFrameCounter", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var duration = typeof(Sprite).GetField("invincibilityFrames", BindingFlags.Instance | BindingFlags.NonPublic)!;
        timer.SetValue(player, 17);
        Assert.Equal(god, c.Variables["sv_god"].Bool);

        string state = (string)typeof(BaseEngine).GetMethod("CaptureConsoleSnapshot", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null)!;
        engine.PlayerGodMode = !god;
        // Engine deserialization has already restored the player's fields by
        // the time this registry component is restored. Do not write them again.
        typeof(BaseEngine).GetMethod("RestoreConsoleSnapshot", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, [state]);
        Assert.True(player.Invincible);
        Assert.Equal(60, duration.GetValue(player));
        Assert.Equal(17, timer.GetValue(player));
        Assert.Equal(god ? "1" : "0", c.Variables["sv_god"].StoredValue);
        Assert.Equal(god, c.Variables["sv_god"].Bool);
        Assert.Equal(god, player.GodMode);
        Assert.Equal(cheats, c.Cheats);
        player.Invincible = false;
        typeof(BaseEngine).GetMethod("ApplyPlayerConsoleSettings", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null);
        Assert.False(player.Invincible);
        Assert.Equal(god, player.GodMode);
    }
}
