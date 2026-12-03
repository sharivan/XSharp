using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X1;
using Keys = XSharp.Engine.Keys;

internal static class X1ChargeAdmissionSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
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
        int blockedUpdates = 0;
        foreach (int held in new[] { 40, 110, 200 })
        {
            Clear();
            engine.EquipArmor(ArmorParts.Arms, held == 200 ? new(OriginalGame.X1) : null);
            for (int tick = 0; tick < held; tick++)
            {
                Tick(Keys.SHOT);
                normalCoexistence |= engine.Entities.OfType<BusterLemon>().Any(w => w.Alive && w.Shooter == player) &&
                    State().Phase == 2 && State().Countdown < 180;
            }
            Tick(Keys.NONE);
            Require(Locked(), $"X1 charge{held} did not own a charged projectile.");
            var frozen = State();
            int wait = 0;
            while (Locked() && wait++ < 360)
            {
                Tick(Keys.SHOT);
                if (!Locked()) break;
                Require(frozen == State(), "X1 advanced its countdown/palette while a charged projectile remained alive.");
                blockedUpdates++;
            }
            Require(!Locked(), "X1 charged ownership never retired.");
            Tick(Keys.SHOT); Tick(Keys.SHOT);
            Require(State().Phase == 2 && State().Countdown <= 180 && State().Countdown > 175,
                "Held Shot did not resume charge after projectile retirement.");
        }
        Clear();
        Require(normalCoexistence && blockedUpdates > 0, "X1 charge admission fixture missed a normal or charged ownership case.");
        Console.WriteLine(JsonSerializer.Serialize(new { x1ChargeAdmission = true, cases = 3, normalPelletsAllowCharge = true,
            semiFullAndArmWaveBlockCharge = true, blockedUpdates, resumesWhileHeld = true, noRom = engine.ROMPath == null, muted = true }));
        return 0;
    }
}
