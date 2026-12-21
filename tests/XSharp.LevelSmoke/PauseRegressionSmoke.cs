using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Menus;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using Keys = XSharp.Engine.Keys;

internal static class PauseRegressionSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        void Require(bool value, string text) { if (!value) throw new InvalidOperationException(text); }
        void Tick(Keys keys) { input(keys); BaseEngine.RunSingleFrame(); }
        engine.Player.Invincible = true;
        var game = engine.PauseMenu.SourceGame!.Value;
        engine.EquipArmor(ArmorParts.Legs, new(game));
        engine.EquipArmor(ArmorParts.Arms, new(game));
        for (int i = 0; i < 300 && (!engine.Player.Landed || !engine.Player.Standing); i++) Tick(Keys.NONE);
        Require(engine.Player.Landed && engine.Player.Standing, "Pause fixture did not settle on a solid floor.");
        for (int i = 0; i < 130; i++) Tick(Keys.SHOT);
        var charge = (NAudioSoundChannel)engine.GetSoundChannelByIndex(2);
        var music = engine.GetSoundChannelByIndex(3);
        var musicSource = music.Stream.Source;
        bool hadMusic = music.Playing;
        Require(charge.Playing, "Holding Shot did not start the production charge sound.");
        var playback = charge.PlaybackCompletion;
        Require(!playback.IsCompleted && charge.OutputPending, "Charge has no active output.");
        engine.PlayBusterShot(PlayerWeaponKind.Lemon, "Pause regression finite effect");
        Tick(Keys.SHOT | Keys.START);
        Require(!charge.Playing && !charge.OutputPending, "Pause left a charge voice attached.");
        // Stop detaches immediately. Only the test harness waits for device shutdown.
        Require(playback.Wait(TimeSpan.FromSeconds(5)) && charge.LastPlaybackException == null,
            "The paused charge failed to finish stopping on the device.");
        Require(music.Playing == hadMusic && ReferenceEquals(musicSource, music.Stream.Source), "Pause replaced/stopped stage music.");
        for (int i = 0; engine.NativePausePhase != NativePauseMenuPhase.Active && i < 120; i++) Tick(Keys.SHOT);
        Tick(Keys.SHOT); // Return from the blocking fade precedes menu dispatch.
        Tick(Keys.SHOT | Keys.START);
        for (int i = 0; engine.Paused && i < 150; i++) Tick(Keys.SHOT);
        Require(!engine.Paused, "Charge-audio test failed to resume.");
        for (int i = 0; i < 20; i++) Tick(Keys.SHOT);
        Require(!charge.Playing, "Unpause restarted the cancelled charge loop.");
        Tick(Keys.NONE);
        for (int i = 0; i < 70; i++) Tick(Keys.NONE);
        for (int i = 0; i < 130; i++) Tick(Keys.SHOT);
        Require(charge.Playing, "A newly started charge could not play after pause cancellation.");
        Tick(Keys.NONE);
        for (int i = 0; i < 70; i++) Tick(Keys.NONE);
        using var baseline = new MemoryStream();
        using (var writer = new BinaryWriter(baseline, Encoding.UTF8, true)) engine.Serialize(writer);
        var cases = new List<object>();
        const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        NativePauseMenuClock Clock() => (NativePauseMenuClock)typeof(BaseEngine).GetField("nativePauseClock", hidden)!.GetValue(engine)!;
        foreach (var action in new[] { Keys.JUMP, Keys.DASH, Keys.SHOT, Keys.START })
        foreach (bool late in new[] { false, true })
        {
            baseline.Position = 0;
            using (var reader = new BinaryReader(baseline, Encoding.UTF8, true)) engine.Deserialize(reader);
            Tick(Keys.START);
            for (int i = 0; !Clock().AcceptsMenuInput && i < 120; i++) Tick(Keys.NONE);
            Require(Clock().AcceptsMenuInput, "Native menu never became ready.");
            Tick(Keys.START);
            Require(Clock().Phase == NativePauseMenuPhase.Closing, "Start did not close the native menu.");
            int gate = Clock().Timing.LastClosingInputSample, resume = Clock().Timing.GameplayAt;
            var origin = engine.Player.Origin;
            for (int relative = 1; relative < resume; relative++)
            {
                Tick(relative >= gate + (late ? 1 : 0) ? action : Keys.NONE);
                Require(engine.Paused && engine.Player.Origin == origin, "Buffered input advanced the paused player.");
            }
            Tick(action);
            // X1/X3 currently commit the accepted ground jump on their following
            // player update; verify execution as well as the transient edge.
            if (action == Keys.JUMP) Tick(action);
            bool accepted = action switch
            {
                Keys.START => engine.Paused && Clock().Phase == NativePauseMenuPhase.Opening,
                Keys.JUMP => engine.Player.Jumping || engine.Player.GoingUp,
                Keys.DASH => engine.Player.Dashing,
                Keys.SHOT => engine.Entities.OfType<Weapon>().Any(w => w.Shooter == engine.Player && (w.Alive || w.Spawning)),
                _ => false
            };
            cases.Add(new { action = action.ToString(), late, accepted, gate, resume, state = engine.Player.State.ToString() });
            Require(accepted == late, $"{game} {action}: accepted={accepted}, late={late}, state={engine.Player.State}, pressed={engine.Player.Keys & ~engine.Player.LastKeys}.");
        }
        Console.WriteLine(JsonSerializer.Serialize(new { nativePauseActionRegression = true, game = game.ToString(),
            chargeCancelled = true, deviceTailDiscarded = true, loopNotResumed = true, explicitChargeRestart = true,
            musicPreserved = true, cases, muted = true }));
        return 0;
    }
}
