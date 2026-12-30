using Moq;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2FortressVictoryTests
{
    private sealed class Hit(byte column) : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X2;
        public byte NativeWeaponIndex => column;
    }

    // Physical input from the checkpoint. Inject damage at the native receiver
    // and let the ordinary stage clock run the actors, window and music channel.
    [Theory]
    [InlineData(9, 2, 0x29, 0x39, 63, 57, 470)]
    [InlineData(10, 1, 0x29, 0x3A, 62, 48, 351)]
    [InlineData(11, 2, 0x22, 0x38, 32, 38, 258)]
    public void FromLastCheckpointThroughDefeatTextAndFade(int level, ushort point, byte cue,
        byte message, int request, int textTicks, int ink)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        List<byte> music = [];
        game.NativeMusicRequested += (_, command) => music.Add(command);
        stage.LoadX2(level, point);
        var boss = Assert.Single(game.Entities.OfType<Boss>());
        var player = game.Player;
        for (int i = 0; i < 1400 && (boss.Health != 32 || player.InputLocked); i++)
        {
            // Jump from the lip onto the moving platforms before the tank camera gate.
            int x = player.Origin.X.Floor();
            var input = level != 10 || x < 2635 ? Keys.RIGHT :
                x < 2645 ? Keys.RIGHT | Keys.DASH :
                x < 2823 ? Keys.RIGHT | Keys.DASH | Keys.JUMP : Keys.NONE;
            stage.Tick(input);
        }
        Assert.True(player.Alive && player.Health > 0 && !player.InputLocked);
        Assert.Equal(32, boss.Health);
        Assert.Equal(new byte[] { cue, 0x26, 0x1B }, music);

        // The headless stage omits optional music assets. Connect its last
        // real request to a silent stream on the normal music channel.
        var channel = game.GetSoundChannelByIndex(3);
        using var battle = new PrecachedSound($"Native/X2/Music/{music[^1]:X2}", "silent",
            Mock.Of<IWaveStream>(s => s.SampleRate == 32000 && s.BlockAlign == 4 && s.Length == 8192));
        channel.Play(battle);
        player.Invincible = true;
        if (boss is SergesTank tank)
            ExposePilot(stage, tank);
        if (boss is Violen violen)
        {
            for (int i = 0; i < 100 && violen.Control.Receiver != 0x1F; i++) stage.Tick();
            Assert.Equal(0x1F, violen.Control.Receiver);
        }
        boss.Health = 1;
        new Hit(0) { Alive = true }.Hurt(boss, 1);
        stage.Tick();
        Assert.Equal(0, boss.Health);

        // $02:E7B4. On the last visit the busy bit is clear but the HUD
        // still owns its slot. Hold START through the player's real pad.
        int close = request + 140 + textTicks;
        for (int i = 1; i <= close; i++)
        {
            Assert.False(boss.Exploding);
            Assert.True(player.InputLocked && channel.Playing);
            Assert.Equal(1f, channel.TransitionGain);
            var hud = game.Entities.OfType<X2CapsuleDialogueHUD>().SingleOrDefault();
            if (i < request)
                Assert.Null(hud);
            else
            {
                Assert.NotNull(hud);
                Assert.Equal(message, hud.InitialMessageId);
                Assert.Equal(i < close, hud.DialogueSignals.Printing);
                if (i == request + 106) CheckText(game, hud, ink);
            }
            Keys input = i >= request + 45 ? Keys.START : Keys.NONE;
            if (i == request + 105)
                stage.TickAndRender(input);
            else
                stage.Tick(input);
        }
        Assert.Empty(game.Entities.OfType<X2CapsuleDialogueHUD>());

        // $2A:BFE7 sends F6/03 61 updates before registration. The
        // sequencer finishes the fade during the opening bursts.
        for (int i = 0; i < 180 && !boss.Exploding; i++) stage.Tick();
        Assert.True(boss.Exploding);
        Assert.Equal(0, boss.ExplodingFrameCounter);
        Assert.Equal(53 / 256f, channel.TransitionGain);
        for (int i = 1; i <= 100; i++)
        {
            stage.Tick();
            Assert.Equal(boss.StageMusicGain, channel.TransitionGain);
            Assert.Equal(i < 21, channel.TransitionGain > 0);
        }
        Assert.True(player.Alive && player.Health > 0);
    }

    private static void ExposePilot(PackagedStage stage, SergesTank tank)
    {
        var cannons = stage.Game.Entities.OfType<SergesTankPart>()
            .Where(p => p.Kind == SergesTankPartKind.Cannon).OrderBy(p => p.Ordinal).ToArray();
        Assert.Equal(4, cannons.Length);
        foreach (var gun in cannons)
        {
            new Hit(26) { Alive = true }.Hurt(gun, 1);
            Assert.Equal(0, gun.Health);
            for (int i = 0; i < 66; i++) stage.Tick();
        }
        for (int i = 0; i < 320 && !tank.AcceptShots; i++) stage.Tick();
        Assert.Equal(SergesTankPhase.Exposed, tank.Control.Phase);
    }

    private static void CheckText(BaseEngine game, X2CapsuleDialogueHUD hud, int ink)
    {
        Assert.True(hud.Visible && hud.TextState.HasValue);
        var page = Assert.IsType<LevelReaderTests.MemoryTexture>(hud.SpriteSheet.GetFrame(0).Texture);
        Assert.Single(Mock.Get(game).Invocations, call =>
            call.Method.Name == nameof(BaseEngine.RenderSprite) && ReferenceEquals(call.Arguments[0], page));
        int pixels = 0;
        for (int y = 0; y < 224; y++)
        for (int x = 0; x < 256; x++)
            if (BitConverter.ToUInt32(page.Bytes, y * page.Pitch + x * 4) == 0xFFEFEFEF) pixels++;
        Assert.Equal(ink, pixels);
    }
}
