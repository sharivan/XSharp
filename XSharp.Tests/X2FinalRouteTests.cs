using Moq;
using XSharp.Engine.Sound;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Phase = XSharp.Bosses.X2.X2FinalZeroControl.Phase;
using Neo = XSharp.Bosses.X2.X2NeoSigmaControl.Phase;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2FinalRouteTests
{

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ZeroSceneTakesOverFromAnActiveFiringPose(bool limited)
    {
        using var stage = new PackagedStage(limited, keepFrames: true);
        var game = stage.Game;
        stage.LoadX2(5, 0, levelTest: true, variant: StageVariant.X2Final);
        var actor = Assert.Single(game.Entities.OfType<X2FinalZero>());
        for (int t = 0; t < 370; t++) stage.Tick();
        var player = game.Player;
        player.Origin = (3410, 440);
        game.Camera.LeftTop = (3282, 272);
        for (int t = 0; t < 450; t++) stage.Tick();
        for (int t = 0; t < 450 && actor.Control.State == Phase.Waiting; t++)
            stage.Tick(Keys.RIGHT | (player.PixelOrigin.X >= 3640 ? Keys.SHOT : Keys.NONE));
        Assert.NotEqual(Phase.Waiting, actor.Control.State);
        Assert.True(player.Shooting, $"Entry {player.Origin} {player.CurrentAnimationName}");
        for (int i = 0; i < 90; i++)
        {
            stage.Tick(Keys.SHOT);
            if (actor.Control.State != Phase.Projection) continue;
            Assert.True(player.InputLocked);
            Assert.False(player.Shooting, $"During {player.Origin} {player.CurrentAnimationName}");
            Assert.DoesNotContain("Shoot", player.CurrentAnimationName);
        }
        Assert.True(player.Standing);
        Assert.False(player.Shooting);
        Assert.Equal("Stand", player.CurrentAnimationName);
        Assert.Equal((-376, 0), (player.Velocity.X.RawValue >> 8, player.Velocity.Y.RawValue >> 8));
    }

    // Keep the real channels and their stop/loop semantics. Supply silence
    // under the manifest names so this also runs without an audio package.
    private static void MountAudio(BaseEngine game)
    {
        const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        var playback = (NativeSoundPlayback)typeof(BaseEngine).GetField("nativeSoundPlayback", flags)!.GetValue(game)!;
        var contexts = (Dictionary<string, Dictionary<int, string>>)typeof(NativeSoundPlayback).GetField("contexts", flags)!.GetValue(playback)!;
        contexts["X2/Common"] = new();
        contexts["X2/Overlay-63"] = new();
        foreach (byte id in new byte[] { 0x04, 0x5B, 0x71, 0x73, 0x74, 0x75, 0x76, 0x77, 0x7A, 0x7B, 0x7C })
        {
            string context = id < 0x70 ? "Common" : "Overlay-63";
            contexts["X2/" + context].Add(id, Cache($"Native/X2/{context}/{id:X2}"));
        }
        foreach (byte id in new byte[] { 0x19, 0x21, 0x2D, 0x2E }) Cache($"Native/X2/Music/{id:X2}");

        string Cache(string name)
        {
            if (!game.precachedSoundsByName.ContainsKey(name))
            {
                var stream = Mock.Of<IWaveStream>(s => s.SampleRate == 32000 && s.BlockAlign == 4 && s.Length == 8192);
                game.precachedSoundsByName.Add(name, game.precachedSounds.Count);
                game.precachedSounds.Add(new PrecachedSound(name, name, stream));
            }
            return name;
        }
    }

    private static void OnlyTrack(BaseEngine game, string expected)
    {
        var music = game.GetSoundChannelByIndex(3);
        Assert.True(music.Playing);
        Assert.Contains("Native/X2/" + expected, music.Stream.Source.Names);
        for (int i = 0; i < 8; i++)
        {
            var channel = game.GetSoundChannelByIndex(i);
            if (i != 3 && channel.Playing) Assert.DoesNotContain("Native/X2/Common/5B", channel.Stream.Source.Names);
        }
    }

    [Fact]
    public void TheStandaloneSandboxWaitsForTheFirstDialogueAndForSigmaToLeave()
    {
        // The boss assembly is present even without the optional stage
        // banks. Keep the sandbox's unlimited pool and ordinary pad input.
        using var stage = new PackagedStage(false, keepFrames: true) { IncludeStageObject = _ => false };
        var game = stage.Game;
        stage.LoadX2(5, 0, levelTest: true, variant: StageVariant.X2Final);
        foreach (byte id in new byte[] { 0x14, 0x31, 0x32, 0x33, 0x34, 0x35, 0x36, 0x38, 0x39, 0x3A })
            Assert.True(X2CapsuleDialogueHUD.HasPreparedMessage(game, id), $"Message {id:X2}");
        var actor = Assert.Single(game.Entities.OfType<X2FinalZero>());
        for (int t = 0; t < 370; t++) stage.Tick();
        var player = game.Player;
        player.Origin = (3410, 440);
        game.Camera.LeftTop = (3282, 272);
        for (int t = 0; t < 450; t++) stage.Tick();
        for (int t = 0; t < 450 && actor.Control.State != Phase.Projection; t++)
            stage.Tick(actor.Control.State == Phase.Waiting ? Keys.RIGHT : Keys.NONE);
        Assert.Equal(Phase.Projection, actor.Control.State);
        for (int t = 5; t <= 921; t++)
        {
            var input = t >= 385 ? Keys.START : Keys.NONE;
            if (t == 480) stage.TickAndRender(input);
            else stage.Tick(input);
            if (t < 384) continue;
            var projection = game.Entities.OfType<X2FinalProjection>().SingleOrDefault(s => s.Alive && !s.MarkedToRemove);
            Assert.Equal(t < 735, projection != null);
            if (t < 707) Assert.Equal(431, projection!.PixelOrigin.Y.Floor());
            if (t == 707) Assert.Equal(427, projection!.PixelOrigin.Y.Floor());
            if (t == 734) Assert.Equal(218, projection!.PixelOrigin.Y.Floor());
            Assert.Equal(t < 921, player.InputLocked);
            if (t < 696)
            {
                var hud = Assert.Single(game.Entities.OfType<X2CapsuleDialogueHUD>());
                Assert.Equal(0x31, hud.InitialMessageId);
                Assert.Equal(t < 695, hud.DialogueSignals.Printing);
                if (t == 480)
                {
                    var page = Assert.IsType<LevelReaderTests.MemoryTexture>(hud.SpriteSheet.GetFrame(0).Texture);
                    Assert.Single(Mock.Get(game).Invocations, call =>
                        call.Method.Name == nameof(BaseEngine.RenderSprite) && ReferenceEquals(call.Arguments[0], page));
                    int ink = 0;
                    for (int y = 0; y < 224; y++)
                    for (int x = 0; x < 256; x++)
                        if (BitConverter.ToUInt32(page.Bytes, y * page.Pitch + x * 4) == 0xFFF7EFCE) ink++;
                    Assert.Equal(175, ink);
                }
            }
            Assert.Equal(t < 696 ? Phase.Speech : t < 797 ? Phase.Withdrawal :
                t < 921 ? Phase.Gauge : Phase.Fight, actor.Control.State);
            if (t < 857) Assert.Equal(0, actor.Control.Health);
            if (t == 857) Assert.Equal(1, actor.Control.Health);
        }
        Assert.Equal(32, actor.Control.Health);
    }

    [Fact]
    public void OrdinaryStageStillPlacesTheSwordAndCentipede()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX2(5, 0, levelTest: true);
        var actors = stage.Game.Entities;
        Assert.Single(actors.OfType<ChopRegister>());
        Assert.Single(actors.OfType<MagnaCentipede>());
        Assert.Empty(actors.OfType<X2FinalZero>());
        Assert.Empty(actors.OfType<X2NeoSigma>());
    }

    [Theory]
    [InlineData(false, false, 0, 0, 113)]
    [InlineData(true, false, 0, 0, 188)]
    [InlineData(false, true, 0, 0, 113)]
    [InlineData(false, false, 0, 1, 114)]
    [InlineData(true, false, 0, 1, 189)]
    [InlineData(false, false, 5, 0, 118)]
    [InlineData(true, false, 8, 0, 196)]
    public void BothRoutesResolveTheTwoLowerEncounters(bool recovered, bool escape, int wait, int delay, int firstClock)
    {
        using var stage = new PackagedStage(true, keepFrames: recovered, nativeCameraBounds: true);
        var (commands, requests) = RunZero(stage, recovered, wait, ((recovered ? 3 : 7) + wait) & 15);
        var player = stage.Game.Player;
        player.GodMode = false;
        // A neutral visit after Zero flips emission parity independently of
        // the sword strike. Waits of five and eight before Zero also exercise
        // the B409 burst phases at the start of the same route.
        for (int i = 0; i < delay; i++) stage.Tick();
        for (int i = 0; i < 54; i++) stage.Tick(Keys.RIGHT);
        var virus = ReachLowerRoom(stage, recovered, commands);
        RunVirus(stage, virus, recovered, commands, escape, firstClock);
        Assert.DoesNotContain(requests, r => r.Command == 0x63 && r.Source == typeof(X2NeoSigma).FullName);
        if (recovered)
            Assert.Equal(new byte[] { 0x75, 0x75, 0x76 }, requests.Where(r => r.Source == typeof(X2FinalShot).FullName).Select(r => r.Command));
        else
        {
            var theme = Assert.Single(requests, r => r.Command == 0x5B);
            Assert.Equal(3, theme.ChannelIndex);
            Assert.True(theme.Loop);
        }
        Assert.All(requests.Where(r => r.Command >= 0x70 && r.Action is "Zero" or "Sigma"),
            r => Assert.Equal("Overlay-63", r.Context));
    }

    [Theory]
    // Delay the walk without overriding the running clock. The first two
    // cases enter at the $09CC residues of the two B409 CPU runs. The
    // others exercise the creation and last eligible visits of $3F/06.
    [InlineData(true, 8, 11)]
    [InlineData(false, 5, 12)]
    [InlineData(true, 13, 0)]
    [InlineData(true, 3, 6)]
    [InlineData(true, 2, 5)]
    public void FloorBurstsFollowTheClockAtTheSwordStrike(bool recovered, int wait, int hitPhase)
    {
        using var stage = new PackagedStage(true, keepFrames: recovered, nativeCameraBounds: true);
        RunZero(stage, recovered, wait, hitPhase);
    }

    private static (List<byte>, List<NativeSoundRequest>) RunZero(
        PackagedStage stage, bool recovered, int wait, int hitPhase)
    {
        var game = stage.Game;
        var commands = new List<byte>();
        game.NativeMusicRequested += (g, command) => { if (g == OriginalGame.X2) commands.Add(command); };
        stage.LoadX2(5, 0, levelTest: !recovered, variant: StageVariant.X2Final);
        MountAudio(game);
        var requests = new List<NativeSoundRequest>();
        game.NativeSoundRequested += requests.Add;
        if (recovered) ((CampaignContext)game.GameManager.Context).ZeroParts = X2ZeroParts.All;
        Assert.Equal(recovered, game.X2RecoveredZero);
        Assert.Empty(game.Entities.OfType<ChopRegister>());
        Assert.Empty(game.Entities.OfType<MagnaCentipede>());
        var actor = Assert.Single(game.Entities.OfType<X2FinalZero>());
        for (int i = 0; i < 370; i++) stage.Tick();

        // Approach the event after letting the preceding camera locks settle.
        var player = game.Player;
        player.Origin = (3410, 440);
        game.Camera.LeftTop = (3282, 272);
        for (int i = 0; i < 450 + wait; i++) stage.Tick();
        Assert.Equal(Phase.Waiting, actor.Control.State);
        Assert.False(player.InputLocked);

        var seen = new Dictionary<Phase, int>();
        var messages = new List<byte>();
        var volley = new List<int>();
        var bursts = new HashSet<X2EnemyExplosion>();
        var lower = new List<int>();
        var upper = new List<int>();
        for (int t = 0; t < 5000 && actor.Control.State != Phase.Done; t++)
        {
            foreach (var hud in game.Entities.OfType<X2CapsuleDialogueHUD>())
            {
                if (!messages.Contains(hud.InitialMessageId)) messages.Add(hud.InitialMessageId);
                hud.InputOverride = Keys.START;
            }
            if (actor.Control.State == Phase.Fight && actor.Control.Flash == 0)
                game.ShootCharged(player, actor.Origin);
            stage.Tick(actor.Control.State == Phase.Waiting ? Keys.RIGHT : Keys.NONE);
            if (actor.Control.State is Phase.Draw or Phase.Turn)
                foreach (var shot in game.Entities.OfType<X2FinalShot>())
                    if (shot.Spawning)
                    {
                        volley.Add(shot.Mode);
                        Assert.Equal("X2.Final.Zero.Shadow", shot.PaletteName);
                    }
            if (actor.Control.State is Phase.Apology or Phase.Cross or Phase.Aim && !recovered)
                OnlyTrack(game, "Common/5B");
            if (actor.Control.State is Phase.Strike or Phase.Debris or Phase.Farewell)
                OnlyTrack(game, "Music/19");
            if (actor.Control.State is Phase.Debris or Phase.Farewell)
            {
                if (!seen.TryGetValue(Phase.Debris, out int floorHit))
                {
                    floorHit = t;
                    Assert.Equal(hitPhase, (int)ILogicClockSource.GetTick(actor) & 15);
                }
                foreach (var item in game.Entities.OfType<X2EnemyExplosion>())
                {
                    if (!bursts.Add(item)) continue;
                    int x = item.PixelOrigin.X.Floor(), y = item.PixelOrigin.Y.Floor();
                    if (y >= 479)
                    {
                        Assert.Contains(x, new[] { 3690, 3722 });
                        Assert.Contains(y - (recovered ? 480 : 479), new[] { 0, 4, 16, 20 });
                        lower.Add(t - floorHit);
                    }
                    else
                    {
                        Assert.Contains(x, new[] { 3688, 3704, 3720, 3736 });
                        Assert.Contains(y, new[] { 437, 453 });
                        upper.Add(t - floorHit);
                    }
                }
            }
            if (!seen.TryAdd(actor.Control.State, t)) continue;
            switch (actor.Control.State)
            {
                case Phase.Speech:
                    Assert.True(player.InputLocked);
                    Assert.Equal(new Vector(3584, 272), game.Camera.LeftTop);
                    var sigma = Assert.Single(game.Entities.OfType<X2FinalProjection>().Where(item => item.Alive));
                    Assert.Equal((byte?)2, actor.ReleasedQueue);
                    Assert.Equal((byte?)4, sigma.ReleasedQueue);
                    Assert.True(actor.Priority > sigma.Priority);
                    Assert.Equal(recovered, actor.Control.Copy);
                    break;
                case Phase.Cut:
                case Phase.Withdrawal:
                    // $29:BA44 visits the actor before $02:E642 clears $1F3F.
                    Assert.Equal(312, t - seen[Phase.Speech]);
                    break;
                case Phase.Gauge:
                    Assert.Empty(game.Entities.OfType<X2FinalProjection>());
                    Assert.True(player.InputLocked);
                    break;
                case Phase.Fight:
                    Assert.Empty(game.Entities.OfType<X2FinalProjection>());
                    OnlyTrack(game, "Music/21");
                    Assert.False(recovered);
                    Assert.False(player.InputLocked);
                    Assert.Equal(32, actor.Health.Floor());
                    player.GodMode = true;
                    break;
                case Phase.Shattered:
                    Assert.Equal(1, actor.Control.Health);
                    break;
            }
        }
        Assert.Equal(Phase.Done, actor.Control.State);
        int fromProjection = seen[Phase.Projection] - 4;
        if (recovered)
        {
            Assert.Equal(716, seen[Phase.Break] - fromProjection);
            Assert.Equal(736, seen[Phase.Fragments] - fromProjection);
            Assert.Equal(784, seen[Phase.Chase] - fromProjection);
            Assert.Equal(895, seen[Phase.Greeting] - fromProjection);
            Assert.Equal(1441, seen[Phase.Explanation] - fromProjection);
            Assert.Equal(1819, seen[Phase.Debris] - fromProjection);
            Assert.Equal(2112, seen[Phase.Done] - fromProjection);
            Assert.Equal([2, 2, 4], volley);
        }
        else
        {
            Assert.Equal(921, seen[Phase.Fight] - fromProjection);
            Assert.Equal(428, seen[Phase.Cross] - seen[Phase.Apology]);
        }
        // $29:C37B includes the transition to Farewell. $3F/06 ends
        // earlier. With H & 15 == 3 its fourth boundary is H+61.
        Assert.Equal(61, seen[Phase.Farewell] - seen[Phase.Debris]);
        Assert.Equal(Enumerable.Range(1, 61).Where(k => ((hitPhase + k) & 7) == 0), lower);
        Assert.Equal(Enumerable.Range(0, 59).Where(k => ((hitPhase + k) & 15) == 0), upper);
        if (hitPhase is 11 or 12 or 7)
        {
            Assert.Equal(8, lower.Count);
            Assert.Equal(4, upper.Count);
        }
        if (hitPhase == 3)
        {
            Assert.Equal(8, lower.Count);
            Assert.Equal([13, 29, 45], upper);
            Assert.Equal(61, lower[^1]);
        }
        var hit = requests.Where(r => r.Source == typeof(X2FinalZero).FullName && r.Command is 0x20 or 0x21);
        Assert.Equal(Enumerable.Repeat((byte)0x20, recovered ? 0 : 31), hit.Select(r => r.Command));
        Assert.Equal(!recovered, seen.ContainsKey(Phase.Fight));
        Assert.Equal(!recovered, seen.ContainsKey(Phase.Shattered));
        Assert.Equal(recovered ? new byte[] { 0x31, 0x32, 0x33, 0x14 } : [0x31, 0x34, 0x14], messages);
        Assert.Equal(new byte[] { 0x2B, 0x21, 0x19 }, commands);
        Assert.False(player.InputLocked);
        Assert.Null(game.Boss);
        return (commands, requests);
    }

    private static X2SigmaVirus ReachLowerRoom(PackagedStage stage, bool recovered, List<byte> commands)
    {
        var game = stage.Game;
        var player = game.Player;
        var sigma = Assert.Single(game.Entities.OfType<X2NeoSigma>());
        var arrival = new Dictionary<Neo, int>();
        var loads = new List<int>();
        game.X2ObjectGraphicsRequested += (_, selector) => loads.Add(selector);
        var pairs = new List<int>();
        var speech = new HashSet<byte>();
        for (int t = 0; t < 1900 && sigma.Control.State != Neo.Fight; t++)
        {
            foreach (var hud in game.Entities.OfType<X2CapsuleDialogueHUD>())
            {
                speech.Add(hud.InitialMessageId);
                hud.InputOverride = Keys.START;
            }
            stage.Tick();
            if (sigma.Control.State == Neo.Project) pairs.Add(t);
            if (!arrival.TryAdd(sigma.Control.State, t)) continue;
            switch (sigma.Control.State)
            {
                case Neo.Descent:
                    Assert.False(player.Landed);
                    Assert.True(player.InputLocked);
                    Assert.False(sigma.Visible);
                    Assert.Equal((3712, 2048), (sigma.Control.X, sigma.Control.Y));
                    Assert.Equal(0, game.ForegroundPalette.GetColor(17).R);
                    break;
                case Neo.Settle:
                    Assert.True(player.Landed);
                    Assert.Equal(new Vector(3776, 3487), sigma.Origin);
                    foreach (var cell in X2HunterScene.FinalStage(10))
                        Assert.Same(game.ResolveLevelMap("ForegroundTilemap", cell.Map),
                            game.World.ForegroundLayout.GetMapFrom(cell.Position + Consts.WORLD_OFFSET));
                    break;
                case Neo.Walk:
                    Assert.Equal(31, t - arrival[Neo.Settle]);
                    break;
                case Neo.Project:
                    Assert.Equal(106, t - arrival[Neo.Pause]);
                    Assert.Equal(224, game.ForegroundPalette.GetColor(17).R);
                    Assert.Equal(128, game.ForegroundPalette.GetColor(81).R);
                    Assert.InRange(player.PixelOrigin.X.Floor(), 3631, 3633);
                    break;
                case Neo.Speak:
                    OnlyTrack(game, "Music/2D");
                    Assert.True(sigma.Visible);
                    Assert.True(player.InputLocked);
                    Assert.Equal(185, t - arrival[Neo.Project]);
                    break;
                case Neo.Laugh:
                    Assert.Equal(226, t - arrival[Neo.Message]);
                    break;
                case Neo.Gauge:
                    Assert.Equal(9, t - arrival[Neo.Claws]);
                    Assert.Equal(0, sigma.Health.Floor());
                    break;
                case Neo.Fight:
                    Assert.Equal(94, t - arrival[Neo.Gauge]);
                    break;
            }
        }
        Assert.Contains(15, loads);
        Assert.Equal(new[] { 0, 20, 39, 56, 72, 87, 101, 115, 128, 140, 152, 163, 174 },
            pairs.Select(t => t - arrival[Neo.Project]));
        Assert.Equal((byte)0x35, Assert.Single(speech));
        Assert.Equal(new byte[] { 0x2B, 0x21, 0x19, 0x2D }, commands);
        Assert.Equal(Neo.Fight, sigma.Control.State);
        Assert.Same(sigma, game.Boss);
        Assert.False(player.InputLocked);
        Assert.Equal(32, sigma.Health.Floor());
        return DefeatFirstForm(stage, sigma, recovered, commands, loads);
    }

    private static X2SigmaVirus DefeatFirstForm(PackagedStage stage, X2NeoSigma sigma, bool recovered,
        List<byte> commands, List<int> loads)
    {
        var game = stage.Game;
        var player = game.Player;
        var body = sigma.Control;
        player.GodMode = true;
        game.RNG.UpdateSeed(recovered ? (ushort)12 : (ushort)14);
        if (recovered)
        {
            for (int t = 0; t <= 178; t++)
            {
                stage.Tick();
                Assert.Equal(X2NeoSigmaControl.Attack.Leap, body.Action);
                switch (t)
                {
                    case 8:
                        Assert.Equal((4, 3806, 3462, 1024, 672), (body.Step, body.X, body.Y, body.Horizontal, body.Upward));
                        break;
                    case 23:
                        Assert.Equal((6, -1024, 896), (body.Step, body.Horizontal, body.Upward));
                        break;
                    case 43:
                        Assert.Equal((8, 3726, 3159, 80), (body.Step, body.X, body.Y, body.Timer));
                        break;
                    case 123:
                        Assert.Equal((10, player.PixelOrigin.X.Floor(), 3136), (body.Step, body.X, body.Y));
                        break;
                    case 141:
                        Assert.Equal((12, 3392, 2), (body.Step, body.Y, body.Signals));
                        break;
                    case 156:
                        Assert.Equal((14, 3488), (body.Step, body.Y));
                        break;
                    case 178:
                        Assert.Equal((2, -1024, 896), (body.Step, body.Horizontal, body.Upward));
                        break;
                }
            }
        }
        else
        {
            for (int t = 0; t <= 147; t++)
            {
                stage.Tick();
                Assert.Equal(X2NeoSigmaControl.Attack.Fan, body.Action);
                if (t == 17)
                    Assert.Equal(new[] { 4, 3, 2, 1, 0 }, game.Entities.OfType<X2NeoSigmaWeapon>()
                        .Where(shot => shot.Alive).OrderBy(shot => shot.NativeSlot).Select(shot => shot.Ordinal));
                Assert.Equal(t < 51 ? 0 : System.Math.Min(5, 1 + (t - 51) / 16), body.Signals);
                if (t == 115) Assert.Equal((6, 32), (body.Step, body.Timer));
                if (t == 147) Assert.Equal(2, body.Step);
            }
        }
        for (int t = 0; t < 2500 && body.State < Neo.Replace; t++)
        {
            if (t % 10 == 0 && body.State == Neo.Fight && body.Y > 3330)
                game.ShootCharged(player, sigma.Origin);
            stage.Tick();
        }
        Assert.Equal(Neo.Replace, body.State);
        Assert.Equal(14, loads.Last());
        for (int t = 0; t < 120 && (game.Boss == null || game.Boss == sigma); t++) stage.Tick();
        Assert.True(game.Boss is { Alive: true } && game.Boss != sigma, "Missing second form after graphics group 14.");
        Assert.False(sigma.Alive);
        Assert.True(player.InputLocked);
        var virus = Assert.IsType<X2SigmaVirus>(game.Boss);
        return virus;
    }

    // Start from the actual replacement, reduce HP through its collision
    // pass and force the low-health branch to target X rather than a corner.
    private static void CheckVirusMosaic(BaseEngine game, int size)
    {
        using var capture = new SnesPassCapture(game, 1019, 887, logicalTarget: true);
        int reads = 0, draws = 0;
        capture.Read = (texture, pixels) =>
        {
            reads++;
            Assert.Equal((256, 224), (texture.Width, texture.Height));
            for (int i = 0; i < pixels.Length; i++) pixels[i] = i == 0 ? 0 : unchecked((int)0xFF000000) | i;
        };
        capture.Upload = texture =>
        {
            draws++;
            var image = Assert.IsType<LevelReaderTests.MemoryTexture>(texture);
            for (int y = 0; y < 224; y++)
            for (int x = 0; x < 256; x++)
            {
                int first = y / size * size * 256 + x / size * size;
                int expected = first == 0 ? 0 : first | unchecked((int)0xFF000000);
                Assert.Equal(expected, BitConverter.ToInt32(image.Bytes, y * image.Pitch + x * 4));
            }
        };
        game.RenderLowerWorld(true, true, true, false, null, XSharp.Graphics.Color.Transparent);
        Assert.Equal(size > 1 ? 1 : 0, reads);
        Assert.Equal(reads, draws);
        game.RenderLowerWorld(false, true, false, false, null, XSharp.Graphics.Color.Transparent);
        Assert.Equal(reads, draws);
        Assert.Equal(size > 1 ? 1 : 0, reads);
    }

    private static void EscapeRedVirus(PackagedStage stage, X2SigmaVirus virus)
    {
        var game = stage.Game;
        var player = game.Player;
        var control = virus.Control;
        var cues = new List<byte>();
        game.NativeSoundRequested += r =>
        {
            if (r.Source == typeof(X2SigmaVirus).FullName && r.Command is 0x73 or 0x74)
                cues.Add(r.Command);
        };
        player.Health = 32;
        virus.Health = 8;
        for (int t = 0; t < 420 && control.Action != 14; t++)
        {
            if (control.Action == 6 && control.Step == 6) player.GodMode = false;
            game.RNG.UpdateSeed(1);
            stage.Tick();
            // Any span of 16 visits includes four writes to $2106,
            // independent of the scheduler phase when the hit arrived.
            if (t == 15) CheckVirusMosaic(game, 5);
            if (t == 31) CheckVirusMosaic(game, 1);
        }
        Assert.Equal((14, 0, 30), (control.Action, control.Step, player.Health.Floor()));
        Assert.Equal(new byte[] { 0x73, 0x74 }, cues);
        for (int i = 0; i < 197; i++)
        {
            stage.Tick();
            Assert.Equal(14, control.Action);
            Assert.Equal(player.PixelOrigin, virus.PixelOrigin);
        }
        Assert.Equal(26, player.Health.Floor());

        // One press for the entire hold, then 29 pairs of simultaneous
        // edges. The grace periods between hits must not release X.
        for (int i = 0; i < 50; i++) stage.Tick(Keys.DOWN);
        for (int i = 1; i <= 29; i++)
        {
            stage.Tick();
            Assert.Equal(14, control.Action);
            stage.Tick(Keys.UP | Keys.DOWN);
            Assert.Equal(i == 29 ? 2 : 14, control.Action);
        }
        Assert.Equal(24, player.Health.Floor());
        Assert.Equal(new byte[] { 0x73, 0x74 }, cues);
    }

    private static void CheckRedVirus(BaseEngine game, X2SigmaVirus virus)
    {
        Assert.Equal(new Vector(3712, 3456), virus.PixelOrigin);
        Assert.Equal(new Vector(3584, 3328), game.Camera.LeftTop);
        Assert.True(virus.Visible);
        var pixels = new byte[96 * 96];
        X2SigmaVirus.DrawWireframe(virus.Control, pixels);
        // $2A:DD14 writes the last three colors at $0302..0307.
        ushort[] row = [0, 0x0417, 0x6888, 0x0411];
        var log = Mock.Get(game).Invocations;
        int start = log.Count;
        virus.Render(null!);
        var strokes = log.Skip(start).Where(call => call.Method.Name == nameof(BaseEngine.FillRectangle)).ToArray();
        Assert.NotEmpty(strokes);
        int next = 0;
        for (int y = 0; y < 96; y++)
        for (int x = 0; x < 96;)
        {
            int left = x;
            byte color = pixels[96 * y + x++];
            if (color == 0) continue;
            while (x < 96 && pixels[96 * y + x] == color) x++;
            var draw = strokes[next++];
            // BG3 scroll is (48 - relative X, 48 - relative Y), first visible scanline 1.
            Assert.Equal(game.WorldBoxToScreen(new Box(3664 + left, 3407 + y, x - left, 1)),
                Assert.IsType<XSharp.Math.Geometry.RectangleF>(draw.Arguments[0]));
            Assert.Equal(XSharp.Graphics.Color.FromBgra(XSharp.Graphics.Snes.SnesTileRenderer.Color(row[color])),
                Assert.IsType<XSharp.Graphics.Color>(draw.Arguments[1]));
        }
        Assert.Equal(strokes.Length, next);
    }

    private static void RunVirus(PackagedStage stage, X2SigmaVirus virus, bool recovered, List<byte> commands, bool escape, int firstClock)
    {
        var game = stage.Game;
        var player = game.Player;
        var control = virus.Control;
        // Already within one pixel of the target. $3A selects the leftward
        // speed but accepts the current X before applying any displacement.
        var parked = player.Origin;
        Assert.Equal(3633, parked.X.Floor());
        for (int t = 0; t <= 427; t++)
        {
            stage.Tick();
            Assert.Equal(parked, player.Origin);
            Assert.Equal((t == 0 ? 0 : -376, 0), (player.Velocity.X.RawValue >> 8, player.Velocity.Y.RawValue >> 8));
            Assert.Equal(t == 1 ? Direction.LEFT : Direction.RIGHT, player.Direction);
            Assert.False(virus.HealthHUD.Visible);
            Assert.Equal(t < 427, player.InputLocked);
            Assert.Equal(t >= 130, virus.Visible);
            Assert.Equal(t < 3 ? 0 : 64, virus.Health.Floor());
        }
        Assert.True(control.Contact);
        Assert.Equal(new byte[] { 0x2B, 0x21, 0x19, 0x2D, 0x2E }, commands);

        OnlyTrack(game, "Music/2E");
        if (escape)
        {
            EscapeRedVirus(stage, virus);
            return;
        }

        var pulses = new List<int>();
        var smoke = new List<int>();
        var deathSounds = new List<byte>();
        int tick = 0;
        game.NativeSoundRequested += request =>
        {
            if (request.Source != typeof(X2SigmaVirus).FullName) return;
            if (request.Command == 0x77) pulses.Add(tick);
            if (request.Command == 0x23 && tick <= 633) smoke.Add(tick);
            if (request.Command is 0x7B or 0x7C) deathSounds.Add(request.Command);
        };
        var children = new HashSet<string>();
        for (int t = 428; t < 780; t++)
        {
            tick = t;
            // Drive both entries of $06:E1FE on each route. The two
            // projectiles reach different edges and free distinct slots.
            if (t > 724)
            {
                int remaining = game.Entities.OfType<X2VirusShot>().Count(s => s.Alive);
                game.RNG.UpdateSeed((ushort)((recovered ? 0 : 2) + (remaining == 1 ? 1 : 0)));
            }
            stage.Tick();
            if (t == 528)
            {
                var column = Assert.Single(game.Entities.OfType<X2VirusShot>());
                Assert.Equal(0x2D, column.NativeProjectileId);
                Assert.Equal(control.Y + 64, column.PixelOrigin.Y.Floor());
            }
            if (t == 529)
                Assert.Contains(Enumerable.Range(4, 4), c => game.GetSoundChannelByIndex(c).Stream.Source?.Names.Contains("Native/X2/Overlay-63/77") == true);
            if (t == 633)
            {
                Assert.Empty(game.Entities.OfType<X2VirusShot>());
                Assert.Equal(Enumerable.Range(0, 12).Select(i => 529 + 9 * i), pulses);
                Assert.Equal(Enumerable.Range(0, 14).Select(i => 529 + 8 * i), smoke);
            }
            if (t is >= 529 and <= 633 && (t - 529) % 8 == 0)
                Assert.Contains(game.Entities.OfType<X2EnemyExplosion>(), effect =>
                    effect.Alive && effect.PixelOrigin == new Vector(control.X + 16, 3520));
            if (t == 724)
            {
                var pair = game.Entities.OfType<X2VirusShot>().ToArray();
                Assert.Equal(2, pair.Length);
                Assert.All(pair, shot => Assert.Equal(0x2C, shot.NativeProjectileId));
                Assert.NotEqual(pair[0].NativeSlot, pair[1].NativeSlot);
            }
            if (t <= 724) continue;
            foreach (var actor in game.Entities)
                if (actor.Alive) children.Add(actor.GetType().Name);
        }
        Assert.Contains(recovered ? "Scriver" : "Fishern", children);
        Assert.Contains(recovered ? "Tiranos" : "Tubamail", children);

        // Deliver the finishing hit on the rising flame. It must survive
        // the special 120-visit hold before $2A:D704 polls the floor.
        game.PlayerHasShoryuken = true;
        player.Health = 32;
        player.Origin = (virus.Origin.X - 12, player.Origin.Y);
        foreach (var key in new[] { Keys.RIGHT, Keys.DOWN, Keys.DOWN | Keys.RIGHT, Keys.SHOT })
            stage.Tick(key);
        for (int i = 0; i < 5; i++) stage.Tick();

        // $01:8C96 inhibits the flame on odd $09CC. The first accepted
        // contact uses receiver 28, then receiver 5 applies eight damage.
        bool firstEven = (firstClock & 1) == 0;
        int[] hp = firstEven ? [62, 62, 54, 54, 46] : [64, 62, 62, 54, 54];
        for (int i = 0; i < hp.Length; i++)
        {
            stage.Tick();
            Assert.Equal(firstClock + i, ILogicClockSource.GetTick(virus));
            Assert.Equal(hp[i], control.Health);
            Assert.Equal(hp[i] == 64 ? 28 : 5, control.Receiver);
        }
        virus.Health = 8;
        stage.Tick();
        if (firstEven)
        {
            Assert.Equal(8, control.Health);
            stage.Tick();
        }
        Assert.Equal(0, control.Health);
        Assert.True(player.Shoryukening && player.InputLocked);
        stage.Tick();
        var held = (player.Origin, player.Velocity);
        for (int i = 0; i < 120; i++) stage.Tick();
        Assert.Equal(held, (player.Origin, player.Velocity));
        Assert.Equal(4, control.Action);
        stage.Tick();
        Assert.True(player.Shoryukening && player.Origin != held.Origin);

        bool lastMessage = false;
        var poses = new HashSet<int>();
        int sampled = 0;
        for (int t = 0; t < 2400 && !player.StageExitActive; t++)
        {
            foreach (var hud in game.Entities.OfType<X2CapsuleDialogueHUD>())
            {
                Assert.Equal(0x36, hud.InitialMessageId);
                hud.InputOverride = Keys.START;
                lastMessage = true;
            }
            // $2A:D6FB loads $C8 well before the message and the tile fade.
            if (recovered && (control.Action == 26 && control.Timer == 230 || control.PaletteTick == 154))
            {
                stage.TickAndRender(Keys.NONE);
                DefeatArtBindingTests.CheckBlueBursts(game);
                sampled++;
            }
            else stage.Tick();
            if (recovered && control.Action is 12 or 14 or 16 or 24 && poses.Add(control.Action))
                CheckRedVirus(game, virus);
            if (control.PaletteTick != null) Assert.True(lastMessage);
        }
        if (recovered)
        {
            Assert.Equal(2, sampled);
            Assert.Equal(4, poses.Count);
        }
        Assert.True(lastMessage && player.StageExitActive);
        Assert.Equal(246, control.PaletteTick);
        Assert.Equal(new byte[] { 0x7B, 0x7B, 0x7B, 0x7B, 0x7C }, deathSounds);
        Assert.Equal(X2SigmaVirusControl.Phase.Done, control.State);
        Assert.Empty(game.Entities.OfType<X2VirusShot>());
        if (recovered)
        {
            var campaign = Assert.IsType<CampaignContext>(game.GameManager.Context);
            Assert.Equal(5, campaign.NativeStageVariant);
            Assert.Empty(campaign.DefeatedMavericks);
        }
        Assert.True(player.Alive && player.Landed && player.Health > 0);
        Assert.Equal(3503, player.Origin.Y.Floor());
        Assert.Equal(new Vector(3584, 3328), game.Camera.LeftTop);
    }
}
