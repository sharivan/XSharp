using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Keys = XSharp.Engine.Keys;

internal static class StrictX1DemoSmoke
{
    internal static int RunStartupArmor(BaseEngine engine)
    {
        var expected = new ArmorLoadout
        {
            Helmet = new(OriginalGame.X1),
            Body = new(OriginalGame.X3, Enhanced: true),
            Legs = new(OriginalGame.X1)
        };
        Verify(expected, "first map");
        for (int i = 0; i < 240; ++i) BaseEngine.RunSingleFrame();
        Verify(expected, "player spawn");

        engine.EquipArmor(ArmorParts.Legs, null);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X1));
        engine.ReloadLevel();
        for (int i = 0; i < 240; ++i) BaseEngine.RunSingleFrame();
        Verify(expected with { Legs = null, Arms = new(OriginalGame.X1) }, "checkpoint reload");
        Console.WriteLine("PASS strict X1 profile, mixed initial equipment, convar precedence and checkpoint reload.");
        return 0;

        void Verify(ArmorLoadout loadout, string stage)
        {
            if (engine.PlayerProfile.Name != "x1-strict" || engine.PlayerBuster.SourceGame != OriginalGame.X1 ||
                engine.PlayerPhysics != PlayerProfile.X1Strict.Physics || engine.Console.Cheats ||
                engine.PlayerArmorEquipment != loadout || engine.CanPlayerDash != (loadout.Legs?.Game == OriginalGame.X1))
                throw new InvalidOperationException($"Unexpected demo settings at {stage}: {engine.PlayerArmorEquipment}, dash={engine.CanPlayerDash}, cheats={engine.Console.Cheats}.");
            foreach (var slot in new[] { ArmorParts.Helmet, ArmorParts.Body, ArmorParts.Arms, ArmorParts.Legs })
            {
                string key = "player_armor_" + slot.ToString().ToLowerInvariant();
                if (engine.Console.Variables[key].String != (loadout.Get(slot)?.ToString() ?? "none"))
                    throw new InvalidOperationException($"Stale {key} at {stage}.");
            }
        }
    }

    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        void Tick(Keys keys) { input(keys); BaseEngine.RunSingleFrame(); }
        Require(engine.PlayerProfile.Name == "x1-strict" && engine.PlayerBuster == BusterProfile.X1Strict &&
            engine.CommonAudio == CommonAudioProfile.X1 && engine.PauseMenu?.SourceGame == OriginalGame.X1 &&
            engine.Console.Variables["player_profile"].String == "x1-strict" &&
            engine.Console.Variables["player_buster"].String == "x1-strict" &&
            engine.Player.Physics == PlayerProfile.X1Strict.Physics && engine.PlayerArmorParts == ArmorParts.None,
            "Demo startup did not select strict X1 movement, buster and empty equipment.");
        Tick(Keys.DASH);
        Require(!engine.Player.Dashing && !engine.Player.PressingDash, "Unarmored X1 accepted the dash button.");
        Tick(Keys.NONE);
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X2));
        Tick(Keys.DASH);
        Require(!engine.Player.Dashing && !engine.Player.PressingDash, "Strict X1 accepted foreign boots.");
        Tick(Keys.NONE); engine.EquipArmor(ArmorLoadout.Empty);
        int result = X1CapsuleWorldSmoke.Run(engine, input, afterReward: part =>
        {
            Require(engine.CanPlayerDash == (part == ArmorParts.Legs), "The native capsule granted the wrong dash capability.");
            if (part != ArmorParts.Legs) return;
            engine.Player.SetStandState(); Tick(Keys.NONE); Tick(Keys.DASH);
            Require(engine.Player.Dashing, "The acquired X1 boots did not start a real dash.");
            Tick(Keys.NONE);
        });
        Console.WriteLine("Strict X1 demo: empty startup, X1 physics/buster, no held-dash jump extension, foreign boots rejected, native Legs capsule enables dash (muted).");
        return result;
    }
}
