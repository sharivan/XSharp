using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X1;
using Keys = XSharp.Engine.Keys;

internal static class X1ChargeAdmissionSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input, bool relaxed = false)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var stateProperty = typeof(Player).GetProperty("X1BusterChargeState", flags)!;
        var lockField = typeof(Player).GetField("shootingCharged", flags)!;
        var cancel = typeof(Player).GetMethod("CancelBusterCharge", flags)!;
        var player = engine.Player;
        X1BusterChargeControl.State State() => (X1BusterChargeControl.State)stateProperty.GetValue(player)!;
        bool Locked() => (bool)lockField.GetValue(player)!;
        void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        void Tick(Keys keys) { input(keys); BaseEngine.RunSingleFrame(); }
        int Cached(string name) => ((System.Collections.ICollection)typeof(BaseEngine).GetField(name, flags)!.GetValue(engine)!).Count;
        int sounds = Cached("precachedSounds"), sheets = Cached("spriteSheets");
        void Clear()
        {
            foreach (var shot in engine.Entities.OfType<Weapon>().Where(w => w.Shooter == player).ToArray()) shot.Kill();
            cancel.Invoke(player, null); Tick(Keys.NONE);
            player.StopMoving(); player.SetStandState();
        }
        for (int i = 0; i < 8; i++)
            if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel channel) channel.Muted = true;
        engine.PlayerGodMode = true;
        bool normalCoexistence = false;
        int blockedUpdates = 0, coexistenceUpdates = 0;
        int particleChecks = 0;
        var particleStage = typeof(ChargingEffect).GetProperty("NativeParticleStage", flags)!;
        Require(engine.PlayerBuster is MegaManXBusterProfile profile && profile.UseOriginalChargeRules != relaxed,
            "X1 charge fixture selected the wrong profile policy.");
        foreach (int held in new[] { 40, 110, 400, 200 })
        {
            Clear();
            engine.EquipArmor(ArmorParts.Arms, held == 200 ? new(OriginalGame.X1) : null);
            for (int tick = 0; tick < held; tick++)
            {
                Tick(Keys.SHOT);
                normalCoexistence |= engine.Entities.OfType<BusterLemon>().Any(w => w.Alive && w.Shooter == player) &&
                    State().Phase == 2 && State().Countdown < 180;
                if (State().Phase == 4)
                {
                    var particle = engine.Entities.OfType<ChargingEffect>().SingleOrDefault(effect =>
                        effect.Charger == player && (effect.Alive || effect.Spawning) && !effect.MarkedToRemove);
                    Require(particle != null, "Visible X1 charge did not retain its prepared particle actor.");
                    int stage = (int)particleStage.GetValue(particle)!;
                    Require(stage is >= 1 and <= 3 && (held == 200 || stage <= 2),
                        "Unarmored X1 charge selected pink arm-upgrade particles.");
                    if (State().PaletteLevel == 1)
                        Require(stage == 3, "X1 arm-upgrade particles lag behind the selected charge clock.");
                    particleChecks++;
                }
            }
            Tick(Keys.NONE);
            Require(Locked(), $"X1 charge{held} did not own a charged projectile.");
            var frozen = State();
            int wait = 0;
            while (Locked() && wait++ < 360)
            {
                Tick(Keys.SHOT);
                if (!Locked()) break;
                if (relaxed)
                {
                    if (frozen != State()) coexistenceUpdates++;
                }
                else
                {
                    Require(frozen == State(), "Strict X1 advanced its countdown/palette while a charged projectile remained alive.");
                    blockedUpdates++;
                }
            }
            Require(!Locked(), "X1 charged ownership never retired.");
            Tick(Keys.SHOT); Tick(Keys.SHOT);
            if (relaxed)
                Require(State().Phase != 0, "Relaxed X1 lost its ongoing charge when the previous shot retired.");
            else
                Require(State().Phase == 2 && State().Countdown <= 180 && State().Countdown > 175,
                    "Held Shot did not resume charge after projectile retirement.");
        }
        Clear();
        Require(normalCoexistence && (relaxed ? coexistenceUpdates > 0 : blockedUpdates > 0), "X1 charge admission fixture missed a normal or charged ownership case.");
        Require(sounds == Cached("precachedSounds") && sheets == Cached("spriteSheets"), "X1 charge loaded late assets.");
        Console.WriteLine(JsonSerializer.Serialize(new { x1ChargeAdmission = true, cases = 4, normalPelletsAllowCharge = true,
            profile = engine.PlayerBuster.Name, semiFullAndArmWaveBlockCharge = !relaxed, blockedUpdates, coexistenceUpdates,
            particleChecks, unarmoredLongChargeStaysYellow = true, readyArmChargeUsesPink = true,
            resumesWhileHeld = true, noLateAssets = true, noRom = engine.ROMPath == null, muted = true }));
        return 0;
    }
}
