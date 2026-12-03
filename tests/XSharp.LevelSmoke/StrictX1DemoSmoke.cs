using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Keys = XSharp.Engine.Keys;

internal static class StrictX1DemoSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        void Tick(Keys keys) { input(keys); BaseEngine.RunSingleFrame(); }
        Require(engine.PlayerProfile.Name == "x1-strict" && engine.PlayerBuster.SourceGame == OriginalGame.X1 &&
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
