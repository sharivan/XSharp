using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using Keys = XSharp.Engine.Keys;

internal static class WeaponChargeSwitchSmoke
{
    internal static void Run(BaseEngine engine, Action<Keys> input)
    {
        const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        var chargeProperty = typeof(Player).GetProperty("NativeBusterChargeState", hidden)!;
        var effectProperty = typeof(Player).GetProperty("ChargingEffect", hidden)!;
        SnesBusterChargeControl.State Charge() => (SnesBusterChargeControl.State)chargeProperty.GetValue(engine.Player)!;
        void Need(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
        void Tick(Keys keys) { input(engine.Demo.Mode == DemoMode.Playback ? Keys.NONE : keys); BaseEngine.RunSingleFrame(); }
        engine.AllowSimultaneousWeaponFamilies = false;
        engine.TrySelectWeapon(null!);
        engine.Console.ExecuteRecorded("sv_weapon_preserve_charge 1");
        for (int i = 0; i < 152; i++) Tick(Keys.SHOT);
        var before = Charge();
        Need(before.Phase == 8, "Buster did not reach its first arm-charge tier.");
        var effect = effectProperty.GetValue(engine.Player);
        long revision = engine.GetSoundChannelByIndex(2).PlaybackRevision;
        Need(engine.TrySelectWeapon("spin_wheel"), "Spin Wheel selection failed.");
        Need(Charge().Counter == before.Counter && Charge().Phase == before.Phase && Charge().SecondStored == 0,
            "Buster-to-weapon selection erased charge or retained buster stocks.");
        Need(ReferenceEquals(effect, effectProperty.GetValue(engine.Player)) && engine.GetSoundChannelByIndex(2).PlaybackRevision == revision,
            "Same-family selection replaced charge particles or restarted audio.");
        Need(engine.TrySelectWeapon("strike_chain") && Charge().Counter == before.Counter,
            "Special-to-special selection lost progress.");

        string movie = Path.Combine(Path.GetTempPath(), "xsharp-charge-switch-" + Guid.NewGuid().ToString("N") + ".bk2");
        try
        {
            engine.Demo.StartRecording(movie);
            string[] expected = Trace();
            Need(engine.Demo.StopRecording().FrameCount == 20, "Charge-switch recording lost updates.");
            engine.Demo.StartPlayback(movie);
            Need(expected.SequenceEqual(Trace()), "Transferred charge diverged after BK2 snapshot restoration.");
            engine.Demo.StopPlayback();
        }
        finally { if (File.Exists(movie)) File.Delete(movie); }

        engine.TrySelectWeapon(null!);
        Tick(Keys.NONE);
        for (int i = 0; i < 152; i++) Tick(Keys.SHOT);
        Need(Charge().Phase == 8, "Second buster charge did not reach its expected tier.");
        engine.Console.ExecuteRecorded("sv_weapon_preserve_charge 0");
        Need(engine.TrySelectWeapon("spin_wheel") && Charge() == default,
            "Explicit cancellation policy retained a charge.");
        Tick(Keys.NONE);
        engine.TrySelectWeapon(null!);
        engine.Console.ExecuteRecorded("sv_weapon_preserve_charge 1");
        Console.WriteLine(JsonSerializer.Serialize(new { chargeSwitch = true, busterToSpecial = true,
            specialToSpecial = true, particlesRetained = true, audioNotRestarted = true,
            bk2Updates = 20, cancellationOption = true, muted = true }));

        string[] Trace()
        {
            var rows = new List<string>();
            for (int i = 0; i < 20; i++)
            {
                Tick(i < 10 ? Keys.SHOT : Keys.NONE);
                var chains = engine.Entities.OfType<X2StrikeChainWeapon>().Where(w => !w.MarkedToRemove && (w.Alive || w.Spawning)).ToArray();
                if (i == 10) Need(chains.Any(w => w.Charged), "Release did not emit the selected charged Strike Chain.");
                rows.Add(JsonSerializer.Serialize(new { charge = Charge(),
                    shots = chains.Select(w => new { x = w.Origin.X.RawValue, y = w.Origin.Y.RawValue, w.Charged }).ToArray() }));
            }
            return rows.ToArray();
        }
    }
}
