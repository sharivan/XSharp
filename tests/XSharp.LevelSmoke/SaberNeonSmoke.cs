using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class SaberNeonSmoke
{
    private const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;

    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        var player = engine.Player;
        void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        void Tick(Keys keys) { input(keys); BaseEngine.RunSingleFrame(); }
        int Cached(string name) => ((System.Collections.ICollection)typeof(BaseEngine).GetField(name, flags)!.GetValue(engine)!).Count;
        int sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds");
        engine.PlayerGodMode = true; engine.PlayerHasZSaber = true;
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
        engine.TryUnlockWeapon("saber-smoke");
        engine.Camera.NoConstraints = true;
        var clean = ((IDemoStateHost)engine).CaptureDemoState();
        int weapons = 0;
        foreach (bool upward in new[] { false, true })
        {
            // The preceding upgraded slash can leave its travelling beam
            // alive. Retire only this fixture's weapons before preparing a
            // separate route; their native ownership must still gate requests.
            foreach (var weapon in engine.Entities.OfType<Weapon>().Where(w => w.Shooter == player).ToArray())
                weapon.Kill();
            Tick(Keys.NONE);
            engine.TrySelectWeapon(null!);
            PrepareFlight(engine, true, upward);
            var start = player.Origin;
            Tick(Keys.RIGHT | Keys.SHOT | Keys.DASH | (upward ? Keys.UP : 0));
            Require(player.SaberSlashing && player.Velocity.Y == FixedSingle.FromSubpixels(-0x553) && player.Origin == start,
                $"The dash-to-saber request lost its impulse: up={upward}, active={player.SaberSlashing}, velocity={player.Velocity}, origin={player.Origin}, start={start}, state={player.State}, landed={player.Landed}, buster={engine.PlayerBuster.Name}.");
            Tick(Keys.RIGHT);
            Require(player.Origin == start, "Air saber entry moved one update early.");
            Tick(Keys.RIGHT | Keys.JUMP);
            Require(player.Velocity.Y == FixedSingle.FromSubpixels(-0x513), "Request+2 held Jump missed Saber Neon.");
            for (int i = 0; i < 12; i++) Tick(Keys.RIGHT | Keys.JUMP);
            weapons += engine.Entities.OfType<X3SaberWeapon>().Count(w => !w.Wave && w.Alive);
            Tick(Keys.RIGHT | Keys.JUMP | Keys.DASH);
            Require(player.SaberSlashing && !player.AirDashing, "An active saber admitted another dash.");
            Tick(Keys.RIGHT | Keys.JUMP);
            Require(engine.TrySelectWeapon("saber-smoke") && !player.SaberSlashing, "Weapon selection failed to cancel the slash.");
            Tick(Keys.RIGHT | Keys.JUMP | Keys.DASH);
            Require(player.AirDashing, "Cancelled saber still blocked the next air dash.");
        }
        Require(weapons == 2, "The prepared saber did not emit in both dash routes.");
        int replayed = CheckMovies(engine, Tick, clean);
        Require(sheets == Cached("spriteSheets") && sounds == Cached("precachedSounds"), "Saber Neon loaded late assets.");
        Console.WriteLine(JsonSerializer.Serialize(new { saberNeon = true, routes = 2, requestPlusTwoJump = true,
            neonMovies = replayed,
            blocksDashUntilCancelled = true, weaponCancellation = true, realWeaponEmissions = weapons,
            noLateAssets = true, noRom = engine.ROMPath == null, muted = true,
            scope = "Production DX9/assets with world collision disabled; native free-flight trace comparison is a separate hosted-Player test." }));
        return 0;
    }

    private static void PrepareFlight(BaseEngine engine, bool saber, bool up)
    {
        var player = engine.Player;
        void Call(string name, object value) => typeof(Player).GetMethod(name, flags)!.Invoke(player, [value]);
        player.State = PlayerState.FALL;
        player.Origin = (128, 256);
        player.Direction = Direction.RIGHT;
        // Isolate free flight from Penguin's geometry. The arm route enters
        // its own dash, whereas the saber route starts inside one.
        foreach (string property in new[] { "CheckCollisionWithWorld", "CheckCollisionWithSolidSprites" })
            typeof(Sprite).GetProperty(property)!.SetValue(player, false);
        engine.Camera.SetOrigin(player.Origin, false);
        typeof(Player).GetField("baseHSpeed", flags)!.SetValue(player, saber ? ArmorAirDashControl.Speed : engine.PlayerPhysics.WalkingSpeed);
        player.Velocity = saber ? (ArmorAirDashControl.Speed, 1) : (0, FixedSingle.FromSubpixels(192));
        if (saber)
        {
            Call("RestoreArmorAirDash", new ArmorAirDashControl.State(ArmorAirDashPhase.Dash, true, true,
                13, 0, player.Velocity, Vector.NULL_VECTOR, OriginalGame.X3, up));
            Call("RestoreNativeBusterCharge", new SnesBusterChargeControl.State(201, 12, 1, 1, 8, 0, 0, 128));
        }
        else
        {
            Call("RestoreNativeBusterCharge", new SnesBusterChargeControl.State(201, 10, 1, 1, 4, 2, 2));
            Call("PushKeys", Keys.SHOT);
        }
    }

    // Exercise the real movie container and input pipeline with the arm and saber
    // switches opposed on both axes. Recording starts from prepared free flight.
    private static int CheckMovies(BaseEngine engine, Action<Keys> tick, byte[] clean)
    {
        var arm = typeof(Player).GetProperty("NativeArmFiringState", flags)!;
        var slash = typeof(Player).GetField("saberAction", flags)!;
        var dash = typeof(Player).GetProperty("ArmorAirDashState", flags)!;
        var charge = typeof(Player).GetProperty("NativeBusterChargeState", flags)!;
        var console = engine.Console;
        string[] names = ["sv_x3_neon_jump_horizontal", "sv_x3_neon_jump_up", "sv_x3_saber_neon_horizontal", "sv_x3_saber_neon_up"];
        void SetGates(bool horizontal)
        {
            bool[] values = [horizontal, !horizontal, !horizontal, horizontal];
            for (int i = 0; i < values.Length; i++)
                console.Enqueue($"{names[i]} {(values[i] ? 1 : 0)}");
            console.Flush();
        }
        var state = (IDemoStateHost)engine;
        var file = Path.Combine(Path.GetTempPath(), $"xsharp-neon-actions-{Guid.NewGuid():N}.bk2");
        int count = 0;
        try
        {
            foreach (bool saber in new[] { false, true })
            foreach (bool up in new[] { false, true })
            foreach (bool enabled in new[] { false, true })
            {
                state.RestoreDemoState(clean);
                var player = engine.Player;
                engine.PlayerHasZSaber = saber;
                bool horizontal = enabled ^ up ^ saber;
                SetGates(horizontal);
                string route = $"saber={saber}, up={up}, enabled={enabled}";
                void Check(bool condition, string reason)
                {
                    if (!condition) throw new InvalidOperationException($"Neon movie ({route}): {reason}");
                }
                PrepareFlight(engine, saber, up);

                object Observe()
                {
                    var x = engine.Player;
                    return new
                    {
                        x.State, x.Origin, x.Velocity, x.Direction, x.CurrentAnimationName,
                        Frame = x.CurrentAnimation?.CurrentFrame, Camera = engine.Camera.Origin,
                        Dash = dash.GetValue(x), Arm = arm.GetValue(x), Charge = charge.GetValue(x),
                        Saber = (slash.GetValue(x) as X3SaberActionControl)?.Snapshot,
                        Options = string.Concat(names.Select(name => console.Variables[name].String)),
                        Shots = string.Join("|", engine.Entities.OfType<Weapon>().Where(w => w.Shooter == x && w.Alive)
                            .Select(w => $"{w.GetType().Name},{w.Origin},{w.Velocity},{w.CurrentAnimationName},{w.CurrentAnimation?.CurrentFrame}"))
                    };
                }
                var frames = new List<object> { Observe() };
                var axis = up ? Keys.UP : Keys.NONE;
                bool emitted = false;
                engine.Demo.StartRecording(file);
                for (int i = 0; i < 18; i++)
                {
                    tick(Keys.RIGHT | (i == 0 ? Keys.SHOT | Keys.DASH | axis :
                        i == 1 ? (saber ? Keys.NONE : Keys.JUMP | axis) : Keys.JUMP));
                    frames.Add(Observe());
                    emitted |= engine.Entities.OfType<Weapon>().Any(w => w.Shooter == player && w.Alive &&
                        (saber ? w is X3SaberWeapon { Wave: false } : w is X3BusterWeapon));
                    if (i == 0 && !saber) Check(player.AirDashing, "dash was not entered");
                    if (i == (saber ? 0 : 1))
                    {
                        if (saber)
                            Check(slash.GetValue(player) is X3SaberActionControl { Active: true } action && action.UpwardDash == up,
                                "saber direction");
                        else
                            Check(arm.GetValue(player) is SnesArmFiringControl.State { Active: true } firing && firing.UpwardDash == up,
                                "arm direction");
                        Check(enabled ? player.Velocity.Y == FixedSingle.FromSubpixels(-0x553) : player.Velocity.Y >= 0,
                            $"unexpected initial impulse {player.Velocity}");
                    }
                    if (i == 2) Check((player.Velocity.Y < 0) == enabled, $"unexpected jump {player.Velocity}");
                }
                var movie = engine.Demo.StopRecording();
                Check(emitted, "the action never emitted a weapon");
                Check(movie.FrameCount == frames.Count - 1, "wrong recording length");
                SetGates(!horizontal);
                engine.Demo.StartPlayback(file);
                for (int i = 0; i < frames.Count; i++)
                {
                    if (i > 0) tick(Keys.NONE);
                    var actual = Observe();
                    if (!frames[i].Equals(actual))
                        throw new InvalidOperationException($"Neon movie ({route}) frame {i} expected {frames[i]}, observed {actual}");
                }
                Check(engine.Demo.Mode == DemoMode.Completed, "movie did not end after the final input");
                engine.Demo.StopPlayback();
                count++;
            }
        }
        finally
        {
            if (engine.Demo.Mode is DemoMode.Playback or DemoMode.Completed) engine.Demo.StopPlayback();
            File.Delete(file);
        }
        return count;
    }
}
